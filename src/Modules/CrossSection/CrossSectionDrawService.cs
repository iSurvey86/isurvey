using System.Globalization;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using iSurvey.Modules.Profile;
using iSurvey.Modules.Terrain;
using iSurvey.Modules.Tuyen;
using AcadColor = Autodesk.AutoCAD.Colors.Color;
using ColorMethod = Autodesk.AutoCAD.Colors.ColorMethod;

namespace iSurvey.Modules.CrossSection;

/// <summary>
/// Vẽ mặt cắt ngang trên Model: cọc/Km + hoa thị trên; đất giữa; đầu bảng dưới.
/// X = offset (m); Y đất = (Z − Z0) × (H/V). Gốc mỗi ô = góc dưới-trái (đáy đầu bảng).
/// </summary>
internal static class CrossSectionDrawService
{
    public static double Exaggerate(int horizontalScale, int verticalScale) =>
        horizontalScale / (double)Math.Max(1, verticalScale);

    public static TerrainRecord? ResolveTerrain(Document doc, RouteRecord route)
    {
        try
        {
            var models = TerrainStore.Load(doc.Database);
            if (models.Count == 0)
                return null;
            if (!string.IsNullOrWhiteSpace(route.TerrainId))
            {
                foreach (var m in models)
                {
                    if (string.Equals(m.Id, route.TerrainId, StringComparison.OrdinalIgnoreCase))
                        return m;
                }
            }

            return models[0];
        }
        catch
        {
            return null;
        }
    }

    public static double SuggestDatum(IReadOnlyList<CrossSectionSampleService.GroundSample> samples, double margin = 2)
    {
        var min = double.PositiveInfinity;
        foreach (var s in samples)
        {
            if (!s.HasZ)
                continue;
            if (s.Z < min)
                min = s.Z;
        }

        if (double.IsInfinity(min))
            return 0;
        return Math.Floor(min - margin);
    }

    public static (double CellW, double CellH) MeasureCell(CrossSectionOptions options)
    {
        var left = Math.Max(1, options.LeftWidthM);
        var right = Math.Max(1, options.RightWidthM);
        var th = Math.Max(0.5, options.TextHeight);
        var labelW = Math.Max(40, options.LabelWidth);
        var rows = options.Rows is { Count: > 0 } ? options.Rows : CrossSectionBandRow.CreateDefaultList();
        var bandH = CrossSectionBandRow.TotalHeight(rows);
        var groundH = Math.Max(options.MinGroundHeight, 40);
        var hoa = ResolveFlagSize(options, th);
        // Cột hoa + 1 dòng lý trình phía trên tim.
        var headerH = Math.Max(th * 3.5, options.DrawFlag ? hoa + th * 2.2 : th * 2.5);
        var groundW = left + right;
        // Thước Z trái ngoài khung đất.
        var zScale = th * 5;
        var cellW = labelW + zScale + groundW + options.CellGapX;
        var cellH = headerH + groundH + bandH + options.CellGapY;
        return (cellW, cellH);
    }

    public static void EraseHandles(Document doc, IReadOnlyList<string> handles, bool lockDocument = true)
    {
        if (handles is null || handles.Count == 0)
            return;
        if (lockDocument)
        {
            using (doc.LockDocument())
                EraseHandlesCore(doc, handles);
            return;
        }

        EraseHandlesCore(doc, handles);
    }

    private static void EraseHandlesCore(Document doc, IReadOnlyList<string> handles)
    {
        using var tr = doc.TransactionManager.StartTransaction();
        foreach (var text in handles)
        {
            if (string.IsNullOrWhiteSpace(text))
                continue;
            try
            {
                var handle = new Handle(Convert.ToInt64(text, 16));
                if (!doc.Database.TryGetObjectId(handle, out var id) || id.IsNull)
                    continue;
                if (tr.GetObject(id, OpenMode.ForWrite, true) is not Entity ent || ent.IsErased)
                    continue;
                ent.Erase(true);
            }
            catch
            {
                // bỏ handle hỏng
            }
        }

        tr.Commit();
    }

