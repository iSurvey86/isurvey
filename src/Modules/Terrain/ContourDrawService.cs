using System.Globalization;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using AcadColor = Autodesk.AutoCAD.Colors.Color;

namespace iSurvey.Modules.Terrain;

/// <summary>Tùy chọn vẽ đường đồng mức đầu ra từ TIN.</summary>
public sealed class ContourDrawOptions
{
    public double MinorInterval { get; init; } = 0.5;

    /// <summary>Số bước con giữa hai đường cái (chuẩn VN thường = 5).</summary>
    public int MajorEvery { get; init; } = 5;

    public bool Smooth { get; init; } = true;

    public int SmoothPasses { get; init; } = 2;

    public string MinorLayer { get; init; } = "iSurvey_DongMuc_Con";

    public string MajorLayer { get; init; } = "iSurvey_DongMuc_Cai";

    /// <summary>Xóa đường đồng mức đầu ra cũ của cùng mô hình trước khi vẽ.</summary>
    public bool ReplaceExisting { get; init; } = true;

    public byte MinorColorR { get; init; } = 0xC4;
    public byte MinorColorG { get; init; } = 0x7A;
    public byte MinorColorB { get; init; } = 0x2A;

    public byte MajorColorR { get; init; } = 0x8B;
    public byte MajorColorG { get; init; } = 0x45;
    public byte MajorColorB { get; init; } = 0x13;

    /// <summary>Độ dày nét, đơn vị 1/100 mm (LineWeight AutoCAD). Mặc định con 0.18, cái 0.35.</summary>
    public short MinorLineWeight { get; init; } = 18;

    public short MajorLineWeight { get; init; } = 35;
}

/// <summary>Cắt đường đồng mức từ lưới TIN (Marching Triangles → nối → Chaikin).</summary>
public static class ContourDrawService
{
    private const string OutTag = "contour-out";
    private const double EndpointTol = 1e-4;
    private const double ZEps = 1e-7;

    public static int Draw(
        Autodesk.AutoCAD.ApplicationServices.Document doc,
        TerrainRecord model,
        ContourDrawOptions options)
    {
        if (doc is null || model is null || options is null)
            return 0;
        if (options.MinorInterval <= 1e-9)
            throw new ArgumentOutOfRangeException(nameof(options), "Bước đồng mức phải lớn hơn 0.");
        if (options.MajorEvery < 1)
            throw new ArgumentOutOfRangeException(nameof(options), "Bội số đường cái phải ≥ 1.");

        var triangles = TerrainService.LoadTinTriangles(doc, model);
        if (triangles.Count == 0)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Mô hình chưa có lưới TIN. Hãy chạy XAYMOHINH trước.");
            return 0;
        }

        var zMin = double.PositiveInfinity;
        var zMax = double.NegativeInfinity;
        foreach (var tri in triangles)
        {
            zMin = Math.Min(zMin, Math.Min(tri.A.Z, Math.Min(tri.B.Z, tri.C.Z)));
            zMax = Math.Max(zMax, Math.Max(tri.A.Z, Math.Max(tri.B.Z, tri.C.Z)));
        }

        if (zMax - zMin < options.MinorInterval * 0.05)
        {
            doc.Editor.WriteMessage(
                "\n[iSurvey] Cao độ gần như phẳng (Z "
                + zMin.ToString("0.###", CultureInfo.CurrentCulture) + " … "
                + zMax.ToString("0.###", CultureInfo.CurrentCulture)
                + " m). Thử bước nhỏ hơn nếu cần nhiều đường hơn.");
        }

        var levels = BuildLevels(zMin, zMax, options.MinorInterval);
        if (levels.Count == 0)
        {
            doc.Editor.WriteMessage("\n[iSurvey] Không có mức đồng mức nào trong khoảng cao của lưới.");
            return 0;
        }

        var majorStep = options.MinorInterval * options.MajorEvery;
        var drawn = 0;

