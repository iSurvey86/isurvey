using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using iSurvey.Auth;
using iSurvey.Core;
using iSurvey.Modules.Map;
using iSurvey.UI;

namespace iSurvey.Dgn;

/// <summary>Module DGN ➔ CAD (Giai đoạn 1): nhập một file .dgn (V7/V8) vào Model Space hiện hành.</summary>
public sealed class DgnModule : ISurveyModule
{
    public string DisplayName => "DGN ➔ CAD";

    public void Initialize() { }

    public void Terminate() { }

    [CommandMethod("ISURVEY_DGN_TO_CAD")]
    public void DgnToCadCommand()
    {
        if (!AuthManager.EnsureAuthenticated(track: false))
            return;

        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null)
            return;

        var ed = doc.Editor;
        if (!MapModule.IsModelSpace(doc.Database))
        {
            ed.WriteMessage("\n[iSurvey] Hãy mở Model Space trước khi nhập DGN.");
            return;
        }

        DgnImportOptions? options = TryLoadProgressSeed();
        if (options is null)
        {
            try
            {
                var drawingPath = string.IsNullOrWhiteSpace(doc.Database.Filename) ? null : doc.Database.Filename;
                options = DgnImportDialog.ShowImport(drawingPath);
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\n[iSurvey] Không mở được hộp thoại DGN: {ex.Message}");
                return;
            }
        }

        if (options is null)
        {
            ed.WriteMessage("\n[iSurvey] Đã hủy nhập DGN.");
            ActivityLogger.Result("ISURVEY_DGN_TO_CAD", "đã hủy, chưa chọn file");
            return;
        }

        if (options.IsBatch)
        {
            var count = options.BatchFiles.Count;
            var heading = count <= 1
                ? "Đang nhập file DGN"
                : (options.BatchCombine
                    ? $"Đang ghép {count} file DGN"
                    : $"Đang nhập {count} file DGN (rời từng file)");
            var firstDetail = count == 1
                ? "Chuẩn bị — " + Path.GetFileName(options.BatchFiles[0])
                : $"Chuẩn bị {count} tệp…";
            var batchProgress = TaskProgressWindow.ShowThreaded(
                "iSurvey — Nhập DGN",
                heading,
                firstDetail);
            DgnBatchService.Start(doc, options, (results, combined) =>
            {
                batchProgress.ForceClose();
                WriteBatchSummary(AcadApp.DocumentManager.MdiActiveDocument?.Editor ?? ed, results, combined);
            }, batchProgress);
            return;
        }

