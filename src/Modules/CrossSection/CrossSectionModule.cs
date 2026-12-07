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
            RunDraw(doc, ed, route, options, pRes.Value);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage("\n[iSurvey] Lỗi mặt cắt ngang: " + ex.Message);
            ActivityLogger.TrackError(ex, "ISURVEY_CROSSSECTION_DRAW");
        }
    }

    private static void RunDraw(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        Editor ed,
        RouteRecord route,
        CrossSectionOptions options,
        Point3d insert)
    {
        var terrain = CrossSectionDrawService.ResolveTerrain(doc, route);
        if (terrain is null)
            ed.WriteMessage("\n[iSurvey] Cảnh báo: chưa có mô hình TIN — chỉ dùng Z cọc tại tim.");

        var progress = iSurvey.UI.TaskProgressWindow.ShowNew(
            "Đang vẽ mặt cắt ngang",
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

            var handles = CrossSectionDrawService.DrawGrid(
                doc, route, options, cuts, insert,
                (done, total, msg) => progress.Report(done, total, msg));

            var withZ = cuts.Sum(c => c.Samples.Count(s => s.HasZ));
            ed.WriteMessage(
                "\n[iSurvey] Đã vẽ " + cuts.Count + " mặt cắt ngang «" + route.Name
                + "». Lưới " + options.GridSize + "×" + options.GridSize
                + ". Điểm có Z: " + withZ + ". Entity: " + handles.Count + ".");
            ActivityLogger.Result(
                "ISURVEY_CROSSSECTION_DRAW",
                route.Name + " n=" + cuts.Count + " grid=" + options.GridSize);
        }
        finally
        {
            progress.ForceClose();
        }
    }
}
