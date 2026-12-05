using System.Globalization;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using iSurvey.Modules.Profile;
using iSurvey.Modules.Terrain;
using iSurvey.UI.Palette;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace iSurvey.Modules.Tuyen;

/// <summary>
/// Cập nhật động Tuyến → Cọc → Mặt cắt dọc khi người dùng kéo đỉnh, thêm/bớt đỉnh,
/// hoặc di chuyển polyline tim tuyến (giống cơ chế dynamic của Civil 3D).
///
/// Cơ chế: khi rảnh (Application.Idle, không có lệnh đang chạy) hệ thống so sánh
/// "chữ ký hình học" (các đỉnh + chiều dài) của mọi polyline tuyến với lần xử lý trước.
/// Khác biệt được xác nhận ổn định trong một khoảng ngắn thì sinh lại cọc và vẽ lại MCD.
/// Không phụ thuộc sự kiện ObjectModified (vốn không đáng tin khi kéo grip).
/// </summary>
public static class RouteDynamicUpdater
{
    /// <summary>Hình học phải giữ nguyên khoảng này (ms) mới coi là đã kéo xong.</summary>
    private const double StableMs = 180;

    /// <summary>Khoảng cách giữa hai lần kiểm tra khi rảnh (ms).</summary>
    private const double PollIntervalMs = 250;

    private static bool _watching;
    private static bool _isUpdating;
    private static DateTime _lastPollUtc = DateTime.MinValue;

    // Chữ ký hình học đã xử lý (hoặc đường cơ sở) của từng polyline tuyến.
    private static readonly Dictionary<(Database Db, string Key), string> Signatures = new();
    // Chữ ký đang chờ ổn định, kèm thời điểm bắt đầu thấy thay đổi.
    private static readonly Dictionary<(Database Db, string Key), (string Sig, DateTime SinceUtc)> Pending = new();
    private static readonly Dictionary<Database, HashSet<string>> RouteHandleCache = new();
    private static readonly Dictionary<Database, List<(string RouteId, double Chainage, string Handle)>> StationHandleCache = new();
    private static readonly Dictionary<Database, List<(string ProfileId, string Name, List<string> Handles)>> ProfileHandleCache = new();
    private static readonly Dictionary<(Database Db, string TerrainId), TinElevationIndex> TinCache = new();

    /// <summary>Bật / tắt cập nhật động toàn cục (mặc định Bật).</summary>
    public static bool IsEnabled { get; set; } = true;

    public static void Watch()
    {
        if (_watching)
            return;
        _watching = true;

        var dm = AcadApp.DocumentManager;
        dm.DocumentActivated += OnDocumentActivated;
        dm.DocumentToBeDestroyed += OnDocumentToBeDestroyed;
        AcadApp.Idle += OnIdle;
    }

    public static void Stop()
    {
        if (!_watching)
            return;
        _watching = false;

        var dm = AcadApp.DocumentManager;
        dm.DocumentActivated -= OnDocumentActivated;
        dm.DocumentToBeDestroyed -= OnDocumentToBeDestroyed;
        AcadApp.Idle -= OnIdle;
    }

    /// <summary>Làm mới cache handle tuyến/cọc của một bản vẽ (gọi sau khi tạo/lưu tuyến hoặc MCD).</summary>
    public static void InvalidateRouteCache(Database? db)
    {
        if (db is null)
            return;
        RouteHandleCache.Remove(db);
        StationHandleCache.Remove(db);
        ProfileHandleCache.Remove(db);
    }

    /// <summary>Xóa cache chỉ mục TIN của một bản vẽ (gọi sau khi XAYMOHINH).</summary>
    public static void InvalidateTinCache(Database? db)
    {
        if (db is null)
            return;
        var keys = TinCache.Keys.Where(k => ReferenceEquals(k.Db, db)).ToList();
        foreach (var k in keys)
            TinCache.Remove(k);
    }

    private static void OnDocumentActivated(object? sender, DocumentCollectionEventArgs e)
    {
        if (e.Document?.Database is { } db)
            InvalidateRouteCache(db);
    }

