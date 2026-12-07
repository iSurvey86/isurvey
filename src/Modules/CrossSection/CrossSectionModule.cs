using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using iSurvey.Auth;
using iSurvey.Modules.Tuyen;
using iSurvey.UI.CrossSection;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace iSurvey.Modules.CrossSection;

public sealed class CrossSectionModule
{
    [CommandMethod("ISURVEY_CROSSSECTION_DRAW")]
    public void CrossSectionDrawCommand() => Draw();

    [CommandMethod("VEMCN")]
    public void CrossSectionDrawAlias() => Draw();

    [CommandMethod("ISURVEY_CROSSSECTION_UPDATE")]
    public void CrossSectionUpdateCommand() => Update();

    [CommandMethod("SUATN")]
    public void CrossSectionUpdateAlias() => Update();

    [CommandMethod("ISURVEY_CROSSSECTION_REMOVE")]
    public void CrossSectionRemoveCommand() => Remove();

    [CommandMethod("XOATN")]
    public void CrossSectionRemoveAlias() => Remove();

    private static void Draw()
    {
        if (!AuthManager.EnsureAuthenticated("VEMCN"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null)
            return;
        var ed = doc.Editor;
        if (doc.Database.TileMode == false)
        {
            ed.WriteMessage("\n[iSurvey] VEMCN chỉ vẽ trên Model Space.");
            return;
        }

        List<RouteRecord> routes;
        try
        {
            routes = RouteStore.Load(doc.Database);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không đọc được tuyến: " + ex.Message);
            return;
        }

        if (routes.Count == 0)
        {
            ed.WriteMessage("\n[iSurvey] Chưa có tuyến. Chạy TAOTUYEN rồi PHATSINHCOC trước.");
            return;
        }

        DrawCrossSectionDialogResult? dialog;
        try
        {
            dialog = DrawCrossSectionWindow.Prompt(routes, RouteContext.TakeRoute());
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (dialog is null || !dialog.Confirmed || dialog.Options is null)
        {
            ed.WriteMessage("\n[iSurvey] Đã hủy vẽ mặt cắt ngang.");
            return;
        }

        var options = CrossSectionSettingsStore.Normalize(dialog.Options);
        CrossSectionSettingsStore.Save(options);

        var route = routes.FirstOrDefault(r =>
            string.Equals(r.Id, options.RouteId, StringComparison.OrdinalIgnoreCase));
        if (route is null)
            route = routes[0];

        if (route.Stations is null || route.Stations.Count == 0)
        {
            ed.WriteMessage("\n[iSurvey] Tuyến chưa có cọc. Chạy PHATSINHCOC trước.");
            return;
        }

        var pOpts = new PromptPointOptions(
            "\niSurvey: Chỉ góc dưới-trái khối lưới mặt cắt ngang trên Model: ")
        {
            AllowNone = false
        };
        var pRes = ed.GetPoint(pOpts);
        if (pRes.Status != PromptStatus.OK)
        {
            ed.WriteMessage("\n[iSurvey] Đã hủy — chưa chọn điểm chèn.");
            return;
        }

        try
        {
            var existing = CrossSectionStore.FindByRouteId(doc.Database, route.Id);
            RunDraw(doc, ed, route, options, pRes.Value, existing);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Lỗi mặt cắt ngang: " + ex.Message);
            ActivityLogger.TrackError(ex, "ISURVEY_CROSSSECTION_DRAW");
        }
    }

    private static void Update()
    {
        if (!AuthManager.EnsureAuthenticated("SUATN"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null)
            return;
        var ed = doc.Editor;
        if (doc.Database.TileMode == false)
        {
            ed.WriteMessage("\n[iSurvey] SUATN chỉ chạy trên Model Space.");
            return;
        }

        List<CrossSectionRecord> records;
        try
        {
            records = CrossSectionStore.Load(doc.Database);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không đọc được bản TN: " + ex.Message);
            return;
        }

        if (records.Count == 0)
        {
            ed.WriteMessage("\n[iSurvey] Chưa có mặt cắt ngang để sửa. Chạy VEMCN trước.");
            return;
        }

        var target = ChooseRecord(ed, records);
        if (target is null)
            return;

        List<RouteRecord> routes;
        try
        {
            routes = RouteStore.Load(doc.Database);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không đọc được tuyến: " + ex.Message);
            return;
        }

        if (routes.Count == 0)
        {
            ed.WriteMessage("\n[iSurvey] Không còn tuyến trên bản vẽ.");
            return;
        }

        var seed = CrossSectionRecord.CloneOptions(target.Options);
        seed.RouteId = target.RouteId;
        DrawCrossSectionDialogResult? dialog;
        try
        {
            dialog = DrawCrossSectionWindow.Prompt(
                routes,
                target.RouteId,
                seed,
                CrossSectionDialogMode.Update);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (dialog is null || !dialog.Confirmed || dialog.Options is null)
        {
            ed.WriteMessage("\n[iSurvey] Đã hủy sửa mặt cắt ngang.");
            return;
        }

        var options = CrossSectionSettingsStore.Normalize(dialog.Options);
        CrossSectionSettingsStore.Save(options);

        var route = routes.FirstOrDefault(r =>
            string.Equals(r.Id, options.RouteId, StringComparison.OrdinalIgnoreCase));
        if (route is null)
            route = routes.FirstOrDefault(r =>
                string.Equals(r.Id, target.RouteId, StringComparison.OrdinalIgnoreCase));
        if (route is null)
        {
            ed.WriteMessage("\n[iSurvey] Không tìm thấy tuyến của «" + target.Name + "».");
            return;
        }

        if (route.Stations is null || route.Stations.Count == 0)
        {
            ed.WriteMessage("\n[iSurvey] Tuyến chưa có cọc. Chạy PHATSINHCOC trước.");
            return;
        }

        var insert = new Point3d(target.InsertX, target.InsertY, 0);
        if (dialog.Relocate)
        {
            var pOpts = new PromptPointOptions(
                "\niSurvey: Chỉ góc dưới-trái khối lưới mới trên Model: ")
            {
                AllowNone = false
            };
            var pRes = ed.GetPoint(pOpts);
            if (pRes.Status != PromptStatus.OK)
            {
                ed.WriteMessage("\n[iSurvey] Đã hủy — chưa chọn điểm chèn mới.");
                return;
            }

            insert = pRes.Value;
        }

        try
        {
            RunDraw(doc, ed, route, options, insert, target);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Lỗi sửa mặt cắt ngang: " + ex.Message);
            ActivityLogger.TrackError(ex, "ISURVEY_CROSSSECTION_UPDATE");
        }
    }

    private static void Remove()
    {
        if (!AuthManager.EnsureAuthenticated("XOATN"))
            return;
        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null)
            return;
        var ed = doc.Editor;
        if (doc.Database.TileMode == false)
        {
            ed.WriteMessage("\n[iSurvey] XOATN chỉ chạy trên Model Space.");
            return;
        }

        List<CrossSectionRecord> records;
        try
        {
            records = CrossSectionStore.Load(doc.Database);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không đọc được bản TN: " + ex.Message);
            return;
        }

        if (records.Count == 0)
        {
            ed.WriteMessage("\n[iSurvey] Chưa có mặt cắt ngang để xóa.");
            return;
        }

        var target = ChooseRecord(ed, records);
        if (target is null)
            return;

        bool ok;
        try
        {
            ok = iSurvey.UI.Account.DarkDialog.Confirm(
                "iSurvey — Xóa mặt cắt ngang",
                "Xóa «" + target.Name + "»?"
                + " Hình vẽ trên bản vẽ và mục trắc ngang sẽ bị xóa.",
                "Xóa mặt cắt",
                "Hủy bỏ");
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Không mở được hộp thoại: " + ex.Message);
            return;
        }

        if (!ok)
        {
            ed.WriteMessage("\n[iSurvey] Đã hủy xóa mặt cắt ngang.");
            return;
        }

        var name = target.Name;
        CrossSectionDrawService.EraseHandles(doc, target.EntityHandles);
        CrossSectionStore.Remove(doc.Database, target.Id);
        ed.WriteMessage("\n[iSurvey] Đã xóa mặt cắt ngang «" + name + "».");
        iSurvey.UI.Palette.SurveyPaletteManager.Reload();
    }

    private static CrossSectionRecord? ChooseRecord(Editor ed, List<CrossSectionRecord> records)
    {
        var pending = CrossSectionContext.TakeCrossSection();
        if (!string.IsNullOrWhiteSpace(pending))
        {
            foreach (var item in records)
            {
                if (string.Equals(item.Id, pending, StringComparison.OrdinalIgnoreCase))
                    return item;
            }
        }

        if (records.Count == 1)
            return records[0];

        var options = new PromptKeywordOptions("\nChọn mặt cắt ngang [");
        for (var i = 0; i < records.Count; i++)
        {
            if (i > 0)
                options.Message += "/";
            options.Message += (i + 1) + "=" + records[i].Name;
            options.Keywords.Add((i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        options.Message += "]";
        options.AllowNone = false;
        var picked = ed.GetKeywords(options);
        if (picked.Status != PromptStatus.OK)
            return null;
        if (!int.TryParse(picked.StringResult, out var index) || index < 1 || index > records.Count)
            return null;
        return records[index - 1];
    }

    private static void RunDraw(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        Editor ed,
        RouteRecord route,
        CrossSectionOptions options,
        Point3d insert,
        CrossSectionRecord? existing)
    {
        var terrain = CrossSectionDrawService.ResolveTerrain(doc, route);
        if (terrain is null)
            ed.WriteMessage("\n[iSurvey] Cảnh báo: chưa có mô hình TIN — chỉ dùng Z cọc tại tim.");

        var progress = iSurvey.UI.TaskProgressWindow.ShowNew(
            existing is null ? "Đang vẽ mặt cắt ngang" : "Đang cập nhật mặt cắt ngang",
            "Lấy mẫu vuông góc tim…");
        List<CrossSectionSampleService.SectionCut> cuts;
        try
        {
            progress.Report(0, 0, "Lấy mẫu từ TIN…");
            cuts = CrossSectionSampleService.Collect(doc, route, options, terrain);
            if (cuts.Count == 0)
            {
                ed.WriteMessage("\n[iSurvey] Không lấy được lát cắt nào.");
                return;
            }

            // Gỡ hàng đầu bảng trùng (bản ghi cũ từng bị CloneOptions nhân đôi).
            CrossSectionSettingsStore.Normalize(options);

            // Giống MCD: giữ nguyên MSS người dùng + ô lưới cố định; hạ MSS → đường đất nâng trong khung.
            if (CrossSectionDrawService.IsGroundNearFloor(options, cuts))
            {
                ed.WriteMessage(
                    "\n[iSurvey] Đường đất sát đáy ô (MSS cao so với mẫu). "
                    + "Hạ «Mức so sánh» để nâng mặt cắt trong khung — không đổi kích thước ô.");
            }

            var handles = CrossSectionDrawService.DrawGrid(
                doc, route, options, cuts, insert,
                (done, total, msg) => progress.Report(done, total, msg),
                eraseHandles: existing?.EntityHandles);

            var id = existing?.Id ?? Guid.NewGuid().ToString("N");
            var name = string.IsNullOrWhiteSpace(existing?.Name)
                ? "TN " + route.Name
                : existing!.Name;
            var record = CrossSectionRecord.FromDraw(
                id, name, route.Id, options, insert.X, insert.Y, handles, cuts.Count);
            CrossSectionStore.Save(doc.Database, record);

            var withZ = cuts.Sum(c => c.Samples.Count(s => s.HasZ));
            if (existing is not null)
            {
                ed.WriteMessage(
                    "\n[iSurvey] Đã cập nhật «" + record.Name + "». " + record.Summary()
                    + " Điểm có Z: " + withZ + ".");
                ActivityLogger.Result(
                    "ISURVEY_CROSSSECTION_UPDATE",
                    record.Name + " " + record.Summary());
            }
            else
            {
                ed.WriteMessage(
                    "\n[iSurvey] Đã vẽ " + cuts.Count + " mặt cắt ngang «" + route.Name
                    + "». " + record.Summary()
                    + " Điểm có Z: " + withZ + ". Entity: " + handles.Count + ".");
                ActivityLogger.Result(
                    "ISURVEY_CROSSSECTION_DRAW",
                    route.Name + " n=" + cuts.Count
                    + " grid=" + options.GridColumns + "x" + options.GridRows);
            }

            iSurvey.UI.Palette.SurveyPaletteManager.Reload();
        }
        finally
        {
            progress.ForceClose();
        }
    }
}
