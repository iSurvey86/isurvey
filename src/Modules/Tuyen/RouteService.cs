using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using AcadColor = Autodesk.AutoCAD.Colors.Color;
using ColorMethod = Autodesk.AutoCAD.Colors.ColorMethod;
using iSurvey.Modules.CrossSection;
using iSurvey.Modules.Profile;
using iSurvey.Modules.Terrain;
using iSurvey.UI;

namespace iSurvey.Modules.Tuyen;

/// <summary>Chọn tuyến, đầu tuyến, phát sinh cọc vuông góc và Z từ TIN.</summary>
public static class RouteService
{
    public const string AppName = "ISURVEY_ROUTE";

    /// <summary>Lớp riêng cho gạch cọc và chữ lý trình.</summary>
    public const string StationLayer = "isurvey_Coctuyen";

    public static RouteRecord? Choose(Editor editor, Database db)
    {
        var routes = RouteStore.Load(db);
        if (routes.Count == 0)
        {
            editor.WriteMessage("\n[iSurvey] Chưa có tuyến. Hãy tạo tuyến trước.");
            return null;
        }

        var pending = RouteContext.TakeRoute();
        if (!string.IsNullOrWhiteSpace(pending))
        {
            foreach (var route in routes)
            {
                if (string.Equals(route.Id, pending, StringComparison.OrdinalIgnoreCase))
                    return route;
            }
        }

        if (routes.Count == 1)
            return routes[0];

        var options = new PromptKeywordOptions("\nChọn tuyến [");
        for (var i = 0; i < routes.Count; i++)
        {
            if (i > 0)
                options.Message += "/";
            options.Message += (i + 1) + "=" + routes[i].Name;
            options.Keywords.Add((i + 1).ToString(CultureInfo.InvariantCulture));
        }

        options.Message += "]";
        options.AllowNone = false;
        var picked = editor.GetKeywords(options);
        if (picked.Status != PromptStatus.OK)
            return null;
        if (!int.TryParse(picked.StringResult, out var index) || index < 1 || index > routes.Count)
            return null;
        return routes[index - 1];
    }

    /// <summary>Chọn điểm gần một đầu mút. Trả về true nếu đảo so với chiều polyline.</summary>
    public static bool? ResolveStart(
        Editor editor,
        Database db,
        string polylineHandle,
        out Point3d startPoint,
        out Point3d endPoint)
    {
        startPoint = default;
        endPoint = default;
        using var tr = db.TransactionManager.StartTransaction();
        var curve = OpenCurve(tr, db, polylineHandle);
        if (curve is null)
        {
            tr.Commit();
            return null;
        }

        var first = curve.StartPoint;
        var last = curve.EndPoint;
        tr.Commit();

        var pick = editor.GetPoint(new PromptPointOptions("\nChọn điểm đầu tuyến (gần một đầu mút của polyline): ")
        {
            AllowNone = false
        });
        if (pick.Status != PromptStatus.OK)
            return null;

        var at = pick.Value;
        var dFirst = Dist2(at, first);
        var dLast = Dist2(at, last);
        if (Math.Abs(dFirst - dLast) < 1e-6)
        {
            editor.WriteMessage("\n[iSurvey] Điểm đầu không xác định (cách đều hai đầu). Chọn lại gần một đầu hơn.");
            return null;
        }

        var reversed = dLast < dFirst;
        startPoint = reversed ? last : first;
        endPoint = reversed ? first : last;
        return reversed;
    }

    public static bool TryLength(Database db, RouteRecord route, out double length)
    {
        length = 0;
        using var tr = db.TransactionManager.StartTransaction();
        var curve = OpenCurve(tr, db, route.PolylineHandle);
        if (curve is null)
        {
            tr.Commit();
            return false;
        }

        length = CurveLength(curve);
        tr.Commit();
        return length > 1e-6;
    }

    public static bool Reverse(Autodesk.AutoCAD.ApplicationServices.Document doc, RouteRecord route)
    {
        route.Reversed = !route.Reversed;
        ClearStations(doc, route);
        RouteStore.Save(doc.Database, route);
        return route.Reversed;
    }