    private static void OnDocumentToBeDestroyed(object? sender, DocumentCollectionEventArgs e)
    {
        var db = e.Document?.Database;
        if (db is null)
            return;

        RouteHandleCache.Remove(db);
        StationHandleCache.Remove(db);
        ProfileHandleCache.Remove(db);
        InvalidateTinCache(db);
        foreach (var k in Signatures.Keys.Where(k => ReferenceEquals(k.Db, db)).ToList())
            Signatures.Remove(k);
        foreach (var k in Pending.Keys.Where(k => ReferenceEquals(k.Db, db)).ToList())
            Pending.Remove(k);
    }

    private static void OnIdle(object? sender, EventArgs e)
    {
        if (_isUpdating)
            return;

        var now = DateTime.UtcNow;
        if ((now - _lastPollUtc).TotalMilliseconds < PollIntervalMs)
            return;
        _lastPollUtc = now;

        // Đang kéo grip / lệnh khác đang chạy: chờ lệnh kết thúc rồi mới so sánh.
        if (IsCommandActive())
            return;

        var docs = new List<Document>();
        foreach (Document d in AcadApp.DocumentManager)
            docs.Add(d);

        foreach (var doc in docs)
        {
            try
            {
                PollDocument(doc, now, regenerate: IsEnabled);
            }
            catch
            {
                // bỏ qua: sẽ thử lại ở lần Idle sau
            }
        }
    }

    /// <summary>
    /// So sánh hình học các polyline tuyến của một bản vẽ với chữ ký đã biết.
    /// Khi tắt tính năng vẫn cập nhật chữ ký (không sinh lại cọc) để lần bật sau không tự chạy lại.
    /// </summary>
    private static void PollDocument(Document doc, DateTime now, bool regenerate)
    {
        var db = doc.Database;
        if (db is null)
            return;

        var handles = GetRouteHandles(db);
        if (handles.Count == 0)
            return;

        var stable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var tr = db.TransactionManager.StartTransaction())
        {
            foreach (var handle in handles)
            {
                var key = (db, Key: handle);
                var sig = ReadSignature(tr, db, handle);
                if (sig is null)
                    continue; // polyline đã xóa hoặc không mở được

                if (!Signatures.TryGetValue(key, out var known))
                {
                    // Đường cơ sở: lần đầu thấy tuyến này.
                    Signatures[key] = sig;
                    continue;
                }

                if (sig == known)
                {
                    Pending.Remove(key);
                    continue;
                }

                if (!Pending.TryGetValue(key, out var p) || p.Sig != sig)
                {
                    Pending[key] = (sig, now);
                    continue;
                }

                if ((now - p.SinceUtc).TotalMilliseconds < StableMs)
                    continue;

                Pending.Remove(key);
                Signatures[key] = sig;
                if (regenerate)
                    stable.Add(handle);
            }
            tr.Commit();
        }

        if (stable.Count > 0)
        {
            UpdateDocumentRoutes(doc, stable);
            return;
        }

