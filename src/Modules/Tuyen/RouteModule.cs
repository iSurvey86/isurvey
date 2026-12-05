using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using iSurvey.Auth;
using iSurvey.Modules.Profile;
using iSurvey.Modules.Terrain;
using iSurvey.UI.Palette;
using iSurvey.UI.Tuyen;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace iSurvey.Modules.Tuyen;

public sealed class RouteModule
{
    [CommandMethod("ISURVEY_ROUTE_NEW")]
    public void RouteNewCommand() => New();

    [CommandMethod("TAOTUYEN")]
    public void RouteNewAlias() => New();

    [CommandMethod("ISURVEY_ROUTE_STATIONS")]
    public void StationsCommand() => Stations();

    [CommandMethod("PHATSINHCOC")]
    public void StationsAlias() => Stations();

    [CommandMethod("ISURVEY_ROUTE_REVERSE")]
    public void ReverseCommand() => Reverse();

    [CommandMethod("DAODAUTUYEN")]
    public void ReverseAlias() => Reverse();

    [CommandMethod("ISURVEY_ROUTE_REMOVE")]
    public void RemoveRouteCommand() => RemoveRoute();

    [CommandMethod("XOATUYEN")]
    public void RemoveRouteAlias() => RemoveRoute();

    [CommandMethod("ISURVEY_STATION_STYLE")]
    public void StationStyleCommand() => StationStyle();

    [CommandMethod("THIETLAPCOC")]
    public void StationStyleAlias() => StationStyle();

    [CommandMethod("ISURVEY_STATION_REMOVE")]
    public void RemoveStationsCommand() => RemoveStations();

    [CommandMethod("XOACOC")]
    public void RemoveStationsAlias() => RemoveStations();

    [CommandMethod("ISURVEY_STATION_ADD")]
    public void AddOneCommand() => AddOne();

    [CommandMethod("THEMCOC")]
    public void AddOneAlias() => AddOne();

    [CommandMethod("ISURVEY_STATION_LIST")]
    public void ListCommand() => ListStations();

    [CommandMethod("BANGCOC")]
    public void ListAlias() => ListStations();

    [CommandMethod("ISURVEY_DYNAMIC_ROUTE")]
    public void ToggleDynamicRouteCommand()
    {
        RouteDynamicUpdater.IsEnabled = !RouteDynamicUpdater.IsEnabled;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        doc?.Editor.WriteMessage(RouteDynamicUpdater.IsEnabled
            ? "\n[iSurvey] Đã BẬT cập nhật động Tuyến → Cọc → MCD."
            : "\n[iSurvey] Đã TẮT cập nhật động Tuyến → Cọc → MCD.");
        SurveyPaletteManager.Reload();
    }

    private static void StationStyle()
    {
        if (!AuthManager.EnsureAuthenticated("THIETLAPCOC"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null)
            return;

        StationStyleSettings? saved;
        try
        {
            saved = StationStyleWindow.Prompt(StationStyleStore.Load());
        }
        catch (System.Exception ex)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (saved is null)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy thiết lập kiểu cọc.");
            return;
        }

        StationStyleStore.Save(saved);
        doc.Editor.WriteMessage(
            "\n[iSurvey] Đã lưu kiểu cọc. Chạy PHATSINHCOC để vẽ lại theo thông số mới.");
    }

    private static void New()
    {
        if (!AuthManager.EnsureAuthenticated("TAOTUYEN"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;

        var count = 1;
        try
        {
            count = RouteStore.Load(doc.Database).Count + 1;
        }
        catch (System.Exception)
        {
            count = 1;
        }

        var models = new List<RouteModelChoice>();
        string? preferredTerrainId = null;
        try
        {
            foreach (var model in TerrainStore.Load(doc.Database))
                models.Add(new RouteModelChoice { Id = model.Id, Name = model.Name });
            preferredTerrainId = TerrainStore.LastCreated(doc.Database)?.Id;
        }
        catch (System.Exception)
        {
            models.Clear();
            preferredTerrainId = null;
        }

        CreateRouteRequest? request;
        try
        {
            request = CreateRouteWindow.Prompt("Tuyến " + count, models, preferredTerrainId);
        }
        catch (System.Exception ex)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (request is null)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy tạo tuyến.");
            return;
        }

        var picked = doc.Editor.GetEntity(new PromptEntityOptions("\nChọn polyline tim tuyến: ")
        {
            AllowNone = false
        });
        if (picked.Status != PromptStatus.OK)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy chọn tim tuyến.");
            return;
        }

        string handle;
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            if (tr.GetObject(picked.ObjectId, OpenMode.ForRead) is not Entity entity
                || entity is not (Polyline or Polyline2d or Polyline3d))
            {
                doc.Editor.WriteMessage("\n[iSurvey] Hãy chọn một polyline.");
                tr.Commit();
                return;
            }

            handle = entity.Handle.ToString();
            tr.Commit();
        }