    public static int BuildStations(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        RouteRecord route,
        double fromChainage,
        double toChainage,
        double step,
        out int missingZ)
    {
        missingZ = 0;
        if (step <= 1e-6)
            return 0;
        if (toChainage < fromChainage)
            (fromChainage, toChainage) = (toChainage, fromChainage);

        var terrain = ResolveTerrain(doc.Database, route);
        // Nạp TIN một lần + chỉ mục không gian — trước đây mỗi cọc quét lại mọi Face (đơ với đồng mức lớn).
        TinElevationIndex? elevIndex = null;
        if (terrain is not null)
        {
            var tris = TerrainService.LoadTinTriangles(doc, terrain);
            elevIndex = TinElevationIndex.Build(tris);
        }

        var stations = new List<StationRecord>();
        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            var curve = OpenCurve(tr, doc.Database, route.PolylineHandle);
            if (curve is null)
            {
                tr.Commit();
                return 0;
            }

            var length = CurveLength(curve);
            var start = route.StartChainage;
            var endChain = start + length;
            var from = Math.Max(fromChainage, start);
            var to = Math.Min(toChainage, endChain);
            if (to < from)
            {
                tr.Commit();
                return 0;
            }

            EraseStationEntities(tr, doc, route);
            EnsureApp(tr, doc.Database);
            EnsureLayer(tr, doc.Database, route.Layer);
            EnsureLayer(tr, doc.Database, StationLayer);
            var space = (BlockTableRecord)tr.GetObject(doc.Database.CurrentSpaceId, OpenMode.ForWrite);
            ResolveStationStyle(doc, curve, out var height, out var tick, out var textOffset);

            var estimate = Math.Max(1, (int)Math.Ceiling((to - from) / step) + 2);
            var progress = TaskProgressWindow.ShowNew(
                "iSurvey — Phát sinh cọc",
                "Đang phát sinh cọc trên tuyến",
                elevIndex is null
                    ? $"0 / ~{estimate:N0} cọc…"
                    : $"Đã nạp {elevIndex.TriangleCount:N0} tam giác — 0 / ~{estimate:N0} cọc…");
            try
            {
                for (var chain = from; chain <= to + 1e-6; chain += step)
                {
                    if (progress.Cancelled)
                        break;
                    var use = Math.Min(chain, to);
                    AddStation(tr, doc, space, curve, route, elevIndex, stations, use, start, length, height, tick, textOffset, ref missingZ, false);
                    if (stations.Count == 1 || stations.Count % 20 == 0)
                        progress.Report(stations.Count, estimate, $"Đã tạo {stations.Count:N0} cọc…");
                    if (Math.Abs(use - to) <= 1e-6)
                        break;
                }

                if (!progress.Cancelled
                    && (stations.Count == 0 || Math.Abs(stations[stations.Count - 1].Chainage - to) > 1e-4))
                    AddStation(tr, doc, space, curve, route, elevIndex, stations, to, start, length, height, tick, textOffset, ref missingZ, false);

                // Bắt buộc có cọc tại mọi đỉnh polyline nằm trong khoảng lý trình.
                if (!progress.Cancelled)
                {
                    progress.Report(stations.Count, estimate, "Đang thêm cọc tại đỉnh polyline…");
                    foreach (var alongCurve in VertexDistancesAlong(tr, curve))
                    {
                        if (progress.Cancelled)
                            break;
                        var distance = route.Reversed ? length - alongCurve : alongCurve;
                        var chainage = start + distance;
                        if (chainage < from - 1e-6 || chainage > to + 1e-6)
                            continue;
                        AddStation(tr, doc, space, curve, route, elevIndex, stations, chainage, start, length, height, tick, textOffset, ref missingZ, false);
                    }
                }

                stations.Sort((a, b) => a.Chainage.CompareTo(b.Chainage));
                progress.Report(stations.Count, Math.Max(stations.Count, 1), $"Hoàn tất {stations.Count:N0} cọc.");
                tr.Commit();
            }
            finally
            {
                progress.ForceClose();
            }
        }

