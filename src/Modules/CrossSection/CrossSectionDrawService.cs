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
        var hoa = Math.Max(th * 8, 24);
        var headerH = Math.Max(th * 3.2, hoa + th * 0.8);
        var groundW = left + right;
        // Thước Z trái ngoài khung đất.
        var zScale = th * 5;
        var cellW = labelW + zScale + groundW + options.CellGapX;
        var cellH = headerH + groundH + bandH + options.CellGapY;
        return (cellW, cellH);
    }

    public static List<string> DrawGrid(
        Document doc,
        RouteRecord route,
        CrossSectionOptions options,
        IReadOnlyList<CrossSectionSampleService.SectionCut> cuts,
        Point3d insert,
        Action<int, int, string>? progress = null)
    {
        var handles = new List<string>();
        if (cuts.Count == 0)
            return handles;

        var grid = options.GridSize is 1 or 2 or 4 ? options.GridSize : 2;
        var cols = grid;
        var (strideX, strideY) = MeasureCell(options);
        var phong = Exaggerate(options.HorizontalScale, options.VerticalScale);
        var left = Math.Max(1, options.LeftWidthM);
        var right = Math.Max(1, options.RightWidthM);
        var th = Math.Max(0.5, options.TextHeight);
        var groundH = Math.Max(options.MinGroundHeight, 40);
        var labelW = Math.Max(40, options.LabelWidth);
        var rows = options.Rows is { Count: > 0 }
            ? options.Rows
            : CrossSectionBandRow.CreateDefaultList();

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
            var col = i % cols;
            var row = i / cols;
            var origin = new Point3d(
                insert.X + col * strideX,
                insert.Y - row * strideY,
                0);

            var datum = options.AutoDatum || double.IsNaN(options.Datum)
                ? SuggestDatum(cut.Samples)
                : options.Datum;

            DrawOne(tr, space, styleId, cut, options, rows, origin, left, right, groundH, phong, th, labelW, datum, handles);
        }

        tr.Commit();
        return handles;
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
        var hoa = Math.Max(th * 8, 24);
        var headerH = Math.Max(th * 3.2, hoa + th * 0.8);

        // —— Đầu bảng ——
        DrawBands(tr, space, styleId, cut, rows, origin.X, labelW, x0, xRight, yBandBottom, th, handles);

        // —— Khung đất ——
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yGround0, xRight, yGround0, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yTop, xRight, yTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, x0, yGround0, x0, yTop, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, xRight, yGround0, xRight, yTop, handles);
        AddDashed(tr, space, iSurveyLayers.TnLuoi, 8, xCenter, yGround0, xCenter, yTop, th, handles);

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
            space.AppendEntity(pl);
            tr.AddNewlyCreatedDBObject(pl, true);
            handles.Add(pl.Handle.ToString());
        }
        else
        {
            pl.Dispose();
        }

        // Thước Z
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

        // Offset trong khung đất (mép đáy khung)
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(x0, yGround0 + th * 0.2, 0),
            (-left).ToString("0.##", CultureInfo.InvariantCulture), th * 0.75, handles,
            AttachmentPoint.BottomCenter);
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(xCenter, yGround0 + th * 0.2, 0),
            "0", th * 0.75, handles, AttachmentPoint.BottomCenter);
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(xRight, yGround0 + th * 0.2, 0),
            right.ToString("0.##", CultureInfo.InvariantCulture), th * 0.75, handles,
            AttachmentPoint.BottomCenter);

        // —— Cọc lý trình + tỷ lệ / MSS ——
        var name = string.IsNullOrWhiteSpace(cut.Station.Name)
            ? RouteService.FormatChainage(cut.Chainage)
            : cut.Station.Name;
        var km = RouteService.FormatChainage(cut.Chainage);
        var yTitle = yTop + th * 1.1;
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(x0, yTitle, 0), name, th, handles, AttachmentPoint.BottomLeft);
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(x0, yTitle + th * 1.35, 0), km, th, handles, AttachmentPoint.BottomLeft);

        var meta = "1/" + options.VerticalScale + "; 1/" + options.HorizontalScale
            + "   MSS " + datum.ToString("0.##", CultureInfo.InvariantCulture);
        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(xRight - hoa - th * 1.5, yTitle, 0), meta, th * 0.85, handles,
            AttachmentPoint.BottomRight);

        // —— Hoa thị (góc trên phải) ——
        var hx = xRight - hoa;
        var hy = yTop + th * 0.6;
        DrawHoaThi(tr, space, styleId, cut, hx, hy, hoa, th, handles);
        _ = headerH;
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
                var cx = (x0 + xRight) * 0.5 - size * 0.5;
                var cy = (yB + yT) * 0.5 - size * 0.5;
                DrawHoaThi(tr, space, styleId, cut, cx, cy, size, th, handles);
            }
        }

        // x0 = mép trái khung đất tại offset = leftExtent (thường −LeftWidth).
        var leftExtent = cut.Samples.Count > 0 ? cut.Samples[0].Offset : 0;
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

            for (var si = 0; si < cut.Samples.Count; si++)
            {
                var s = cut.Samples[si];
                var x = x0 + (s.Offset - leftExtent);
                if (x < x0 - 1e-6 || x > xRight + 1e-6)
                    continue;

                if (key is "le" or "cao_do" or "z")
                    AddLine(tr, space, iSurveyLayers.TnLuoi, 8, x, yB, x, yT, handles);

                var text = ResolveBandCell(key, cut, si);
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

    private static string ResolveBandCell(string key, CrossSectionSampleService.SectionCut cut, int index)
    {
        if (index < 0 || index >= cut.Samples.Count)
            return "";
        var s = cut.Samples[index];
        return key switch
        {
            "cao_do" or "z" => s.HasZ ? s.Z.ToString("0.00", CultureInfo.InvariantCulture) : "",
            "le" => ResolveLe(cut, index),
            _ => ""
        };
    }

    /// <summary>Khoảng cách lẻ từ tim: |offset|; bỏ trống tại tim.</summary>
    private static string ResolveLe(CrossSectionSampleService.SectionCut cut, int index)
    {
        var s = cut.Samples[index];
        if (Math.Abs(s.Offset) < 0.05)
            return "";
        // ADS: gốc tim — ghi khoảng cách từ điểm trước (đoạn lẻ trên lát).
        if (index == 0)
            return Math.Abs(s.Offset).ToString("0.##", CultureInfo.InvariantCulture);
        var prev = cut.Samples[index - 1];
        var d = Math.Abs(s.Offset - prev.Offset);
        return d < 0.05 ? "" : d.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private static bool IsVertical(string key) =>
        key is "cao_do" or "z" or "le";

    private static string ContentKey(string? content) =>
        (content ?? "").Trim().ToLowerInvariant();

    private static short ResolveColor(CrossSectionBandRow row) =>
        row.ColorAci is >= 1 and <= 255 ? (short)row.ColorAci : (short)256;

    private static void DrawHoaThi(
        Transaction tr,
        BlockTableRecord space,
        ObjectId styleId,
        CrossSectionSampleService.SectionCut cut,
        double hx,
        double hy,
        double size,
        double th,
        List<string> handles)
    {
        AddLine(tr, space, iSurveyLayers.TnBang, 7, hx, hy, hx + size, hy, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, hx, hy + size, hx + size, hy + size, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, hx, hy, hx, hy + size, handles);
        AddLine(tr, space, iSurveyLayers.TnBang, 7, hx + size, hy, hx + size, hy + size, handles);

        var cx = hx + size * 0.5;
        var cy = hy + size * 0.5;
        var tx = cut.TangentX;
        var ty = cut.TangentY;
        var lenT = Math.Sqrt(tx * tx + ty * ty);
        if (lenT < 1e-9)
        {
            tx = 1;
            ty = 0;
        }
        else
        {
            tx /= lenT;
            ty /= lenT;
        }

        var px = cut.PerpX;
        var py = cut.PerpY;
        var lenP = Math.Sqrt(px * px + py * py);
        if (lenP < 1e-9)
        {
            px = -ty;
            py = tx;
        }
        else
        {
            px /= lenP;
            py /= lenP;
        }

        // Hoa thị cục bộ: tim ngang theo hướng tuyến (phải = tăng LT), lát đứng.
        var along = size * 0.32;
        var across = size * 0.28;
        AddLine(tr, space, iSurveyLayers.TnDat, 3,
            cx - along, cy, cx + along, cy, handles);
        AddLine(tr, space, iSurveyLayers.TnLuoi, 8,
            cx, cy - across, cx, cy + across, handles);
        // Mũi hướng tăng lý trình
        var ah = size * 0.08;
        AddLine(tr, space, iSurveyLayers.TnDat, 3,
            cx + along, cy, cx + along - ah, cy + ah * 0.7, handles);
        AddLine(tr, space, iSurveyLayers.TnDat, 3,
            cx + along, cy, cx + along - ah, cy - ah * 0.7, handles);

        AddText(tr, space, styleId, iSurveyLayers.TnChu, 7,
            new Point3d(cx, hy + th * 0.15, 0), "↑LT", th * 0.55, handles,
            AttachmentPoint.BottomCenter);

        // Giữ hướng thật: xoay khung hoa thị theo azimuth tuyến trên mặt bằng.
        // Vẽ đã dùng hệ local (tim ngang); ghi bearing nhỏ.
        var bearing = Math.Atan2(tx, ty) * 180.0 / Math.PI; // từ Bắc, CW dương nếu swap — chỉ tham khảo
        if (bearing < 0)
            bearing += 360;
        _ = bearing;
        _ = px;
        _ = py;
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