        // Dọn bản ghi mồ côi vẫn chạy khi tắt cập nhật động — đây là đồng bộ xóa, không phải sinh lại cọc.
        PollErasedStations(doc);
        PollErasedProfiles(doc);
        PollErasedRoutes(doc);
    }

    /// <summary>Vẽ lại mọi MCD gắn với một tuyến (dùng sau khi thêm/xóa cọc thủ công).</summary>
    public static void RedrawLinkedProfiles(Document doc, RouteRecord route)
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
            return;
        }

        if (profiles.Count == 0)
        {
            InvalidateRouteCache(doc.Database);
            return;
        }

        _isUpdating = true;
        try
        {
            using var docLock = doc.LockDocument();
            foreach (var profile in profiles)
            {
                try
                {
                    var opts = profile.ToOptions();
                    var insert = new Point3d(profile.InsertX, profile.InsertY, 0);
                    var updated = ProfileDrawService.Draw(
                        doc, route, opts, insert,
                        existingId: profile.Id,
                        eraseHandles: profile.EntityHandles);
                    ProfileStore.Save(doc.Database, updated);
                }
                catch (System.Exception ex)
                {
                    doc.Editor.WriteMessage($"\n[iSurvey] Cập nhật MCD '{profile.Name}' không thành công: {ex.Message}");
                }
            }

            InvalidateRouteCache(doc.Database);
            try
            {
                doc.Editor.UpdateScreen();
            }
            catch
            {
                // bỏ qua
            }
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private static void PollErasedStations(Document doc)
    {
        var db = doc.Database;
        var entries = GetStationHandles(db);
        if (entries.Count == 0)
            return;

        var erased = new List<(string RouteId, double Chainage)>();
        foreach (var entry in entries)
        {
            if (IsHandleErased(db, entry.Handle))
                erased.Add((entry.RouteId, entry.Chainage));
        }

        if (erased.Count == 0)
            return;

        CleanupErasedStations(doc, erased);
    }

    /// <summary>
    /// Khi người dùng ERASE/Delete polyline tim tuyến, gỡ bản ghi Tuyến (+ cọc + MCD gắn) khỏi NOD và làm mới BANGIS.
    /// </summary>
    private static void PollErasedRoutes(Document doc)
    {
        List<RouteRecord> routes;
        try
        {
            routes = RouteStore.Load(doc.Database);
        }
        catch
        {
            return;
        }

        if (routes.Count == 0)
            return;

        var doomed = new List<RouteRecord>();
        foreach (var route in routes)
        {
            if (string.IsNullOrWhiteSpace(route.PolylineHandle))
            {
                doomed.Add(route);
                continue;
            }

            if (IsHandleGone(doc.Database, route.PolylineHandle.Trim()))
                doomed.Add(route);
        }

        if (doomed.Count == 0)
            return;

        _isUpdating = true;
        try
        {
            foreach (var route in doomed)
            {
                try
                {
                    var name = route.Name;
                    RouteService.DeleteRoute(doc, route, erasePolyline: false);
                    doc.Editor.WriteMessage(
                        "\n[iSurvey] Đã gỡ tuyến \"" + name + "\" khỏi BANGIS (polyline tim đã bị xóa).");
                }
                catch (System.Exception ex)
                {
                    doc.Editor.WriteMessage(
                        "\n[iSurvey] Không gỡ được tuyến \"" + route.Name + "\": " + ex.Message);
                }
            }

            try
            {
                SurveyPaletteManager.Reload();
            }
            catch
            {
                // bỏ qua
            }
        }
        finally
        {
            _isUpdating = false;
        }
    }

    /// <summary>
    /// Khi người dùng ERASE/Delete toàn bộ hình MCD trên bản vẽ, gỡ bản ghi Trắc dọc khỏi NOD và làm mới BANGIS.
    /// Chỉ xóa khi mọi handle của mặt cắt đã mất hoặc erased — xóa một phần thì giữ bản ghi.
    /// </summary>
    private static void PollErasedProfiles(Document doc)
    {
        var db = doc.Database;
        var entries = GetProfileHandles(db);
        if (entries.Count == 0)
            return;

        var doomed = new List<(string ProfileId, string Name)>();
        foreach (var entry in entries)
        {
            if (entry.Handles.Count == 0)
            {
                doomed.Add((entry.ProfileId, entry.Name));
                continue;
            }

            var anyAlive = false;
            foreach (var handle in entry.Handles)
            {
                if (!IsHandleGone(db, handle))
                {
                    anyAlive = true;
                    break;
                }
            }

            if (!anyAlive)
                doomed.Add((entry.ProfileId, entry.Name));
        }

        if (doomed.Count == 0)
            return;

        _isUpdating = true;
        try
        {
            using var docLock = doc.LockDocument();
            foreach (var item in doomed)
            {
                try
                {
                    if (ProfileStore.Remove(db, item.ProfileId))
                        doc.Editor.WriteMessage("\n[iSurvey] Đã gỡ mặt cắt «" + item.Name + "» khỏi Trắc dọc (hình vẽ đã bị xóa).");
                }
                catch (System.Exception ex)
                {
                    doc.Editor.WriteMessage("\n[iSurvey] Không gỡ được mặt cắt «" + item.Name + "»: " + ex.Message);
                }
            }

            ProfileHandleCache.Remove(db);
            try
            {
                SurveyPaletteManager.Reload();
            }
            catch
            {
                // bỏ qua
            }
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private static List<(string ProfileId, string Name, List<string> Handles)> GetProfileHandles(Database db)
    {
        if (ProfileHandleCache.TryGetValue(db, out var list))
            return list;

        list = new List<(string ProfileId, string Name, List<string> Handles)>();
        try
        {
            foreach (var profile in ProfileStore.Load(db))
            {
                var handles = new List<string>();
                if (profile.EntityHandles is not null)
                {
                    foreach (var h in profile.EntityHandles)
                    {
                        if (!string.IsNullOrWhiteSpace(h))
                            handles.Add(h.Trim());
                    }
                }

                list.Add((profile.Id, profile.Name ?? profile.Id, handles));
            }
        }
        catch
        {
            return list;
        }

        ProfileHandleCache[db] = list;
        return list;
    }

    /// <summary>Handle không còn trên bản vẽ hoặc đã erased.</summary>
    private static bool IsHandleGone(Database db, string handle)
    {
        try
        {
            if (!long.TryParse(handle, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
                return true;
            if (!db.TryGetObjectId(new Handle(value), out var id) || id.IsNull)
                return true;
            return !id.IsValid || id.IsErased;
        }
        catch
        {
            return true;
        }
    }

    private static List<(string RouteId, double Chainage, string Handle)> GetStationHandles(Database db)
    {
        if (StationHandleCache.TryGetValue(db, out var list))
            return list;

        list = new List<(string RouteId, double Chainage, string Handle)>();
        try
        {
            foreach (var route in RouteStore.Load(db))
            {
                if (route.Stations is null)
                    continue;
                foreach (var st in route.Stations)
                {
                    if (!string.IsNullOrWhiteSpace(st.MarkerHandle))
                        list.Add((route.Id, st.Chainage, st.MarkerHandle.Trim()));
                    if (!string.IsNullOrWhiteSpace(st.LabelHandle))
                        list.Add((route.Id, st.Chainage, st.LabelHandle.Trim()));
                }
            }

            foreach (var profile in ProfileStore.Load(db))
            {
                if (profile.StationLines is null)
                    continue;
                foreach (var sl in profile.StationLines)
                {
                    if (!string.IsNullOrWhiteSpace(sl.LineHandle))
                        list.Add((profile.RouteId, sl.Chainage, sl.LineHandle.Trim()));
                }
            }
        }
        catch
        {
            return list;
        }

        StationHandleCache[db] = list;
        return list;
    }

    private static bool IsHandleErased(Database db, string handle)
    {
        try
        {
            if (!long.TryParse(handle, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
                return false;
            var id = db.GetObjectId(false, new Handle(value), 0);
            return id.IsValid && id.IsErased;
        }
        catch
        {
            return false;
        }
    }

    private static void CleanupErasedStations(Document doc, List<(string RouteId, double Chainage)> erased)
    {
        List<RouteRecord> routes;
        try
        {
            routes = RouteStore.Load(doc.Database);
        }
        catch
        {
            return;
        }

        _isUpdating = true;
        try
        {
            using var docLock = doc.LockDocument();
            var touchedRoutes = new List<RouteRecord>();
            using (var tr = doc.Database.TransactionManager.StartTransaction())
            {
                foreach (var group in erased.GroupBy(e => e.RouteId, StringComparer.OrdinalIgnoreCase))
                {
                    var route = routes.FirstOrDefault(r => string.Equals(r.Id, group.Key, StringComparison.OrdinalIgnoreCase));
                    if (route?.Stations is null)
                        continue;

                    var removedAny = false;
                    foreach (var chain in group.Select(g => g.Chainage))
                    {
                        for (var i = route.Stations.Count - 1; i >= 0; i--)
                        {
                            if (Math.Abs(route.Stations[i].Chainage - chain) > 1e-3)
                                continue;
                            EraseHandleIfAlive(tr, doc.Database, route.Stations[i].MarkerHandle);
                            EraseHandleIfAlive(tr, doc.Database, route.Stations[i].LabelHandle);
                            route.Stations.RemoveAt(i);
                            removedAny = true;
                        }
                    }

                    if (removedAny)
                        touchedRoutes.Add(route);
                }

                tr.Commit();
            }

            foreach (var route in touchedRoutes)
            {
                RouteStore.Save(doc.Database, route);
                var profiles = ProfileStore.Load(doc.Database)
                    .Where(p => string.Equals(p.RouteId, route.Id, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (var profile in profiles)
                {
                    try
                    {
                        var opts = profile.ToOptions();
                        var insert = new Point3d(profile.InsertX, profile.InsertY, 0);
                        var updated = ProfileDrawService.Draw(
                            doc, route, opts, insert,
                            existingId: profile.Id,
                            eraseHandles: profile.EntityHandles);
                        ProfileStore.Save(doc.Database, updated);
                    }
                    catch
                    {
                        // bỏ qua nếu còn < 2 cọc
                    }
                }
            }

            InvalidateRouteCache(doc.Database);
            if (touchedRoutes.Count > 0)
            {
                try
                {
                    doc.Editor.UpdateScreen();
                    SurveyPaletteManager.Reload();
                }
                catch
                {
                    // bỏ qua
                }
            }
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private static void EraseHandleIfAlive(Transaction tr, Database db, string handle)
    {
        if (string.IsNullOrWhiteSpace(handle))
            return;
        try
        {
            if (!long.TryParse(handle, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
                return;
            var id = db.GetObjectId(false, new Handle(value), 0);
            if (!id.IsValid || id.IsErased)
                return;
            var obj = tr.GetObject(id, OpenMode.ForWrite, false);
            if (!obj.IsErased)
                obj.Erase();
        }
        catch
        {
            // bỏ qua
        }
    }

    /// <summary>Tập handle (chữ hoa) các polyline tuyến của bản vẽ, có cache.</summary>
    private static HashSet<string> GetRouteHandles(Database db)
    {
        if (RouteHandleCache.TryGetValue(db, out var set))
            return set;

        set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var r in RouteStore.Load(db))
            {
                if (!string.IsNullOrWhiteSpace(r.PolylineHandle))
                    set.Add(r.PolylineHandle.Trim());
            }
        }
        catch
        {
            // bỏ qua khi bản vẽ đang đóng/chưa sẵn sàng; không cache để thử lại sau
            return set;
        }

        RouteHandleCache[db] = set;
        return set;
    }

    /// <summary>Chữ ký hình học: loại, chiều dài và toạ độ các đỉnh. Null nếu không đọc được.</summary>
    private static string? ReadSignature(Transaction tr, Database db, string handle)
    {
        try
        {
            if (!long.TryParse(handle, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
                return null;
            var id = db.GetObjectId(false, new Handle(value), 0);
            if (!id.IsValid || id.IsErased)
                return null;
            if (tr.GetObject(id, OpenMode.ForRead) is not Curve curve)
                return null;

            var sb = new StringBuilder();
            sb.Append(curve.GetType().Name).Append('|');
            sb.Append(curve.GetDistanceAtParameter(curve.EndParam).ToString("F4", CultureInfo.InvariantCulture)).Append('|');

            if (curve is Autodesk.AutoCAD.DatabaseServices.Polyline pl)
            {
                for (var i = 0; i < pl.NumberOfVertices; i++)
                {
                    var p = pl.GetPoint3dAt(i);
                    AppendPoint(sb, p);
                }
            }
            else
            {
                AppendPoint(sb, curve.StartPoint);
                AppendPoint(sb, curve.EndPoint);
            }
            return sb.ToString();
        }
        catch
        {
            return null;
        }
    }

    private static void AppendPoint(StringBuilder sb, Point3d p)
    {
        sb.Append(p.X.ToString("F4", CultureInfo.InvariantCulture)).Append(',')
          .Append(p.Y.ToString("F4", CultureInfo.InvariantCulture)).Append(';');
    }

    private static void UpdateDocumentRoutes(Document doc, HashSet<string> changedHandles)
    {
        List<RouteRecord> routes;
        List<ProfileRecord> profiles;
        try
        {
            routes = RouteStore.Load(doc.Database);
            var cache = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in routes)
            {
                if (!string.IsNullOrWhiteSpace(r.PolylineHandle))
                    cache.Add(r.PolylineHandle.Trim());
            }
            RouteHandleCache[doc.Database] = cache;
            if (!changedHandles.Any(h => cache.Contains(h)))
                return;
            profiles = ProfileStore.Load(doc.Database);
        }
        catch
        {
            return;
        }

        _isUpdating = true;
        try
        {
            // Khóa bản vẽ cho cả chuỗi: cọc + lưu bản ghi tuyến + lưu MCD (Idle không có khóa sẵn).
            using var docLock = doc.LockDocument();
            var anyUpdated = false;
            foreach (var route in routes)
            {
                if (string.IsNullOrWhiteSpace(route.PolylineHandle)
                    || !changedHandles.Contains(route.PolylineHandle.Trim()))
                    continue;

                try
                {
                    // 1. Sinh lại cọc bám khít polyline mới (xóa sạch cọc cũ, không để trơ lại).
                    var hasStations = route.Stations is { Count: > 0 } || route.StationStep > 1e-3;
                    if (hasStations)
                    {
                        var elevIndex = GetOrBuildTinIndex(doc, route.TerrainId);
                        RouteService.RegenerateStationsSilent(doc, route, elevIndex);
                        anyUpdated = true;
                    }

                    // 2. Vẽ lại mọi MCD gắn với tuyến này tại đúng vị trí InsertX/InsertY cũ.
                    foreach (var profile in profiles.Where(p => string.Equals(p.RouteId, route.Id, StringComparison.OrdinalIgnoreCase)))
                    {
                        try
                        {
                            var opts = profile.ToOptions();
                            var insert = new Point3d(profile.InsertX, profile.InsertY, 0);
                            var updated = ProfileDrawService.Draw(
                                doc, route, opts, insert,
                                existingId: profile.Id,
                                eraseHandles: profile.EntityHandles);
                            ProfileStore.Save(doc.Database, updated);
                            anyUpdated = true;
                        }
                        catch (System.Exception ex)
                        {
                            doc.Editor.WriteMessage($"\n[iSurvey] Cập nhật động MCD '{profile.Name}' không thành công: {ex.Message}");
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    doc.Editor.WriteMessage($"\n[iSurvey] Cập nhật động tuyến '{route.Name}' lỗi: {ex.Message}");
                }
            }

            if (anyUpdated)
            {
                try
                {
                    doc.Editor.UpdateScreen();
                    SurveyPaletteManager.Reload();
                }
                catch
                {
                    // bỏ qua
                }
            }
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private static TinElevationIndex? GetOrBuildTinIndex(Document doc, string terrainId)
    {
        if (string.IsNullOrWhiteSpace(terrainId))
            return null;

        var key = (doc.Database, terrainId);
        if (TinCache.TryGetValue(key, out var cached))
            return cached;

        try
        {
            var models = TerrainStore.Load(doc.Database);
            var terrain = models.FirstOrDefault(m => string.Equals(m.Id, terrainId, StringComparison.OrdinalIgnoreCase))
                          ?? models.FirstOrDefault();
            if (terrain is null)
                return null;
            var tris = TerrainService.LoadTinTriangles(doc, terrain);
            var index = TinElevationIndex.Build(tris);
            if (index is not null)
                TinCache[key] = index;
            return index;
        }
        catch
        {
            return null;
        }
    }

    private static bool IsCommandActive()
    {
        try
        {
            return Convert.ToInt32(AcadApp.GetSystemVariable("CMDACTIVE")) != 0;
        }
        catch
        {
            return false;
        }
    }
}