        using (doc.LockDocument())
        using (var tr = doc.Database.TransactionManager.StartTransaction())
        {
            EnsureApp(tr, doc.Database);
            var minorColor = AcadColor.FromRgb(options.MinorColorR, options.MinorColorG, options.MinorColorB);
            var majorColor = AcadColor.FromRgb(options.MajorColorR, options.MajorColorG, options.MajorColorB);
            EnsureLayer(tr, doc.Database, options.MinorLayer, minorColor);
            EnsureLayer(tr, doc.Database, options.MajorLayer, majorColor);
            if (options.ReplaceExisting)
                ErasePrevious(tr, doc, model.Id);

            var space = (BlockTableRecord)tr.GetObject(doc.Database.CurrentSpaceId, OpenMode.ForWrite);
            foreach (var level in levels)
            {
                var segments = new List<(Point2d A, Point2d B)>();
                foreach (var tri in triangles)
                {
                    if (TryCut(tri, level, out var a, out var b))
                        segments.Add((a, b));
                }

                if (segments.Count == 0)
                    continue;

                var chains = Stitch(segments);
                var isMajor = IsMajor(level, majorStep);
                var layer = isMajor ? options.MajorLayer : options.MinorLayer;
                var color = isMajor ? majorColor : minorColor;
                foreach (var chain in chains)
                {
                    var pts = chain;
                    if (options.Smooth && pts.Count >= 3)
                        pts = Chaikin(pts, options.SmoothPasses, options.MinorInterval * 0.15);

                    if (pts.Count < 2)
                        continue;

                    var pl = new Polyline(pts.Count);
                    pl.SetDatabaseDefaults();
                    pl.Layer = layer;
                    pl.Color = color;
                    pl.LineWeight = ToLineWeight(isMajor ? options.MajorLineWeight : options.MinorLineWeight);
                    pl.Elevation = level;
                    pl.Closed = IsClosed(pts);
                    var count = pl.Closed && pts.Count > 1 ? pts.Count - 1 : pts.Count;
                    for (var i = 0; i < count; i++)
                        pl.AddVertexAt(i, pts[i], 0, 0, 0);
                    space.AppendEntity(pl);
                    tr.AddNewlyCreatedDBObject(pl, true);
                    pl.XData = new ResultBuffer(
                        new TypedValue((int)DxfCode.ExtendedDataRegAppName, TerrainService.AppName),
                        new TypedValue((int)DxfCode.ExtendedDataAsciiString, OutTag),
                        new TypedValue((int)DxfCode.ExtendedDataAsciiString, Clip(model.Id)),
                        new TypedValue((int)DxfCode.ExtendedDataReal, level));
                    drawn++;
                }
            }

            tr.Commit();
        }

        try
        {
            // Cần LWDISPLAY để thấy độ dày trên màn hình (như nút Lineweight trên status bar).
            doc.Database.LineWeightDisplay = true;
        }
        catch
        {
            // một số phiên bản/host có thể không cho ghi
        }