        // DGNIMPORT hoàn tất bất đồng bộ: Start trả về ngay, báo cáo in ra khi hậu xử lý xong.
        var progress = TaskProgressWindow.ShowThreaded(
            "iSurvey — Nhập DGN",
            "Đang nhập DGN",
            "Chuẩn bị — " + Path.GetFileName(options.FilePath));
        DgnImportService.Start(doc, options, report =>
        {
            progress.ForceClose();
            WriteSummary(AcadApp.DocumentManager.MdiActiveDocument?.Editor ?? ed, report, options.FilePath);
        }, progress);
    }

    /// <summary>CAD ➔ DGN (C2D). UsePickSet: giữ các đối tượng người dùng đã chọn trước khi gõ lệnh.</summary>
    [CommandMethod("ISURVEY_CAD_TO_DGN", CommandFlags.UsePickSet)]
    public void CadToDgnCommand()
    {
        if (!AuthManager.EnsureAuthenticated(track: false))
            return;

        var doc = AcadApp.DocumentManager.MdiActiveDocument;
        if (doc is null)
            return;

        var ed = doc.Editor;
        if (!MapModule.IsModelSpace(doc.Database))
        {
            ed.WriteMessage("\n[iSurvey] Hãy mở Model Space trước khi xuất DGN.");
            return;
        }

        // Chụp vùng chọn (PICKFIRST) NGAY, trước khi mở hộp thoại.
        ObjectId[] selected = [];
        try
        {
            var picked = ed.SelectImplied();
            if (picked.Status == PromptStatus.OK)
                selected = picked.Value.GetObjectIds();
        }
        catch
        {
            // không có vùng chọn
        }

        DgnExportOptions? options;
        try
        {
            var drawingPath = string.IsNullOrWhiteSpace(doc.Database.Filename) ? null : doc.Database.Filename;
            options = DgnExportDialog.ShowExport(drawingPath, selected.Length);
        }
        catch (System.Exception ex)
        {
            ed.WriteMessage($"\n[iSurvey] Không mở được hộp thoại xuất DGN: {ex.Message}");
            return;
        }

        if (options is null)
        {
            ed.WriteMessage("\n[iSurvey] Đã hủy xuất DGN.");
            ActivityLogger.Result("ISURVEY_CAD_TO_DGN", "đã hủy, chưa xuất");
            return;
        }

        options.SelectedIds = selected;
        var exportProgress = TaskProgressWindow.ShowThreaded(
            "iSurvey — Xuất DGN",
            "Đang xuất CAD ➔ DGN",
            "Chuẩn bị — " + Path.GetFileName(options.OutputPath));
        DgnExportService.Start(doc, options, report =>
        {
            exportProgress.ForceClose();
            WriteExportSummary(AcadApp.DocumentManager.MdiActiveDocument?.Editor ?? ed, report);
        }, exportProgress);
    }

    private static void WriteExportSummary(Autodesk.AutoCAD.EditorInput.Editor ed, DgnExportReport r)
    {
        if (r.Error is not null)
        {
            ed.WriteMessage($"\n[iSurvey][C2D] KHÔNG hoàn tất: {r.Error}");
            iSurvey.Auth.ActivityLogger.Enqueue("error", "ISURVEY_CAD_TO_DGN", new { message = r.Error });
            if (r.LogPath is not null)
                ed.WriteMessage($"\n[iSurvey][C2D] Log chi tiết: {r.LogPath}");
            ShowExportResultBox(r);
            return;
        }

        ed.WriteMessage(
            $"\n[iSurvey][C2D] Hoàn tất: {r.Entities} đối tượng ➔ {r.OutputPath} " +
            $"({r.OutputBytes / 1024.0:0.#} KB, {r.Elapsed.TotalSeconds:0.#}s).");
        ActivityLogger.Result("ISURVEY_CAD_TO_DGN",
            $"file {ActivityLogger.FileName(r.OutputPath)}, {r.Entities} đối tượng, {r.OutputBytes / 1024.0:0.#} KB, seed {r.SeedSource}");
        ed.WriteMessage($"\n[iSurvey][C2D] Seed: {r.SeedSource}.");
        if (r.UsedScratchCopy)
            ed.WriteMessage("\n[iSurvey][C2D] Đã xuất từ bản sao tạm — bản vẽ đang mở không bị thay đổi.");
        if (r.LogPath is not null)
            ed.WriteMessage($"\n[iSurvey][C2D] Log chi tiết: {r.LogPath}");
        ShowExportResultBox(r);
    }

    /// <summary>Hộp thoại báo kết quả: thành công (có nút mở thư mục) hoặc lỗi.</summary>
    private static void ShowExportResultBox(DgnExportReport r)
    {
        try
        {
            var owner = new Win32Owner(AcadApp.MainWindow.Handle);
            if (r.Error is not null)
            {
                System.Windows.Forms.MessageBox.Show(owner,
                    "Xuất DGN KHÔNG hoàn tất.\n\n" + r.Error +
                    (r.LogPath is null ? "" : "\n\nLog: " + r.LogPath),
                    "iSurvey — Xuất CAD ➔ DGN",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            var answer = System.Windows.Forms.MessageBox.Show(owner,
                "Xuất DGN thành công!\n\n" +
                $"File: {r.OutputPath}\n" +
                $"{r.Entities} đối tượng • {r.OutputBytes / 1024.0:0.#} KB • {r.Elapsed.TotalSeconds:0.#}s\n" +
                $"Seed: {r.SeedSource}\n\n" +
                "Mở thư mục chứa file?",
                "iSurvey — Xuất CAD ➔ DGN",
                System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Information);

            if (answer == System.Windows.Forms.DialogResult.Yes && !string.IsNullOrEmpty(r.OutputPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"/select,\"{r.OutputPath}\"",
                    UseShellExecute = true
                });
            }
        }
        catch
        {
            // hộp thoại chỉ là tiện ích — kết quả đã có trên Command Line
        }
    }

    private sealed class Win32Owner(IntPtr handle) : System.Windows.Forms.IWin32Window
    {
        public IntPtr Handle { get; } = handle;
    }

    private static void ShowImportErrorBox(string message)
    {
        try
        {
            var owner = new Win32Owner(AcadApp.MainWindow.Handle);
            System.Windows.Forms.MessageBox.Show(owner,
                message,
                "iSurvey — Nhập DGN ➔ CAD",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Warning);
        }
        catch
        {
            // hộp thoại chỉ là tiện ích — lỗi đã ghi trên Command Line
        }
    }

    private static void WriteBatchSummary(
        Autodesk.AutoCAD.EditorInput.Editor ed, IReadOnlyList<DgnBatchFileResult> results, string? combined)
    {
        var ok = results.Count(r => r.Status == DgnBatchStatus.Ok);
        var skipped = results.Count(r => r.Status == DgnBatchStatus.Skipped);
        var failed = results.Count(r => r.Status == DgnBatchStatus.Failed);
        var seconds = results.Sum(r => r.Elapsed.TotalSeconds);

        ed.WriteMessage(
            $"\n[iSurvey][DGN] BATCH xong: {ok} thành công, {skipped} bỏ qua, {failed} lỗi " +
            $"(tổng {results.Count} file, {seconds:0.#}s).");

        if (combined is not null)
        {
            ed.WriteMessage(
                $"\n[iSurvey][DGN] Đã ghép {ok} file vào bản vẽ hiện hành '{Path.GetFileName(combined)}'.");
        }

        var names = ActivityLogger.FileList(results.Where(r => r.Status == DgnBatchStatus.Ok).Select(r => r.Source));
        var where = combined is not null
            ? $"ghép vào {ActivityLogger.FileName(combined)}"
            : "rời từng file";
        ActivityLogger.Result("ISURVEY_DGN_TO_CAD",
            $"{where}: {ok} thành công, {skipped} bỏ qua, {failed} lỗi. File: {names}");

        foreach (var r in results.Where(r => r.Status == DgnBatchStatus.Ok && r.Output is not null))
            ed.WriteMessage($"\n[iSurvey][DGN]   ✓ {r.Output}");

        foreach (var r in results.Where(r => r.Status == DgnBatchStatus.Failed))
        {
            ed.WriteMessage($"\n[iSurvey][DGN]   ✗ {Path.GetFileName(r.Source)}: {r.Message}");
            if (r.LogPath is not null)
                ed.WriteMessage($"\n[iSurvey][DGN]     log: {r.LogPath}");
        }

        ed.WriteMessage("\n[iSurvey][DGN] Log từng file: %LocalAppData%\\iSurvey\\logs\\dgn_*.log");

        var realFailures = results
            .Where(r => r.Status == DgnBatchStatus.Failed
                        && !string.Equals(r.Message, "đã hủy", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (realFailures.Count > 0)
        {
            var failedList = realFailures
                .Take(8)
                .Select(r => $"• {Path.GetFileName(r.Source)}: {r.Message}");
            var extra = realFailures.Count > 8 ? $"\n… và {realFailures.Count - 8} file khác (xem Command Line)." : "";
            ShowImportErrorBox(
                $"Nhập DGN xong: {ok} thành công, {realFailures.Count} file không chuyển đổi được.\n\n" +
                string.Join("\n", failedList) + extra +
                "\n\nLog chi tiết: %LocalAppData%\\iSurvey\\logs\\dgn_*.log");
        }
    }

    private static void WriteSummary(Autodesk.AutoCAD.EditorInput.Editor ed, DgnImportReport r, string sourcePath)
    {
        if (r.Error is not null)
        {
            ed.WriteMessage($"\n[iSurvey][DGN] KHÔNG hoàn tất: {r.Error}");
            iSurvey.Auth.ActivityLogger.Enqueue("error", "ISURVEY_DGN_TO_CAD", new { message = r.Error });
            if (r.LogPath is not null)
                ed.WriteMessage($"\n[iSurvey][DGN] Log chi tiết: {r.LogPath}");
            if (!string.Equals(r.Error, "đã hủy", StringComparison.OrdinalIgnoreCase))
            {
                ShowImportErrorBox(
                    $"Không chuyển đổi được file {Path.GetFileName(sourcePath)}.\n\n" +
                    r.Error +
                    (r.LogPath is null ? "" : "\n\nLog: " + r.LogPath));
            }
            return;
        }

        ed.WriteMessage(
            $"\n[iSurvey][DGN] Hoàn tất: {r.ImportedEntities} đối tượng nhập; Explode {r.ExplodedCells} cell; " +
            $"layer đổi tên {r.LayersRenamed}, gộp {r.LayersMerged}; font TCVN3 ➔ Unicode {r.TextsConverted} chuỗi; " +
            $"dọn {r.LinetypesPurged} linetype + {r.LayersPurged} layer + {r.BlocksPurged} block.");
        ActivityLogger.Result("ISURVEY_DGN_TO_CAD",
            $"file {ActivityLogger.FileName(sourcePath)}, {r.ImportedEntities} đối tượng, explode {r.ExplodedCells} cell, {r.TextsConverted} chuỗi font");

        if (r.Extents is { } e)
        {
            ed.WriteMessage(
                $"\n[iSurvey][DGN] Vùng bao: ({e.MinPoint.X:0.###}, {e.MinPoint.Y:0.###}) – ({e.MaxPoint.X:0.###}, {e.MaxPoint.Y:0.###})");
        }

        foreach (var warning in r.Warnings)
            ed.WriteMessage($"\n[iSurvey][DGN] Cảnh báo: {warning}");

        if (r.ExplodeFailures > 0)
            ed.WriteMessage($"\n[iSurvey][DGN] {r.ExplodeFailures} cell không Explode được (giữ nguyên là block).");

        ed.WriteMessage("\n[iSurvey][DGN] Gõ UNDO 2 lần để hoàn tác (lần 1: hậu xử lý, lần 2: DGNIMPORT).");
        if (r.LogPath is not null)
            ed.WriteMessage($"\n[iSurvey][DGN] Log chi tiết: {r.LogPath}");
    }

    /// <summary>
    /// Thử nhanh: %TEMP%\isurvey-dgn-progress-seed.flag — mỗi dòng một đường dẫn .dgn (bỏ hộp thoại).
    /// Nhiều dòng = Batch ghép. File cờ bị xóa ngay khi đọc.
    /// </summary>
    private static DgnImportOptions? TryLoadProgressSeed()
    {
        var flag = Path.Combine(Path.GetTempPath(), "isurvey-dgn-progress-seed.flag");
        if (!File.Exists(flag))
            return null;
        try
        {
            var paths = File.ReadAllLines(flag)
                .Select(l => l.Trim().Trim('"', '\'', ' ', '\t'))
                .Where(l => l.Length > 0 && !l.StartsWith("#", StringComparison.Ordinal) && File.Exists(l))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            File.Delete(flag);
            if (paths.Count == 0)
                return null;

            var first = paths[0];
            var options = DgnImportOptions.FromSettings(UserSettingsStore.Load(null), first);
            options.FilePath = first;
            options.BatchFiles = paths;
            options.BatchCombine = true;
            options.PurgeJunk = true;
            options.ZoomToImport = true;
            options.UseSubUnits = false; // Master — không hỏi người dùng
            options.ImportMode = 2;
            // path ➔ Default ➔ Master ➔ Standard. Chuỗi rõ ràng, không dựa Enter trống.
            options.CommandArgs = ["{path}", "Default", "{units}", "{mapping}"];
            options.MappingSetup = "Standard";
            return options;
        }
        catch
        {
            try { File.Delete(flag); } catch { /* bỏ qua */ }
            return null;
        }
    }
}