    public static List<string> DrawGrid(
        Document doc,
        RouteRecord route,
        CrossSectionOptions options,
        IReadOnlyList<CrossSectionSampleService.SectionCut> cuts,
        Point3d insert,
        Action<int, int, string>? progress = null,
        IReadOnlyList<string>? eraseHandles = null)
    {
        if (eraseHandles is { Count: > 0 })
            EraseHandles(doc, eraseHandles);

        var handles = new List<string>();
        if (cuts.Count == 0)
            return handles;

        var cols = Math.Max(1, options.GridColumns);
        var rowsPerBlock = Math.Max(1, options.GridRows);
        var perBlock = cols * rowsPerBlock;
        var (strideX, strideY) = MeasureCell(options);
        var blockGapY = strideY * 0.25;
        var phong = Exaggerate(options.HorizontalScale, options.VerticalScale);
        var left = Math.Max(1, options.LeftWidthM);
        var right = Math.Max(1, options.RightWidthM);
        var th = Math.Max(0.5, options.TextHeight);
        var groundH = Math.Max(options.MinGroundHeight, 40);
        var labelW = Math.Max(40, options.LabelWidth);
        var rows = options.Rows is { Count: > 0 }
            ? options.Rows
            : CrossSectionBandRow.CreateDefaultList();
        var fillByRow = options.FillByRow;
        var datum = double.IsNaN(options.Datum) || double.IsInfinity(options.Datum)
            ? 0
            : options.Datum;

        using var docLock = doc.LockDocument();
        using var tr = doc.TransactionManager.StartTransaction();
        var db = doc.Database;
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var space = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
        EnsureLayer(tr, db, iSurveyLayers.TnBang, 7);
        EnsureLayer(tr, db, iSurveyLayers.TnChu, 7);
        EnsureLayer(tr, db, iSurveyLayers.TnDat, 3);
        EnsureLayer(tr, db, iSurveyLayers.TnLuoi, 8);
        var styleId = ProfileTextStyles.Ensure(tr, db);

        for (var i = 0; i < cuts.Count; i++)
        {
            progress?.Invoke(i + 1, cuts.Count, $"Vẽ lát {i + 1}/{cuts.Count}…");
            var cut = cuts[i];
            var block = i / perBlock;
            var indexInBlock = i % perBlock;
            int col;
            int rowInBlock;
            if (fillByRow)
            {
                col = indexInBlock % cols;
                rowInBlock = indexInBlock / cols;
            }
            else
            {
                rowInBlock = indexInBlock % rowsPerBlock;
                col = indexInBlock / rowsPerBlock;
            }

            var origin = new Point3d(
                insert.X + col * strideX,
                insert.Y - rowInBlock * strideY - block * (rowsPerBlock * strideY + blockGapY),
                0);

            DrawOne(tr, space, styleId, cut, options, rows, origin, left, right, groundH, phong, th, labelW, datum, handles);
        }

        tr.Commit();
        return handles;
    }

    private static double ResolveFlagSize(CrossSectionOptions options, double th)
    {
        if (!options.DrawFlag)
            return th * 2;
        var h = options.FlagHeight > 0 ? options.FlagHeight : 15;
        var scale = options.FlagScale > 0 ? options.FlagScale : 0.25;
        // Chiều cao + tỷ lệ ADS: cỡ hoa ≈ FlagHeight × (0.75 + FlagScale).
        return Math.Max(th * 4, h * (0.75 + scale));
    }

    private static void DrawOne(
        Transaction tr,
        BlockTableRecord space,
        ObjectId styleId,
        CrossSectionSampleService.SectionCut cut,
        CrossSectionOptions options,
        IReadOnlyList<CrossSectionBandRow> rows,
        Point3d origin,
        double left,
        double right,
        double groundH,
        double phong,
        double th,
        double labelW,
        double datum,
        List<string> handles)
    {
        var bandH = CrossSectionBandRow.TotalHeight(rows);
        var zScale = th * 5;
        var x0 = origin.X + labelW + zScale;
        var yBandBottom = origin.Y;
        var yGround0 = yBandBottom + bandH;
        var width = left + right;
        var xRight = x0 + width;
        var xCenter = x0 + left;
        var yTop = yGround0 + groundH;
        var hoa = ResolveFlagSize(options, th);
        var headerH = Math.Max(th * 3.5, options.DrawFlag ? hoa + th * 2.2 : th * 2.5);

        // —— Đầu bảng ——
        DrawBands(tr, space, styleId, cut, rows, origin.X, labelW, x0, xRight, yBandBottom, th, handles);

        // —— Khung đất ——
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yGround0, xRight, yGround0, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yTop, xRight, yTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yGround0, x0, yTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, xRight, yGround0, xRight, yTop, handles);
        AddDashed(tr, space, iSurveyLayers.TnLuoi, 8, xCenter, yGround0, xCenter, yTop, th, handles);