        var reversed = RouteService.ResolveStart(doc.Editor, doc.Database, handle, out var startPt, out var endPt);
        if (reversed is null)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy chọn điểm đầu tuyến.");
            return;
        }

        var route = new RouteRecord
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = request.Name,
            PolylineHandle = handle,
            StartChainage = request.StartChainage,
            TerrainId = request.TerrainId,
            Reversed = reversed.Value
        };
        RouteStore.Save(doc.Database, route);
        var chain = request.StartChainage.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        doc.Editor.WriteMessage(
            "\n[iSurvey] Đã tạo tuyến \"" + route.Name + "\", lý trình gốc " + chain
            + " m. Đầu (" + startPt.X.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)
            + ", " + startPt.Y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)
            + ") → cuối (" + endPt.X.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)
            + ", " + endPt.Y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + ")"
            + (reversed.Value ? " (đảo so với chiều vẽ)." : "."));
        SurveyPaletteManager.Show();
    }

    private static void Stations()
    {
        if (!AuthManager.EnsureAuthenticated("PHATSINHCOC"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;
        var route = RouteService.Choose(doc.Editor, doc.Database);
        if (route is null)
            return;
        if (!RouteService.TryLength(doc.Database, route, out var length))
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không đọc được polyline tim tuyến.");
            return;
        }

        var from = route.StartChainage;
        var to = route.StartChainage + length;
        CreateStationsRequest? request;
        try
        {
            request = CreateStationsWindow.Prompt(route.Name, from, to);
        }
        catch (System.Exception ex)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (request is null)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy phát sinh cọc.");
            return;
        }

        try
        {
            var count = RouteService.BuildStations(
                doc,
                route,
                request.FromChainage,
                request.ToChainage,
                request.Step,
                out var missingZ);
            if (count == 0)
            {
                doc.Editor.WriteMessage("\n[iSurvey] Không phát sinh được cọc trong khoảng lý trình đã chọn.");
                return;
            }

            var msg = "\n[iSurvey] Đã phát sinh " + count + " cọc trên \"" + route.Name + "\".";
            if (missingZ > 0)
            {
                msg += " " + missingZ + " cọc chưa lấy được Z từ mô hình.";
                if (string.IsNullOrWhiteSpace(route.TerrainId))
                    msg += " Hãy gắn mô hình khi tạo tuyến hoặc chỉ còn một mô hình đã dựng TIN.";
                else
                    msg += " Kiểm tra mô hình đã Xây dựng TIN và tuyến nằm trong đường bao.";
            }

            doc.Editor.WriteMessage(msg);
        }
        catch (System.Exception ex)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không phát sinh được cọc: " + ex.Message);
        }

        SurveyPaletteManager.Reload();
    }

    private static void Reverse()
    {
        if (!AuthManager.EnsureAuthenticated("DAODAUTUYEN"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;
        var route = RouteService.Choose(doc.Editor, doc.Database);
        if (route is null)
            return;
        var nowReversed = RouteService.Reverse(doc, route);
        doc.Editor.WriteMessage(
            "\n[iSurvey] Đã đảo đầu tuyến \"" + route.Name + "\". "
            + (nowReversed ? "Lý trình tăng ngược chiều vẽ polyline." : "Lý trình tăng theo chiều vẽ polyline.")
            + " Cọc cũ đã xóa — hãy phát sinh cọc lại. Sau khi vẽ MCD cũng đảo lại bằng lệnh này nếu cần.");
        SurveyPaletteManager.Reload();
    }

    private static void RemoveRoute()
    {
        if (!AuthManager.EnsureAuthenticated("XOATUYEN"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;
        var route = RouteService.Choose(doc.Editor, doc.Database);
        if (route is null)
            return;

        var stationCount = route.Stations?.Count ?? 0;
        var profileCount = 0;
        try
        {
            profileCount = ProfileStore.Load(doc.Database)
                .Count(p => string.Equals(p.RouteId, route.Id, StringComparison.OrdinalIgnoreCase));
        }
        catch
        {
            // bỏ qua
        }

        var detail = "Xóa tuyến \"" + route.Name + "\"?"
            + (stationCount > 0 ? " " + stationCount + " cọc sẽ bị xóa." : "")
            + (profileCount > 0 ? " " + profileCount + " mặt cắt dọc gắn tuyến sẽ bị xóa." : "")
            + " Polyline tim trên bản vẽ cũng bị xóa.";
        bool ok;
        try
        {
            ok = iSurvey.UI.Account.DarkDialog.Confirm(
                "iSurvey — Xóa tuyến",
                detail,
                "Xóa tuyến",
                "Hủy bỏ");
        }
        catch (System.Exception ex)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (!ok)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy xóa tuyến.");
            return;
        }

        var name = route.Name;
        RouteService.DeleteRoute(doc, route, erasePolyline: true);
        doc.Editor.WriteMessage("\n[iSurvey] Đã xóa tuyến \"" + name + "\".");
        SurveyPaletteManager.Reload();
    }

    /// <summary>
    /// Lệnh XOACOC: hỏi [Chon/Tatca]. Chon = chọn từng cọc trên bình đồ hoặc MCD. Tatca = xóa hết cọc của một tuyến.
    /// Palette gọi thẳng chế độ Pick hoặc ClearAll, không hỏi lại.
    /// </summary>
    private static void RemoveStations()
    {
        if (!AuthManager.EnsureAuthenticated("XOACOC"))
            return;
        var mode = RouteContext.TakeRemoveMode();
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;

        if (mode == StationRemoveMode.Ask)
        {
            var keyword = new PromptKeywordOptions("\nXóa cọc [Chon/Tatca] <Chon>: ") { AllowNone = true };
            keyword.Keywords.Add("Chon");
            keyword.Keywords.Add("Tatca");
            keyword.Keywords.Default = "Chon";
            var answer = doc.Editor.GetKeywords(keyword);
            if (answer.Status == PromptStatus.Cancel)
                return;
            mode = string.Equals(answer.StringResult, "Tatca", StringComparison.OrdinalIgnoreCase)
                ? StationRemoveMode.ClearAll
                : StationRemoveMode.Pick;
        }

        if (mode == StationRemoveMode.ClearAll)
        {
            var route = RouteService.Choose(doc.Editor, doc.Database);
            if (route is null)
                return;
            ClearAllStations(doc, route);
            return;
        }

        // Chọn từng cọc: không cần tuyến, nên bỏ tuyến đang chờ nếu có.
        RouteContext.TakeRoute();
        PickAndRemoveStations(doc);
    }

    private static void ClearAllStations(Autodesk.AutoCAD.ApplicationServices.Document doc, RouteRecord route)
    {
        if (route.Stations is null || route.Stations.Count == 0)
        {
            doc.Editor.WriteMessage("\n[iSurvey] \"" + route.Name + "\" chưa có cọc.");
            return;
        }

        var removed = RouteService.ClearStations(doc, route);
        doc.Editor.WriteMessage("\n[iSurvey] Đã xóa " + removed + " cọc của \"" + route.Name + "\".");
        SurveyPaletteManager.Reload();
    }

    private static void PickAndRemoveStations(Autodesk.AutoCAD.ApplicationServices.Document doc)
    {
        var removedCount = 0;
        while (true)
        {
            var options = new PromptEntityOptions("\nChọn gạch/chữ cọc trên bình đồ hoặc đường dóng cọc trên MCD (Enter để xong): ")
            {
                AllowNone = true
            };
            options.SetRejectMessage("\nChỉ chọn Line, Text hoặc MText của cọc.");
            options.AddAllowedClass(typeof(Line), exactMatch: false);
            options.AddAllowedClass(typeof(DBText), exactMatch: false);
            options.AddAllowedClass(typeof(MText), exactMatch: false);
            var picked = doc.Editor.GetEntity(options);
            if (picked.Status != PromptStatus.OK)
                break;

            if (!RouteService.RemoveStationByEntity(doc, picked.ObjectId, out var routeName, out var stationName))
            {
                doc.Editor.WriteMessage("\n[iSurvey] Đối tượng không phải cọc iSurvey trên bình đồ hoặc đường dóng cọc trên MCD.");
                continue;
            }

            removedCount++;
            doc.Editor.WriteMessage("\n[iSurvey] Đã xóa cọc " + stationName + " trên \"" + routeName + "\".");
            SurveyPaletteManager.Reload();
        }

        if (removedCount == 0)
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy xóa cọc.");
    }

    private static void AddOne()
    {
        if (!AuthManager.EnsureAuthenticated("THEMCOC"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;

        RouteRecord? selectedRoute = null;
        var addedCount = 0;
        while (true)
        {
            var prompt = new PromptPointOptions("\nChọn vị trí thêm cọc (trên bình đồ gần tim tuyến, hoặc trên khung MCD; Enter để xong): ")
            {
                AllowNone = true
            };
            var point = doc.Editor.GetPoint(prompt);
            if (point.Status != PromptStatus.OK)
                break;

            // Kiểm tra xem điểm pick có nằm trong khung MCD nào không (Giai đoạn 2).
            if (TryResolveProfilePick(doc.Database, point.Value, out var profileRoute, out var profileChainage))
            {
                if (!RouteService.TryAddStationAtChainage(doc, profileRoute, profileChainage, replaceNear: true, out var mcdMissingZ))
                {
                    doc.Editor.WriteMessage("\n[iSurvey] Không thêm được cọc tại lý trình đã chọn trên MCD.");
                    continue;
                }

                addedCount++;
                var mcdMsg = "\n[iSurvey] Đã thêm cọc " + RouteService.FormatChainage(profileChainage)
                    + " trên \"" + profileRoute.Name + "\" (từ MCD).";
                if (mcdMissingZ > 0)
                    mcdMsg += " Chưa lấy được Z từ mô hình.";
                doc.Editor.WriteMessage(mcdMsg);
                SurveyPaletteManager.Reload();
                continue;
            }

            // Pick trên bình đồ: nếu chưa chọn tuyến thì hỏi tuyến một lần.
            if (selectedRoute is null)
            {
                selectedRoute = RouteService.Choose(doc.Editor, doc.Database);
                if (selectedRoute is null)
                    break;
            }
            else
            {
                selectedRoute = RouteService.FindById(doc.Database, selectedRoute.Id) ?? selectedRoute;
            }

            if (!RouteService.TryAddStationAtPoint(doc, selectedRoute, point.Value, replaceNear: true, out var chainage, out var missingZ))
            {
                doc.Editor.WriteMessage("\n[iSurvey] Không thêm được cọc tại điểm đã chọn.");
                continue;
            }

            addedCount++;
            var msg = "\n[iSurvey] Đã thêm cọc " + RouteService.FormatChainage(chainage)
                + " trên \"" + selectedRoute.Name + "\".";
            if (missingZ > 0)
                msg += " Chưa lấy được Z từ mô hình.";
            doc.Editor.WriteMessage(msg);
            SurveyPaletteManager.Reload();
        }

        if (addedCount == 0)
            doc.Editor.WriteMessage("\n[iSurvey] Đã hủy thêm cọc.");
    }

    private static bool TryResolveProfilePick(
        Database db,
        Point3d pick,
        out RouteRecord route,
        out double chainage)
    {
        route = null!;
        chainage = 0;
        var profiles = ProfileStore.Load(db);
        foreach (var profile in profiles)
        {
            if (profile.Strips is null || profile.Strips.Count == 0)
                continue;
            foreach (var strip in profile.Strips)
            {
                if (pick.X < strip.XProfile0 - 1e-3 || pick.X > strip.XRight + 1e-3)
                    continue;
                var yMargin = Math.Max(10.0, (strip.YGroundMax - strip.YBandBottom) * 0.15);
                if (pick.Y < strip.YBandBottom - yMargin || pick.Y > strip.YGroundMax + yMargin)
                    continue;

                var found = RouteService.FindById(db, profile.RouteId);
                if (found is null)
                    continue;
                route = found;
                chainage = strip.FromChainage + (pick.X - strip.XProfile0);
                return true;
            }
        }

        return false;
    }

    private static void ListStations()
    {
        if (!AuthManager.EnsureAuthenticated("BANGCOC"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null || !ModelSpace(doc.Editor))
            return;
        var route = RouteService.Choose(doc.Editor, doc.Database);
        if (route is null)
            return;

        while (true)
        {
            StationListResult result;
            try
            {
                result = StationListWindow.Prompt(doc, route);
            }
            catch (System.Exception ex)
            {
                doc.Editor.WriteMessage("\n[iSurvey] Không mở được danh sách cọc: " + ex.Message);
                return;
            }

            SurveyPaletteManager.Reload();
            if (!result.AddRequested)
                return;

            var point = doc.Editor.GetPoint(new PromptPointOptions("\nChọn vị trí thêm cọc (gần tim tuyến): "));
            if (point.Status != PromptStatus.OK)
            {
                doc.Editor.WriteMessage("\n[iSurvey] Đã hủy thêm cọc.");
                return;
            }

            if (!RouteService.TryAddStationAtPoint(doc, route, point.Value, replaceNear: true, out var chainage, out var missingZ))
            {
                doc.Editor.WriteMessage("\n[iSurvey] Không thêm được cọc tại điểm đã chọn.");
                continue;
            }

            var msg = "\n[iSurvey] Đã thêm cọc " + RouteService.FormatChainage(chainage) + ".";
            if (missingZ > 0)
                msg += " Chưa lấy được Z từ mô hình.";
            doc.Editor.WriteMessage(msg);
            // Mở lại bảng sau khi thêm.
        }
    }

    private static bool ModelSpace(Editor editor)
    {
        try
        {
            if (Convert.ToInt16(AcadApp.GetSystemVariable("TILEMODE")) == 1)
                return true;
            if (Convert.ToInt16(AcadApp.GetSystemVariable("CVPORT")) != 1)
                return true;
        }
        catch (System.Exception)
        {
            return true;
        }

        editor.WriteMessage("\n[iSurvey] Hãy mở Model Space trước khi làm tuyến.");
        return false;
    }
}