        route.StationStep = step;
        route.Stations = stations;
        if (terrain is not null && string.IsNullOrWhiteSpace(route.TerrainId))
            route.TerrainId = terrain.Id;
        RouteStore.Save(doc.Database, route);
        doc.Editor.Regen();
        return stations.Count;
    }

    /// <summary>
    /// Tái phát sinh cọc im lặng (không dialog, không progress) khi polyline tim tuyến bị kéo/thêm/bớt đỉnh.
    /// Xóa sạch cọc cũ và vẽ lại cọc mới bám khít polyline hiện hành.
    /// </summary>
    public static int RegenerateStationsSilent(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        RouteRecord route,
        TinElevationIndex? elevIndex)
    {
        var step = ResolveDynamicStep(route);
        if (step <= 1e-6)
            return 0;

        var missingZ = 0;
        var manualStations = route.Stations?.Where(s => s.IsManual).ToList() ?? new List<StationRecord>();
        var stations = new List<StationRecord>();
        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            var curve = OpenCurve(tr, doc.Database, route.PolylineHandle);
            if (curve is null)
            {
                tr.Commit();
                return 0;
            }

            var length = CurveLength(curve);
            if (length <= 1e-6)
            {
                tr.Commit();
                return 0;
            }

            var start = route.StartChainage;
            var to = start + length;

            EraseStationEntities(tr, doc, route);
            EnsureApp(tr, doc.Database);
            EnsureLayer(tr, doc.Database, route.Layer);
            EnsureLayer(tr, doc.Database, StationLayer);
            var space = (BlockTableRecord)tr.GetObject(doc.Database.CurrentSpaceId, OpenMode.ForWrite);
            ResolveStationStyle(doc, curve, out var height, out var tick, out var textOffset);

            for (var chain = start; chain <= to + 1e-6; chain += step)
            {
                var use = Math.Min(chain, to);
                AddStation(tr, doc, space, curve, route, elevIndex, stations, use, start, length, height, tick, textOffset, ref missingZ, false);
                if (Math.Abs(use - to) <= 1e-6)
                    break;
            }

            if (stations.Count == 0 || Math.Abs(stations[stations.Count - 1].Chainage - to) > 1e-4)
                AddStation(tr, doc, space, curve, route, elevIndex, stations, to, start, length, height, tick, textOffset, ref missingZ, false);

            foreach (var alongCurve in VertexDistancesAlong(tr, curve))
            {
                var distance = route.Reversed ? length - alongCurve : alongCurve;
                var chainage = start + distance;
                if (chainage < start - 1e-6 || chainage > to + 1e-6)
                    continue;
                AddStation(tr, doc, space, curve, route, elevIndex, stations, chainage, start, length, height, tick, textOffset, ref missingZ, false);
            }

            // Giữ lại các cọc người dùng thêm thủ công: chiếu lại (X, Y) lên tim tuyến mới (ngưỡng 5 m).
            foreach (var manual in manualStations)
            {
                try
                {
                    var oldPt = new Point3d(manual.X, manual.Y, 0);
                    var on = curve.GetClosestPointTo(oldPt, false);
                    var dx = on.X - oldPt.X;
                    var dy = on.Y - oldPt.Y;
                    if (dx * dx + dy * dy > 25.0) // > 5 m: tuyến đã kéo đi quá xa vị trí cọc cũ
                        continue;
                    var along = Math.Max(0, Math.Min(length, curve.GetDistAtPoint(on)));
                    var distance = route.Reversed ? length - along : along;
                    var chainage = start + distance;
                    AddStation(tr, doc, space, curve, route, elevIndex, stations, chainage, start, length, height, tick, textOffset, ref missingZ, false, isManual: true);
                }
                catch
                {
                    // bỏ qua nếu không chiếu được
                }
            }

            stations.Sort((a, b) => a.Chainage.CompareTo(b.Chainage));
            tr.Commit();
        }

        route.StationStep = step;
        route.Stations = stations;
        RouteStore.Save(doc.Database, route);
        return stations.Count;
    }

    /// <summary>Suy luận bước cọc đều từ RouteRecord cũ (khi file chưa lưu StationStep).</summary>
    private static double ResolveDynamicStep(RouteRecord route)
    {
        if (route.StationStep > 1e-3)
            return route.StationStep;

        if (route.Stations is { Count: >= 3 })
        {
            var counts = new Dictionary<int, int>();
            for (var i = 1; i < route.Stations.Count; i++)
            {
                var diff = route.Stations[i].Chainage - route.Stations[i - 1].Chainage;
                if (diff < 1.0 || diff > 500.0)
                    continue;
                var rounded = (int)Math.Round(diff);
                if (Math.Abs(diff - rounded) > 0.05)
                    continue;
                counts[rounded] = counts.TryGetValue(rounded, out var c) ? c + 1 : 1;
            }

            if (counts.Count > 0)
            {
                var best = counts.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key).First().Key;
                if (best >= 1)
                    return best;
            }
        }

        return 20.0;
    }

    public static int ClearStations(Autodesk.AutoCAD.ApplicationServices.Document doc, RouteRecord route)
    {
        var count = route.Stations?.Count ?? 0;
        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            EraseStationEntities(tr, doc, route);
            tr.Commit();
        }

        route.Stations = new List<StationRecord>();
        RouteStore.Save(doc.Database, route);
        doc.Editor.Regen();
        return count;
    }

    /// <summary>
    /// Xóa tuyến: cọc, MCD gắn tuyến, bản ghi NOD. Có thể xóa luôn polyline tim nếu còn trên bản vẽ.
    /// Một lần LockDocument — an toàn khi gọi từ Idle (tránh eLockViolation).
    /// </summary>
    public static void DeleteRoute(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        RouteRecord route,
        bool erasePolyline)
    {
        if (doc is null || route is null)
            return;

        List<ProfileRecord> profiles;
        try
        {
            profiles = ProfileStore.Load(doc.Database)
                .Where(p => string.Equals(p.RouteId, route.Id, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        catch
        {
            profiles = new List<ProfileRecord>();
        }

        List<CrossSectionRecord> crossSections;
        try
        {
            crossSections = CrossSectionStore.Load(doc.Database)
                .Where(c => string.Equals(c.RouteId, route.Id, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        catch
        {
            crossSections = new List<CrossSectionRecord>();
        }

        using (doc.LockDocument())
        {
            foreach (var profile in profiles)
            {
                try
                {
                    ProfileDrawService.EraseHandles(doc, profile.EntityHandles, lockDocument: false);
                    ProfileStore.Remove(doc.Database, profile.Id);
                }
                catch
                {
                    // bỏ qua MCD hỏng
                }
            }

            foreach (var xs in crossSections)
            {
                try
                {
                    CrossSectionDrawService.EraseHandles(doc, xs.EntityHandles, lockDocument: false);
                    CrossSectionStore.Remove(doc.Database, xs.Id);
                }
                catch
                {
                    // bỏ qua TN hỏng
                }
            }

            using (var tr = doc.Database.TransactionManager.StartTransaction())
            {
                EraseStationEntities(tr, doc, route);
                if (erasePolyline && !string.IsNullOrWhiteSpace(route.PolylineHandle))
                {
                    try
                    {
                        var handle = new Handle(Convert.ToInt64(route.PolylineHandle.Trim(), 16));
                        if (doc.Database.TryGetObjectId(handle, out var id)
                            && !id.IsNull
                            && id.IsValid
                            && !id.IsErased
                            && tr.GetObject(id, OpenMode.ForWrite, true) is Entity ent
                            && !ent.IsErased)
                        {
                            ent.Erase();
                        }
                    }
                    catch
                    {
                        // polyline đã mất hoặc handle hỏng
                    }
                }

                tr.Commit();
            }

            RouteStore.Remove(doc.Database, route.Id);
        }

        try
        {
            doc.Editor.Regen();
        }
        catch
        {
            // bỏ qua
        }
    }

    public static RouteRecord? FindById(Database db, string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;
        foreach (var route in RouteStore.Load(db))
        {
            if (string.Equals(route.Id, id, StringComparison.OrdinalIgnoreCase))
                return route;
        }

        return null;
    }

    /// <summary>Xóa một cọc theo gạch hoặc chữ đã chọn trên bản vẽ.</summary>
    public static bool RemoveStationByEntity(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        ObjectId entityId,
        out string routeName,
        out string stationName)
    {
        routeName = "";
        stationName = "";
        RouteRecord? route = null;
        StationRecord? station = null;
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            if (tr.GetObject(entityId, OpenMode.ForRead) is not Entity entity || entity.IsErased)
            {
                tr.Commit();
                return false;
            }

            var handle = entity.Handle.ToString();
            var routes = RouteStore.Load(doc.Database);
            foreach (var item in routes)
            {
                if (item.Stations is null)
                    continue;
                foreach (var candidate in item.Stations)
                {
                    if (!string.Equals(candidate.MarkerHandle, handle, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(candidate.LabelHandle, handle, StringComparison.OrdinalIgnoreCase))
                        continue;
                    route = item;
                    station = candidate;
                    break;
                }

                if (station is not null)
                    break;
            }

            // Nếu không phải cọc trên bình đồ, kiểm tra đường dóng đứng trên MCD.
            if (station is null)
            {
                foreach (var profile in ProfileStore.Load(doc.Database))
                {
                    if (profile.StationLines is null)
                        continue;
                    var hit = profile.StationLines.FirstOrDefault(
                        s => string.Equals(s.LineHandle, handle, StringComparison.OrdinalIgnoreCase));
                    if (hit is null)
                        continue;
                    route = routes.FirstOrDefault(
                        r => string.Equals(r.Id, profile.RouteId, StringComparison.OrdinalIgnoreCase));
                    if (route?.Stations is not null)
                    {
                        station = route.Stations.FirstOrDefault(
                            st => Math.Abs(st.Chainage - hit.Chainage) <= 1e-3);
                    }

                    if (station is not null)
                        break;
                }
            }

            tr.Commit();
        }

        if (route is null || station is null)
            return false;
        routeName = route.Name;
        stationName = station.Name;
        return RemoveStation(doc, route, station);
    }

    public static bool RemoveStation(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        RouteRecord route,
        StationRecord station)
    {
        route.Stations ??= new List<StationRecord>();
        var index = -1;
        for (var i = 0; i < route.Stations.Count; i++)
        {
            if (ReferenceEquals(route.Stations[i], station)
                || (Math.Abs(route.Stations[i].Chainage - station.Chainage) <= 1e-4
                    && string.Equals(route.Stations[i].MarkerHandle, station.MarkerHandle, StringComparison.OrdinalIgnoreCase)))
            {
                index = i;
                break;
            }
        }

        if (index < 0)
            return false;

        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            EraseHandle(tr, doc.Database, route.Stations[index].MarkerHandle);
            EraseHandle(tr, doc.Database, route.Stations[index].LabelHandle);
            tr.Commit();
        }

        route.Stations.RemoveAt(index);
        RouteStore.Save(doc.Database, route);
        RouteDynamicUpdater.RedrawLinkedProfiles(doc, route);
        doc.Editor.Regen();
        return true;
    }

    /// <summary>Thêm cọc tại điểm pick: chiếu lên tim, lấy lý trình và Z.</summary>
    public static bool TryAddStationAtPoint(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        RouteRecord route,
        Point3d pick,
        bool replaceNear,
        out double chainage,
        out int missingZ)
    {
        chainage = 0;
        missingZ = 0;
        route.Stations ??= new List<StationRecord>();
        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            var curve = OpenCurve(tr, doc.Database, route.PolylineHandle);
            if (curve is null)
            {
                tr.Commit();
                return false;
            }

            var length = CurveLength(curve);
            Point3d on;
            double along;
            try
            {
                on = curve.GetClosestPointTo(pick, false);
                along = curve.GetDistAtPoint(on);
            }
            catch (Autodesk.AutoCAD.Runtime.Exception)
            {
                tr.Commit();
                return false;
            }

            along = Math.Max(0, Math.Min(length, along));
            var distance = route.Reversed ? length - along : along;
            chainage = route.StartChainage + distance;

            EnsureApp(tr, doc.Database);
            EnsureLayer(tr, doc.Database, StationLayer);
            var space = (BlockTableRecord)tr.GetObject(doc.Database.CurrentSpaceId, OpenMode.ForWrite);
            ResolveStationStyle(doc, curve, out var height, out var tick, out var textOffset);
            var terrain = ResolveTerrain(doc.Database, route);
            TinElevationIndex? elevIndex = null;
            if (terrain is not null)
                elevIndex = TinElevationIndex.Build(TerrainService.LoadTinTriangles(doc, terrain));
            var before = route.Stations.Count;
            AddStation(
                tr,
                doc,
                space,
                curve,
                route,
                elevIndex,
                route.Stations,
                chainage,
                route.StartChainage,
                length,
                height,
                tick,
                textOffset,
                ref missingZ,
                replaceNear,
                isManual: true);
            var chain = chainage;
            var added = route.Stations.Count > before
                || route.Stations.Exists(item => Math.Abs(item.Chainage - chain) <= 1e-4);
            tr.Commit();
            if (!added)
                return false;
        }

        route.Stations.Sort((a, b) => a.Chainage.CompareTo(b.Chainage));
        if (ResolveTerrain(doc.Database, route) is { } terrainKeep
            && string.IsNullOrWhiteSpace(route.TerrainId))
            route.TerrainId = terrainKeep.Id;
        RouteStore.Save(doc.Database, route);
        RouteDynamicUpdater.RedrawLinkedProfiles(doc, route);
        doc.Editor.Regen();
        return true;
    }

    /// <summary>Thêm cọc tại một lý trình cụ thể (dùng khi pick trực tiếp trên khung MCD).</summary>
    public static bool TryAddStationAtChainage(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        RouteRecord route,
        double chainage,
        bool replaceNear,
        out int missingZ)
    {
        missingZ = 0;
        route.Stations ??= new List<StationRecord>();
        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            var curve = OpenCurve(tr, doc.Database, route.PolylineHandle);
            if (curve is null)
            {
                tr.Commit();
                return false;
            }

            var length = CurveLength(curve);
            var minChain = route.StartChainage;
            var maxChain = route.StartChainage + length;
            chainage = Math.Max(minChain, Math.Min(maxChain, chainage));

            EnsureApp(tr, doc.Database);
            EnsureLayer(tr, doc.Database, StationLayer);
            var space = (BlockTableRecord)tr.GetObject(doc.Database.CurrentSpaceId, OpenMode.ForWrite);
            ResolveStationStyle(doc, curve, out var height, out var tick, out var textOffset);
            var terrain = ResolveTerrain(doc.Database, route);
            TinElevationIndex? elevIndex = null;
            if (terrain is not null)
                elevIndex = TinElevationIndex.Build(TerrainService.LoadTinTriangles(doc, terrain));
            var before = route.Stations.Count;
            AddStation(
                tr,
                doc,
                space,
                curve,
                route,
                elevIndex,
                route.Stations,
                chainage,
                route.StartChainage,
                length,
                height,
                tick,
                textOffset,
                ref missingZ,
                replaceNear,
                isManual: true);
            var added = route.Stations.Count > before
                || route.Stations.Exists(item => Math.Abs(item.Chainage - chainage) <= 1e-4);
            tr.Commit();
            if (!added)
                return false;
        }

        route.Stations.Sort((a, b) => a.Chainage.CompareTo(b.Chainage));
        if (ResolveTerrain(doc.Database, route) is { } terrainKeep
            && string.IsNullOrWhiteSpace(route.TerrainId))
            route.TerrainId = terrainKeep.Id;
        RouteStore.Save(doc.Database, route);
        RouteDynamicUpdater.RedrawLinkedProfiles(doc, route);
        doc.Editor.Regen();
        return true;
    }

    public static void ZoomTo(Autodesk.AutoCAD.ApplicationServices.Document doc, double x, double y)
    {
        try
        {
            var view = doc.Editor.GetCurrentView();
            view.CenterPoint = new Point2d(x, y);
            doc.Editor.SetCurrentView(view);
            doc.Editor.Regen();
        }
        catch (System.Exception)
        {
            // Bỏ qua nếu không đổi được view.
        }
    }

    private static TerrainRecord? ResolveTerrain(Database db, RouteRecord route)
    {
        var models = TerrainStore.Load(db);
        if (!string.IsNullOrWhiteSpace(route.TerrainId))
        {
            foreach (var model in models)
            {
                if (string.Equals(model.Id, route.TerrainId, StringComparison.OrdinalIgnoreCase))
                    return model;
            }
        }

        TerrainRecord? sole = null;
        foreach (var model in models)
        {
            if (model.TriangleCount == 0)
                continue;
            if (sole is not null)
                return null;
            sole = model;
        }

        return sole;
    }

    private static void AddStation(
        Transaction tr,
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        BlockTableRecord space,
        Curve curve,
        RouteRecord route,
        TinElevationIndex? elevIndex,
        List<StationRecord> stations,
        double chainage,
        double start,
        double length,
        double height,
        double tick,
        double textOffset,
        ref int missingZ,
        bool replaceExisting,
        bool isManual = false)
    {
        for (var i = stations.Count - 1; i >= 0; i--)
        {
            if (Math.Abs(stations[i].Chainage - chainage) > 1e-4)
                continue;
            if (!replaceExisting)
                return;
            EraseHandle(tr, doc.Database, stations[i].MarkerHandle);
            EraseHandle(tr, doc.Database, stations[i].LabelHandle);
            stations.RemoveAt(i);
        }

        var distance = chainage - start;
        if (distance < -1e-6 || distance > length + 1e-6)
            return;
        var along = route.Reversed ? length - distance : distance;
        along = Math.Max(0, Math.Min(length, along));

        Point3d point;
        Vector3d tangent;
        try
        {
            point = curve.GetPointAtDist(along);
            var param = curve.GetParameterAtDistance(along);
            tangent = curve.GetFirstDerivative(param);
        }
        catch (Autodesk.AutoCAD.Runtime.Exception)
        {
            return;
        }

        var hasZ = false;
        var z = 0.0;
        if (elevIndex is not null && TerrainService.TryQuery(elevIndex, point.X, point.Y, out var tinZ))
        {
            z = tinZ;
            hasZ = true;
        }
        else
            missingZ++;

        var name = FormatChainage(chainage);
        var at = new Point3d(point.X, point.Y, hasZ ? z : point.Z);
        var flat = new Vector2d(tangent.X, tangent.Y);
        if (flat.Length <= 1e-9)
            flat = new Vector2d(1, 0);
        else
            flat = flat.GetNormal();
        var perp = new Vector2d(-flat.Y, flat.X);
        var half = tick * 0.5;
        var a = new Point3d(at.X - perp.X * half, at.Y - perp.Y * half, at.Z);
        var b = new Point3d(at.X + perp.X * half, at.Y + perp.Y * half, at.Z);
        var marker = new Line(a, b);
        marker.SetDatabaseDefaults();
        marker.Layer = StationLayer;
        marker.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, 3);
        space.AppendEntity(marker);
        tr.AddNewlyCreatedDBObject(marker, true);
        Tag(marker, route.Id);

        // Chữ dọc theo gạch cọc (vuông góc tuyến), luôn đọc được (không úp).
        var textDir = perp;
        var rotation = Math.Atan2(textDir.Y, textDir.X);
        if (rotation > Math.PI / 2.0 || rotation <= -Math.PI / 2.0)
        {
            rotation += Math.PI;
            textDir = new Vector2d(-textDir.X, -textDir.Y);
        }

        var labelOffset = textDir * textOffset;
        var label = new DBText();
        label.SetDatabaseDefaults();
        label.Layer = StationLayer;
        label.Height = height;
        label.Rotation = rotation;
        label.TextString = hasZ
            ? name + "  Z=" + z.ToString("0.000", CultureInfo.CurrentCulture)
            : name + "  (chưa có Z)";
        label.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, 3);
        label.Justify = AttachmentPoint.MiddleLeft;
        label.AlignmentPoint = new Point3d(at.X + labelOffset.X, at.Y + labelOffset.Y, at.Z);
        space.AppendEntity(label);
        tr.AddNewlyCreatedDBObject(label, true);
        Tag(label, route.Id);

        stations.Add(new StationRecord
        {
            Name = name,
            Chainage = chainage,
            X = at.X,
            Y = at.Y,
            Z = z,
            HasZ = hasZ,
            MarkerHandle = marker.Handle.ToString(),
            LabelHandle = label.Handle.ToString(),
            IsManual = isManual
        });
    }

    public static string FormatChainage(double metres)
    {
        var sign = metres < 0 ? "-" : "";
        var abs = Math.Abs(metres);
        var km = Math.Floor(abs / 1000.0);
        var rem = abs - km * 1000.0;
        return sign + "Km" + km.ToString("0", CultureInfo.InvariantCulture)
            + "+" + rem.ToString("000.000", CultureInfo.InvariantCulture);
    }

    private static double CurveLength(Curve curve) =>
        curve.GetDistanceAtParameter(curve.EndParam) - curve.GetDistanceAtParameter(curve.StartParam);

    /// <summary>Khoảng cách dọc curve tại từng đỉnh polyline (không trùng điểm đầu/cuối khép kín).</summary>
    private static List<double> VertexDistancesAlong(Transaction tr, Curve curve)
    {
        var list = new List<double>();
        var length = CurveLength(curve);
        void AddDist(Point3d point)
        {
            try
            {
                var on = curve.GetClosestPointTo(point, false);
                var dist = curve.GetDistAtPoint(on);
                foreach (var existing in list)
                {
                    if (Math.Abs(existing - dist) <= 1e-4)
                        return;
                }

                if (dist < -1e-6 || dist > length + 1e-6)
                    return;
                list.Add(Math.Max(0, Math.Min(length, dist)));
            }
            catch (Autodesk.AutoCAD.Runtime.Exception)
            {
                // Bỏ đỉnh không nằm trên curve.
            }
        }

        if (curve is Polyline polyline)
        {
            var count = polyline.NumberOfVertices;
            for (var i = 0; i < count; i++)
            {
                if (polyline.Closed && i == count - 1 && count > 1
                    && Dist2(polyline.GetPoint3dAt(0), polyline.GetPoint3dAt(i)) <= 1e-8)
                    continue;
                AddDist(polyline.GetPoint3dAt(i));
            }
        }
        else if (curve is Polyline3d poly3)
        {
            foreach (ObjectId id in poly3)
            {
                if (tr.GetObject(id, OpenMode.ForRead) is PolylineVertex3d vertex)
                    AddDist(vertex.Position);
            }
        }
        else if (curve is Polyline2d poly2)
        {
            foreach (ObjectId id in poly2)
            {
                if (tr.GetObject(id, OpenMode.ForRead) is Vertex2d vertex)
                    AddDist(vertex.Position);
            }
        }
        else
        {
            AddDist(curve.StartPoint);
            AddDist(curve.EndPoint);
        }

        list.Sort();
        return list;
    }

    private static double Dist2(Point3d a, Point3d b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return dx * dx + dy * dy;
    }

    private static Curve? OpenCurve(Transaction tr, Database db, string handle)
    {
        if (!long.TryParse(handle, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
            return null;
        var id = db.GetObjectId(false, new Handle(value), 0);
        if (!id.IsValid || id.IsErased)
            return null;
        return tr.GetObject(id, OpenMode.ForRead) as Curve;
    }

    /// <summary>
    /// Xóa cọc của tuyến: trước theo handle đã lưu, sau đó quét lớp cọc và xóa mọi thực thể
    /// mang thẻ XData của tuyến (bắt cọc mồ côi mà handle không còn trong bản ghi).
    /// </summary>
    private static void EraseStationEntities(Transaction tr, Autodesk.AutoCAD.ApplicationServices.Document doc, RouteRecord route)
    {
        var db = doc.Database;
        if (route.Stations is not null)
        {
            foreach (var station in route.Stations)
            {
                EraseHandle(tr, db, station.MarkerHandle);
                EraseHandle(tr, db, station.LabelHandle);
            }
        }

        EraseTaggedStations(tr, db, route.Id);
    }

    private static void EraseTaggedStations(Transaction tr, Database db, string routeId)
    {
        if (string.IsNullOrWhiteSpace(routeId))
            return;
        var tag = Clip(routeId);
        var space = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForRead);
        var toErase = new List<ObjectId>();
        foreach (ObjectId id in space)
        {
            if (tr.GetObject(id, OpenMode.ForRead, true) is not Entity ent || ent.IsErased)
                continue;
            if (!string.Equals(ent.Layer, StationLayer, StringComparison.OrdinalIgnoreCase))
                continue;
            var xd = ent.GetXDataForApplication(AppName);
            if (xd is null)
                continue;
            foreach (TypedValue tv in xd)
            {
                if (tv.TypeCode == (int)DxfCode.ExtendedDataAsciiString
                    && string.Equals(tv.Value as string, tag, StringComparison.Ordinal))
                {
                    toErase.Add(id);
                    break;
                }
            }
        }

        foreach (var id in toErase)
        {
            if (tr.GetObject(id, OpenMode.ForWrite, true) is Entity ent && !ent.IsErased)
                ent.Erase();
        }
    }

    private static void EraseHandle(Transaction tr, Database db, string handle)
    {
        if (string.IsNullOrWhiteSpace(handle))
            return;
        if (!long.TryParse(handle, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
            return;
        var id = db.GetObjectId(false, new Handle(value), 0);
        if (!id.IsValid || id.IsErased)
            return;
        if (tr.GetObject(id, OpenMode.ForWrite, true) is Entity entity && !entity.IsErased)
            entity.Erase();
    }

    private static void Tag(Entity entity, string routeId)
    {
        entity.XData = new ResultBuffer(
            new TypedValue((int)DxfCode.ExtendedDataRegAppName, AppName),
            new TypedValue((int)DxfCode.ExtendedDataAsciiString, Clip(routeId)));
    }

    private static void EnsureApp(Transaction tr, Database db)
    {
        var table = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
        if (table.Has(AppName))
            return;
        table.UpgradeOpen();
        var record = new RegAppTableRecord { Name = AppName };
        table.Add(record);
        tr.AddNewlyCreatedDBObject(record, true);
    }

    private static void EnsureLayer(Transaction tr, Database db, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            name = "iSurvey_Tuyen";
        var table = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
        if (table.Has(name))
            return;
        table.UpgradeOpen();
        var layer = new LayerTableRecord { Name = name };
        table.Add(layer);
        tr.AddNewlyCreatedDBObject(layer, true);
    }

    private static void ResolveStationStyle(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        Curve curve,
        out double height,
        out double tick,
        out double textOffset)
    {
        var style = StationStyleStore.Load();
        // Cao chữ quá lớn (vd. từng lưu theo zoom toàn tuyến) → bỏ, dùng ước lượng theo tỷ lệ.
        height = style.TextHeight > 1e-9 && style.TextHeight <= MaxReasonableTextHeight
            ? style.TextHeight
            : EstimateTextHeight();
        tick = style.TickLength > 1e-9 && style.TickLength <= MaxReasonableTickLength
            ? style.TickLength
            : Math.Max(height * 2.5, height);
        if (style.UsePolylineWidth)
        {
            var width = TryPolylineWidth(curve);
            var factor = style.WidthFactor > 1e-9 ? style.WidthFactor : 1.0;
            if (width > 1e-9)
                tick = width * factor;
        }

        // Offset hàng trăm mét (lưu nhầm) làm chữ lệch xa tim — bỏ qua, dùng tự động.
        textOffset = style.TextOffset > 1e-9 && style.TextOffset <= MaxReasonableTextOffset
            ? style.TextOffset
            : tick * 0.55 + height * 0.35;
    }

    /// <summary>Cỡ chữ trên giấy (mm) — cùng quy ước GOC.</summary>
    private const double StationTextHeightMm = 2.5;

    /// <summary>Tỷ lệ bản đồ mặc định khi không nhập tay (1:M).</summary>
    private const int DefaultMapScale = 1000;

    private const double MaxReasonableTextHeight = 20.0;
    private const double MaxReasonableTickLength = 50.0;
    private const double MaxReasonableTextOffset = 50.0;

    /// <summary>Độ rộng polyline tim (ConstantWidth hoặc trung bình Start/EndWidth).</summary>
    private static double TryPolylineWidth(Curve curve)
    {
        if (curve is not Polyline polyline)
            return 0;
        if (polyline.ConstantWidth > 1e-9)
            return polyline.ConstantWidth;
        if (polyline.NumberOfVertices < 1)
            return 0;
        var sum = 0.0;
        var count = 0;
        for (var i = 0; i < polyline.NumberOfVertices; i++)
        {
            try
            {
                var start = polyline.GetStartWidthAt(i);
                var end = polyline.GetEndWidthAt(i);
                var mid = (start + end) * 0.5;
                if (mid > 1e-9)
                {
                    sum += mid;
                    count++;
                }
            }
            catch (Autodesk.AutoCAD.Runtime.Exception)
            {
                // Bỏ đỉnh không đọc được độ rộng.
            }
        }

        return count == 0 ? 0 : sum / count;
    }

    /// <summary>
    /// Cao chữ theo tỷ lệ bản đồ (không theo zoom khung nhìn).
    /// 2,5 mm giấy @ 1:1000 → 2,5 m trên model.
    /// </summary>
    private static double EstimateTextHeight() =>
        StationTextHeightMm * DefaultMapScale / 1000.0;

    private static string Clip(string text) =>
        text.Length <= 255 ? text : text.Substring(0, 255);
}