        // Giống MCD: đáy khung = MSS; Y đất = (Z − MSS) × (H/V). Ô lưới giữ nguyên kích thước.
        // Đường đất
        var pl = new Polyline();
        var n = 0;
        foreach (var s in cut.Samples)
        {
            if (!s.HasZ)
                continue;
            var x = x0 + (s.Offset + left);
            var y = yGround0 + (s.Z - datum) * phong;
            if (y < yGround0)
                y = yGround0;
            if (y > yTop)
                y = yTop;
            pl.AddVertexAt(n++, new Point2d(x, y), 0, 0, 0);
        }

        if (n >= 2)
        {
            pl.Layer = iSurveyLayers.TnDat;
            pl.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, 3);
            try { pl.ConstantWidth = Math.Max(th * 0.08, 0.4); }
            catch { /* giữ nét mặc định */ }
            space.AppendEntity(pl);
            tr.AddNewlyCreatedDBObject(pl, true);
            handles.Add(pl.Handle.ToString());
        }
        else
        {
            pl.Dispose();
        }

        // Thước Z: đáy = MSS, đỉnh = MSS + cao khung / phóng đứng
        var stepZ = PickStepZ(groundH / phong, th, phong);
        var zMax = datum + groundH / phong;
        for (var z = datum; z <= zMax + 1e-6; z += stepZ)
        {
            var y = yGround0 + (z - datum) * phong;
            if (y > yTop + 1e-6)
                break;
            AddLine(tr, space, iSurveyLayers.TnLuoi, 8, x0 - th * 0.4, y, x0, y, handles);
            AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
                new Point3d(x0 - th * 0.6, y, 0),
                z.ToString("0.##", CultureInfo.InvariantCulture), th * 0.85, handles,
                AttachmentPoint.MiddleRight);
        }

        // Offset dưới mép đáy khung — không chồng đường đất khi Z gần MSS.
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(x0, yGround0 - th * 0.25, 0),
            (-left).ToString("0.##", CultureInfo.InvariantCulture), th * 0.75, handles,
            AttachmentPoint.TopCenter);
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(xCenter, yGround0 - th * 0.25, 0),
            "0", th * 0.75, handles, AttachmentPoint.TopCenter);
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(xRight, yGround0 - th * 0.25, 0),
            right.ToString("0.##", CultureInfo.InvariantCulture), th * 0.75, handles,
            AttachmentPoint.TopCenter);

        // —— Hoa thị giữa trục + một dòng lý trình; tỷ lệ / MSS góc phải ——
        var title = ResolveStationTitle(cut);
        var meta = "1/" + options.VerticalScale + "; 1/" + options.HorizontalScale
            + "   MSS " + datum.ToString("0.##", CultureInfo.InvariantCulture);

        if (options.DrawFlag)
        {
            // Gốc hoa ADS = đỉnh khung đất (chữ X cắt mép trên).
            DrawHoaThi(tr, space, styleId, cut, xCenter, yTop, hoa, th, handles);
            var yTitle = yTop + hoa + th * 0.4;
            AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
                new Point3d(xCenter, yTitle, 0), title, th, handles, AttachmentPoint.BottomCenter);
            AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
                new Point3d(xRight, yTop + th * 0.35, 0), meta, th * 0.8, handles, AttachmentPoint.BottomRight);
        }
        else
        {
            var yTitle = yTop + th * 1.1;
            AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
                new Point3d(xCenter, yTitle, 0), title, th, handles, AttachmentPoint.BottomCenter);
            AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
                new Point3d(xRight, yTitle, 0), meta, th * 0.85, handles, AttachmentPoint.BottomRight);
        }

        _ = headerH;
    }

    /// <summary>Một dòng tiêu đề: tên cọc nếu khác Km; không in hai dòng Km trùng.</summary>
    private static string ResolveStationTitle(CrossSectionSampleService.SectionCut cut)
    {
        var km = RouteService.FormatChainage(cut.Chainage);
        var name = (cut.Station.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return km;
        if (string.Equals(name, km, StringComparison.OrdinalIgnoreCase))
            return km;
        // Tên chỉ là số lý trình / trùng FormatChainage → một dòng.
        if (name.StartsWith("Km", StringComparison.OrdinalIgnoreCase) || name.IndexOf('+') >= 0)
            return string.Equals(name.Replace(" ", ""), km.Replace(" ", ""), StringComparison.OrdinalIgnoreCase)
                ? km
                : name;
        return name;
    }

    /// <summary>
    /// true khi cao độ mẫu nằm sát đáy ô (< ~20% cao khung) — nên hạ MSS để nâng đường đất.
    /// Không đổi MSS; chỉ để cảnh báo.
    /// </summary>
    public static bool IsGroundNearFloor(
        CrossSectionOptions options,
        IReadOnlyList<CrossSectionSampleService.SectionCut> cuts)
    {
        var phong = Exaggerate(options.HorizontalScale, options.VerticalScale);
        var groundH = Math.Max(options.MinGroundHeight, 40);
        var datum = double.IsNaN(options.Datum) || double.IsInfinity(options.Datum)
            ? 0
            : options.Datum;
        var maxY = 0.0;
        var any = false;
        foreach (var cut in cuts)
        {
            foreach (var s in cut.Samples)
            {
                if (!s.HasZ)
                    continue;
                any = true;
                var y = (s.Z - datum) * phong;
                if (y > maxY)
                    maxY = y;
            }
        }

        if (!any)
            return false;
        return maxY < groundH * 0.2;
    }

    private static void DrawBands(
        Transaction tr,
        BlockTableRecord space,
        ObjectId styleId,
        CrossSectionSampleService.SectionCut cut,
        IReadOnlyList<CrossSectionBandRow> rows,
        double xLabel0,
        double labelW,
        double x0,
        double xRight,
        double yBottom,
        double defaultTh,
        List<string> handles)
    {
        // Hàng: index 0 gần đất (trên), cuối = đáy.
        var yCursor = yBottom;
        var bandTops = new double[rows.Count];
        var bandBottoms = new double[rows.Count];
        for (var i = rows.Count - 1; i >= 0; i--)
        {
            var h = Math.Max(1, rows[i].RowHeight);
            bandBottoms[i] = yCursor;
            bandTops[i] = yCursor + h;
            yCursor += h;
        }

        var yBandTop = yCursor;
        // Khung ngoài đầu bảng
        AddLine(tr, space, iSurveyLayers.TnBang, 7, xLabel0, yBottom, xRight, yBottom, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, xLabel0, yBandTop, xRight, yBandTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, xLabel0, yBottom, xLabel0, yBandTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, xRight, yBottom, xRight, yBandTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yBottom, x0, yBandTop, handles);

        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var yB = bandBottoms[i];
            var yT = bandTops[i];
            if (i > 0)
                AddLine(tr, space, iSurveyLayers.TnBang, 7, xLabel0, yT, xRight, yT, handles);

            var th = Math.Max(0.5, row.TextHeight > 0 ? row.TextHeight : defaultTh);
            var label = string.IsNullOrWhiteSpace(row.Label) ? row.Content : row.Label;
            AddText(tr, space, styleId, string.IsNullOrWhiteSpace(row.Layer) ? iSurveyLayers.TnChu : row.Layer, ResolveColor(row),
                new Point3d(xLabel0 + labelW * 0.5, (yB + yT) * 0.5, 0),
                label, th, handles, AttachmentPoint.MiddleCenter);

            var key = ContentKey(row.Content);
            if (key is "so_hoa" or "hoa_thi" or "hoathi")
            {
                var size = Math.Min(yT - yB, xRight - x0) * 0.85;
                var cx = (x0 + xRight) * 0.5;
                var cy = yB + (yT - yB) * 0.12;
                DrawHoaThi(tr, space, styleId, cut, cx, cy, size, th, handles);
            }
        }

        // x0 = mép trái khung đất tại offset = leftExtent (thường −LeftWidth).
        var leftExtent = cut.Samples.Count > 0 ? cut.Samples[0].Offset : 0;
        // Nhãn thưa: biên / tim / điểm gãy — tránh chồng chữ khi bước mẫu = 1 m.
        var labelIdx = SelectSparseLabelIndices(cut.Samples, defaultTh);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var key = ContentKey(row.Content);
            if (key is "so_hoa" or "hoa_thi" or "hoathi" or "empty")
                continue;

            var yB = bandBottoms[i];
            var yT = bandTops[i];
            var th = Math.Max(0.5, row.TextHeight > 0 ? row.TextHeight : defaultTh);
            var layer = string.IsNullOrWhiteSpace(row.Layer) ? iSurveyLayers.TnChu : row.Layer;
            var color = ResolveColor(row);
            var prevLabeled = -1;

            for (var si = 0; si < cut.Samples.Count; si++)
            {
                if (!labelIdx.Contains(si))
                    continue;

                var s = cut.Samples[si];
                var x = x0 + (s.Offset - leftExtent);
                if (x < x0 - 1e-6 || x > xRight + 1e-6)
                    continue;

                if (key is "le" or "cao_do" or "z")
                    AddLine(tr, space, iSurveyLayers.TnLuoi, 8, x, yB, x, yT, handles);

                var text = key is "le"
                    ? ResolveLeSparse(cut, si, prevLabeled)
                    : ResolveBandCell(key, cut, si);
                prevLabeled = si;
                if (string.IsNullOrWhiteSpace(text))
                    continue;

                if (IsVertical(key))
                    WriteVertical(tr, space, styleId, layer, color, x, yB, yT - yB, th, text, handles);
                else
                    AddText(tr, space, styleId, layer, color,
                        new Point3d(x + th * 0.1, (yB + yT) * 0.5, 0), text, th, handles,
                        AttachmentPoint.MiddleLeft);
            }
        }
    }

    /// <summary>
    /// Chọn cột ghi số: biên, tim, cực trị / gãy độ dốc, rồi thưa theo khoảng tối thiểu ≈ cao chữ.
    /// </summary>
    private static HashSet<int> SelectSparseLabelIndices(
        IReadOnlyList<CrossSectionSampleService.GroundSample> samples,
        double textHeight)
    {
        var keep = new HashSet<int>();
        if (samples.Count == 0)
            return keep;
        if (samples.Count == 1)
        {
            keep.Add(0);
            return keep;
        }

        keep.Add(0);
        keep.Add(samples.Count - 1);
        for (var i = 0; i < samples.Count; i++)
        {
            if (Math.Abs(samples[i].Offset) < 0.05)
                keep.Add(i);
        }

        var candidates = new List<int>();
        for (var i = 1; i < samples.Count - 1; i++)
        {
            var a = samples[i - 1];
            var b = samples[i];
            var c = samples[i + 1];
            if (!a.HasZ || !b.HasZ || !c.HasZ)
                continue;
            var d1 = b.Z - a.Z;
            var d2 = c.Z - b.Z;
            // Cực trị hoặc đổi dấu độ dốc rõ.
            if (d1 * d2 < 0 || Math.Abs(d2 - d1) >= 0.15)
                candidates.Add(i);
        }

        // Thêm mốc đều ~5 m nếu vùng phẳng ít điểm gãy.
        var span = Math.Abs(samples[^1].Offset - samples[0].Offset);
        var step = 5.0;
        if (span > 1e-6)
        {
            for (var t = samples[0].Offset + step; t < samples[^1].Offset - 0.1; t += step)
            {
                var best = -1;
                var bestD = double.PositiveInfinity;
                for (var i = 1; i < samples.Count - 1; i++)
                {
                    var d = Math.Abs(samples[i].Offset - t);
                    if (d < bestD)
                    {
                        bestD = d;
                        best = i;
                    }
                }

                if (best >= 0 && bestD <= step * 0.6)
                    candidates.Add(best);
            }
        }

        candidates.Sort();
        var minGap = Math.Max(5.0, textHeight * 1.5);
        foreach (var idx in candidates)
        {
            if (keep.Contains(idx))
                continue;
            var ok = true;
            var ox = samples[idx].Offset;
            foreach (var k in keep)
            {
                if (Math.Abs(samples[k].Offset - ox) < minGap)
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
                keep.Add(idx);
        }

        return keep;
    }

    private static string ResolveBandCell(string key, CrossSectionSampleService.SectionCut cut, int index)
    {
        if (index < 0 || index >= cut.Samples.Count)
            return "";
        var s = cut.Samples[index];
        return key switch
        {
            "cao_do" or "z" => s.HasZ ? s.Z.ToString("0.00", CultureInfo.InvariantCulture) : "",
            "le" => ResolveLeSparse(cut, index, index - 1),
            _ => ""
        };
    }

    /// <summary>Khoảng cách lẻ giữa các cột đã ghi (không phải từng bước mẫu).</summary>
    private static string ResolveLeSparse(
        CrossSectionSampleService.SectionCut cut,
        int index,
        int prevLabeledIndex)
    {
        var s = cut.Samples[index];
        if (Math.Abs(s.Offset) < 0.05)
            return "";
        if (prevLabeledIndex < 0 || prevLabeledIndex >= cut.Samples.Count)
            return Math.Abs(s.Offset).ToString("0.##", CultureInfo.InvariantCulture);
        var prev = cut.Samples[prevLabeledIndex];
        var d = Math.Abs(s.Offset - prev.Offset);
        return d < 0.05 ? "" : d.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private static bool IsVertical(string key) =>
        key is "cao_do" or "z" or "le";

    private static string ContentKey(string? content) =>
        (content ?? "").Trim().ToLowerInvariant();

    private static short ResolveColor(CrossSectionBandRow row) =>
        row.ColorAci is >= 1 and <= 255 ? (short)row.ColorAci : (short)256;

    /// <summary>
    /// Hoa thị / đầu cờ trên tim — hình học lấy từ mẫu ADS <c>tim.dwg</c>
    /// (cột đứng + hai cánh tam giác đối xứng, gốc tại đỉnh khung đất).
    /// <paramref name="cx"/> = tim; <paramref name="hy"/> = đỉnh khung đất (gốc mẫu Y=0).
    /// <paramref name="size"/> ≈ chiều cao cột đứng sau khi scale.
    /// </summary>
    private static void DrawHoaThi(
        Transaction tr,
        BlockTableRecord space,
        ObjectId styleId,
        CrossSectionSampleService.SectionCut cut,
        double cx,
        double hy,
        double size,
        double th,
        List<string> handles)
    {
        _ = styleId;
        _ = cut;
        _ = th;
        // Tọa độ mẫu ADS (tim.dwg): cột 0→1.5; hai PLINE cánh 4 đỉnh.
        const double unitStem = 1.5;
        var s = Math.Max(size, th * 4) / unitStem;

        // Cột đứng.
        AddLine(tr, space, iSurveyLayers.TnDat, 3,
            cx, hy, cx, hy + unitStem * s, handles);

        // Cánh phải (theo chiều tăng LT).
        AddPline(tr, space, iSurveyLayers.TnDat, 3, handles,
            cx + (-0.3536) * s, hy + (-0.3536) * s,
            cx + 1.4142 * s, hy + 1.4142 * s,
            cx + 1.9551 * s, hy + 0.3430 * s,
            cx + 0.7071 * s, hy + 0.7071 * s);

        // Cánh trái (đối xứng).
        AddPline(tr, space, iSurveyLayers.TnDat, 3, handles,
            cx + 0.3536 * s, hy + (-0.3536) * s,
            cx + (-1.4142) * s, hy + 1.4142 * s,
            cx + (-1.9551) * s, hy + 0.3430 * s,
            cx + (-0.7071) * s, hy + 0.7071 * s);
    }

    private static void AddPline(
        Transaction tr,
        BlockTableRecord space,
        string layer,
        short color,
        List<string> handles,
        params double[] xy)
    {
        if (xy.Length < 4 || xy.Length % 2 != 0)
            return;
        var pl = new Polyline();
        var n = 0;
        for (var i = 0; i < xy.Length; i += 2)
            pl.AddVertexAt(n++, new Point2d(xy[i], xy[i + 1]), 0, 0, 0);
        pl.Layer = layer;
        if (color is >= 1 and <= 255)
            pl.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, color);
        space.AppendEntity(pl);
        tr.AddNewlyCreatedDBObject(pl, true);
        handles.Add(pl.Handle.ToString());
    }

    private static double PickStepZ(double spanZ, double th, double phong)
    {
        var minStep = th * 1.5 / Math.Max(1e-6, phong);
        var candidates = new[] { 1.0, 2.0, 5.0, 10.0, 20.0, 50.0, 100.0 };
        foreach (var c in candidates)
        {
            if (c >= minStep && spanZ / c <= 12)
                return c;
        }

        return Math.Max(minStep, 20);
    }

    private static void EnsureLayer(Transaction tr, Database db, string name, short color)
    {
        var lt = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
        if (lt.Has(name))
            return;
        lt.UpgradeOpen();
        var layer = new LayerTableRecord
        {
            Name = name,
            Color = AcadColor.FromColorIndex(ColorMethod.ByAci, color)
        };
        lt.Add(layer);
        tr.AddNewlyCreatedDBObject(layer, true);
    }

    private static void AddLine(
        Transaction tr, BlockTableRecord space, string layer, short color,
        double x0, double y0, double x1, double y1, List<string> handles)
    {
        var line = new Line(new Point3d(x0, y0, 0), new Point3d(x1, y1, 0)) { Layer = layer };
        if (color is >= 1 and <= 255)
            line.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, color);
        space.AppendEntity(line);
        tr.AddNewlyCreatedDBObject(line, true);
        handles.Add(line.Handle.ToString());
    }

    private static void AddDashed(
        Transaction tr, BlockTableRecord space, string layer, short color,
        double x0, double y0, double x1, double y1, double textHeight, List<string> handles)
    {
        var dy = y1 - y0;
        var len = Math.Abs(dy);
        if (len < 1e-9)
            return;
        var dash = Math.Max(textHeight * 1.2, 8.0);
        var gap = Math.Max(textHeight * 0.7, 4.0);
        var pos = 0.0;
        var sign = dy >= 0 ? 1.0 : -1.0;
        while (pos < len - 1e-9)
        {
            var end = Math.Min(pos + dash, len);
            AddLine(tr, space, layer, color, x0, y0 + sign * pos, x0, y0 + sign * end, handles);
            pos = end + gap;
        }
    }

    private static void AddText(
        Transaction tr, BlockTableRecord space, ObjectId styleId, string layer, short color,
        Point3d pos, string content, double height, List<string> handles,
        AttachmentPoint justify)
    {
        if (string.IsNullOrWhiteSpace(content))
            return;
        var text = new DBText
        {
            Height = Math.Max(0.5, height),
            TextString = content,
            Layer = layer,
            TextStyleId = styleId,
            Position = pos
        };
        if (color is >= 1 and <= 255)
            text.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, color);
        space.AppendEntity(text);
        tr.AddNewlyCreatedDBObject(text, true);
        text.Justify = justify;
        text.AlignmentPoint = pos;
        try { text.AdjustAlignment(space.Database); }
        catch { /* keep */ }
        handles.Add(text.Handle.ToString());
    }

    private static void WriteVertical(
        Transaction tr, BlockTableRecord space, ObjectId styleId,
        string layer, short color,
        double x, double yBottom, double rowHeight, double textHeight, string text, List<string> handles)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;
        var th = Math.Max(0.5, textHeight);
        var yMid = yBottom + rowHeight * 0.5;
        var dbText = new DBText
        {
            Height = th,
            TextString = text,
            Layer = layer,
            TextStyleId = styleId,
            Rotation = Math.PI / 2.0,
            Position = new Point3d(x, yMid, 0)
        };
        if (color is >= 1 and <= 255)
            dbText.Color = AcadColor.FromColorIndex(ColorMethod.ByAci, color);
        space.AppendEntity(dbText);
        tr.AddNewlyCreatedDBObject(dbText, true);
        dbText.Justify = AttachmentPoint.MiddleCenter;
        dbText.AlignmentPoint = new Point3d(x, yMid, 0);
        try { dbText.AdjustAlignment(space.Database); }
        catch { /* keep */ }
        handles.Add(dbText.Handle.ToString());
    }
}