        doc.Editor.Regen();
        doc.Editor.WriteMessage(
            "\n[iSurvey] Đã vẽ " + drawn.ToString("N0") + " đường đồng mức từ \"" + model.Name
            + "\" (Z " + zMin.ToString("0.###", CultureInfo.CurrentCulture) + " … "
            + zMax.ToString("0.###", CultureInfo.CurrentCulture) + " m, bước "
            + options.MinorInterval.ToString("0.###", CultureInfo.CurrentCulture) + " m, "
            + levels.Count + " mức).");
        return drawn;
    }

    private static LineWeight ToLineWeight(short hundredthsMm)
    {
        if (hundredthsMm <= 0)
            return LineWeight.LineWeight000;
        try
        {
            return (LineWeight)hundredthsMm;
        }
        catch
        {
            return LineWeight.ByLineWeightDefault;
        }
    }

    private static List<double> BuildLevels(double zMin, double zMax, double interval)
    {
        var list = new List<double>();
        var start = Math.Ceiling((zMin - ZEps) / interval) * interval;
        for (var z = start; z <= zMax + ZEps; z += interval)
        {
            if (z < zMin - interval * 0.01 || z > zMax + interval * 0.01)
                continue;
            list.Add(Math.Round(z / interval) * interval);
        }

        return list;
    }

    private static bool IsMajor(double level, double majorStep)
    {
        if (majorStep <= 1e-12)
            return false;
        var q = level / majorStep;
        return Math.Abs(q - Math.Round(q)) < 1e-6;
    }

    private static bool TryCut(TinTriangle tri, double level, out Point2d a, out Point2d b)
    {
        a = default;
        b = default;
        var za = tri.A.Z;
        var zb = tri.B.Z;
        var zc = tri.C.Z;
        // Tránh cắt trùng đỉnh gây đoạn trùng / đứt nét.
        if (Math.Abs(za - level) < ZEps) za += ZEps;
        if (Math.Abs(zb - level) < ZEps) zb += ZEps;
        if (Math.Abs(zc - level) < ZEps) zc += ZEps;

        Span<Point2d> hits = stackalloc Point2d[3];
        var n = 0;
        if (TryEdge(tri.A.X, tri.A.Y, za, tri.B.X, tri.B.Y, zb, level, out var p0))
            hits[n++] = p0;
        if (TryEdge(tri.B.X, tri.B.Y, zb, tri.C.X, tri.C.Y, zc, level, out var p1))
            hits[n++] = p1;
        if (TryEdge(tri.C.X, tri.C.Y, zc, tri.A.X, tri.A.Y, za, level, out var p2))
            hits[n++] = p2;

        if (n < 2)
            return false;
        // Hai điểm cắt (hoặc ba khi đi qua gần đỉnh — lấy hai đầu khác nhau).
        a = hits[0];
        b = hits[1];
        if (n == 3)
        {
            // Giữ hai điểm xa nhau nhất.
            var d01 = Dist2(hits[0], hits[1]);
            var d02 = Dist2(hits[0], hits[2]);
            var d12 = Dist2(hits[1], hits[2]);
            if (d02 >= d01 && d02 >= d12) { a = hits[0]; b = hits[2]; }
            else if (d12 >= d01 && d12 >= d02) { a = hits[1]; b = hits[2]; }
        }

        return Dist2(a, b) > EndpointTol * EndpointTol;
    }

    private static bool TryEdge(
        double x0, double y0, double z0,
        double x1, double y1, double z1,
        double level,
        out Point2d p)
    {
        p = default;
        var d0 = z0 - level;
        var d1 = z1 - level;
        if (d0 * d1 > 0)
            return false;
        if (Math.Abs(d0 - d1) < 1e-15)
            return false;
        var t = d0 / (d0 - d1);
        if (t < 0 || t > 1)
            return false;
        p = new Point2d(x0 + t * (x1 - x0), y0 + t * (y1 - y0));
        return true;
    }

    private static List<List<Point2d>> Stitch(List<(Point2d A, Point2d B)> segments)
    {
        var adj = new Dictionary<long, List<(long Other, Point2d From, Point2d To)>>();
        void Add(Point2d from, Point2d to)
        {
            var ka = Key(from);
            var kb = Key(to);
            if (ka == kb)
                return;
            if (!adj.TryGetValue(ka, out var list))
            {
                list = new List<(long, Point2d, Point2d)>(2);
                adj[ka] = list;
            }

            list.Add((kb, from, to));
        }

        foreach (var (a, b) in segments)
        {
            Add(a, b);
            Add(b, a);
        }

        var used = new HashSet<(long, long)>();
        var chains = new List<List<Point2d>>();

        foreach (var start in adj.Keys)
        {
            // Ưu tiên chuỗi hở: bắt đầu ở đỉnh bậc 1.
            if (adj[start].Count != 1)
                continue;
            if (!TryWalk(start, adj, used, out var chain))
                continue;
            if (chain.Count >= 2)
                chains.Add(chain);
        }

        foreach (var start in adj.Keys)
        {
            foreach (var edge in adj[start])
            {
                var edgeKey = EdgeKey(start, edge.Other);
                if (used.Contains(edgeKey))
                    continue;
                if (!TryWalk(start, adj, used, out var chain))
                    continue;
                if (chain.Count >= 2)
                    chains.Add(chain);
            }
        }

        return chains;
    }

    private static bool TryWalk(
        long start,
        Dictionary<long, List<(long Other, Point2d From, Point2d To)>> adj,
        HashSet<(long, long)> used,
        out List<Point2d> chain)
    {
        chain = new List<Point2d>();
        if (!adj.TryGetValue(start, out var firstList) || firstList.Count == 0)
            return false;

        (long Other, Point2d From, Point2d To)? first = null;
        foreach (var e in firstList)
        {
            var ek = EdgeKey(start, e.Other);
            if (used.Contains(ek))
                continue;
            first = e;
            break;
        }

        if (first is null)
            return false;

        var cur = start;
        var next = first.Value;
        chain.Add(next.From);
        while (true)
        {
            var ek = EdgeKey(cur, next.Other);
            if (!used.Add(ek))
                break;
            chain.Add(next.To);
            cur = next.Other;
            if (!adj.TryGetValue(cur, out var list))
                break;

            (long Other, Point2d From, Point2d To)? step = null;
            foreach (var e in list)
            {
                var e2 = EdgeKey(cur, e.Other);
                if (used.Contains(e2))
                    continue;
                step = e;
                break;
            }

            if (step is null)
                break;
            next = step.Value;
        }

        return chain.Count >= 2;
    }

    private static List<Point2d> Chaikin(List<Point2d> pts, int passes, double maxOffset)
    {
        var closed = IsClosed(pts);
        var work = closed ? pts.GetRange(0, pts.Count - 1) : new List<Point2d>(pts);
        for (var pass = 0; pass < passes; pass++)
        {
            if (work.Count < 3)
                break;
            var next = new List<Point2d>(work.Count * 2);
            var n = work.Count;
            var count = closed ? n : n - 1;
            for (var i = 0; i < count; i++)
            {
                var p0 = work[i];
                var p1 = work[(i + 1) % n];
                var q = Lerp(p0, p1, 0.25);
                var r = Lerp(p0, p1, 0.75);
                if (maxOffset > 0)
                {
                    q = ClampToSegment(q, p0, p1, maxOffset);
                    r = ClampToSegment(r, p0, p1, maxOffset);
                }

                if (!closed && i == 0)
                    next.Add(p0);
                next.Add(q);
                next.Add(r);
                if (!closed && i == count - 1)
                    next.Add(p1);
            }

            work = next;
        }

        if (closed && work.Count > 0)
            work.Add(work[0]);
        return work;
    }

    private static Point2d ClampToSegment(Point2d p, Point2d a, Point2d b, double maxOffset)
    {
        var abx = b.X - a.X;
        var aby = b.Y - a.Y;
        var len2 = abx * abx + aby * aby;
        if (len2 < 1e-18)
            return a;
        var t = ((p.X - a.X) * abx + (p.Y - a.Y) * aby) / len2;
        t = Math.Max(0, Math.Min(1, t));
        var proj = new Point2d(a.X + t * abx, a.Y + t * aby);
        var dx = p.X - proj.X;
        var dy = p.Y - proj.Y;
        var d = Math.Sqrt(dx * dx + dy * dy);
        if (d <= maxOffset || d < 1e-12)
            return p;
        var s = maxOffset / d;
        return new Point2d(proj.X + dx * s, proj.Y + dy * s);
    }

    private static Point2d Lerp(Point2d a, Point2d b, double t) =>
        new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

    private static bool IsClosed(List<Point2d> pts) =>
        pts.Count >= 4 && Dist2(pts[0], pts[pts.Count - 1]) <= EndpointTol * EndpointTol * 4;

    private static double Dist2(Point2d a, Point2d b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return dx * dx + dy * dy;
    }

    private static long Key(Point2d p)
    {
        var x = (long)Math.Round(p.X / EndpointTol);
        var y = (long)Math.Round(p.Y / EndpointTol);
        return (x * 73856093L) ^ (y * 19349663L);
    }

    private static (long, long) EdgeKey(long a, long b) => a <= b ? (a, b) : (b, a);

    private static void ErasePrevious(Transaction tr, Autodesk.AutoCAD.ApplicationServices.Document doc, string modelId)
    {
        var space = (BlockTableRecord)tr.GetObject(doc.Database.CurrentSpaceId, OpenMode.ForRead);
        var doomed = new List<ObjectId>();
        foreach (ObjectId id in space)
        {
            if (tr.GetObject(id, OpenMode.ForRead) is not Polyline pl || pl.IsErased)
                continue;
            if (!IsOutputContour(pl, modelId))
                continue;
            doomed.Add(id);
        }

        foreach (var id in doomed)
        {
            var ent = (Entity)tr.GetObject(id, OpenMode.ForWrite);
            ent.Erase();
        }
    }

    private static bool IsOutputContour(Polyline pl, string modelId)
    {
        var data = pl.GetXDataForApplication(TerrainService.AppName);
        if (data is null)
            return false;
        var vals = data.AsArray();
        if (vals.Length < 3)
            return false;
        if (vals[1].Value is not string tag || !string.Equals(tag, OutTag, StringComparison.Ordinal))
            return false;
        return vals[2].Value is string id && string.Equals(id, modelId, StringComparison.OrdinalIgnoreCase);
    }

    private static void EnsureLayer(Transaction tr, Database db, string name, AcadColor color)
    {
        var layers = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
        if (layers.Has(name))
        {
            var existing = (LayerTableRecord)tr.GetObject(layers[name], OpenMode.ForWrite);
            existing.Color = color;
            return;
        }

        layers.UpgradeOpen();
        var record = new LayerTableRecord
        {
            Name = name,
            Color = color
        };
        layers.Add(record);
        tr.AddNewlyCreatedDBObject(record, true);
    }

    private static void EnsureApp(Transaction tr, Database db)
    {
        var apps = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
        if (apps.Has(TerrainService.AppName))
            return;
        apps.UpgradeOpen();
        var record = new RegAppTableRecord { Name = TerrainService.AppName };
        apps.Add(record);
        tr.AddNewlyCreatedDBObject(record, true);
    }

    private static string Clip(string text) => text.Length <= 255 ? text : text.Substring(0, 255);
}
