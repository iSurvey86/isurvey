using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using iSurvey.Modules.Terrain;
using iSurvey.Modules.Tuyen;

namespace iSurvey.Modules.CrossSection;

/// <summary>Lấy mẫu Z trên lát vuông góc tim tại từng cọc.</summary>
internal static class CrossSectionSampleService
{
    public sealed class GroundSample
    {
        public double Offset { get; init; }

        public double X { get; init; }

        public double Y { get; init; }

        public double Z { get; init; }

        public bool HasZ { get; init; }
    }

    public sealed class SectionCut
    {
        public StationRecord Station { get; init; } = new();

        public double Chainage { get; init; }

        public double StationX { get; init; }

        public double StationY { get; init; }

        /// <summary>Vector đơn vị hướng lý trình tăng (phẳng) — dùng hoa thị.</summary>
        public double TangentX { get; init; }

        public double TangentY { get; init; }

        /// <summary>Vector đơn vị vuông góc (trái tim).</summary>
        public double PerpX { get; init; }

        public double PerpY { get; init; }

        public List<GroundSample> Samples { get; init; } = new();
    }

    public static List<SectionCut> Collect(
        Document doc,
        RouteRecord route,
        CrossSectionOptions options,
        TerrainRecord? terrain)
    {
        var stations = route.Stations?
            .OrderBy(s => s.Chainage)
            .ToList() ?? new List<StationRecord>();
        if (stations.Count == 0)
            return new List<SectionCut>();

        TinElevationIndex? elevIndex = null;
        if (terrain is not null)
        {
            var tin = TerrainService.LoadTinTriangles(doc, terrain);
            if (tin.Count > 0)
                elevIndex = TinElevationIndex.Build(tin);
        }

        var left = Math.Max(1, options.LeftWidthM);
        var right = Math.Max(1, options.RightWidthM);
        var step = Math.Max(0.1, options.SampleStepM);
        var cuts = new List<SectionCut>(stations.Count);

        using (var tr = doc.TransactionManager.StartTransaction())
        {
            TryOpenCurve(tr, doc.Database, route.PolylineHandle, out var curve);
            var length = 0.0;
            if (curve is not null)
            {
                try
                {
                    length = curve.GetDistanceAtParameter(curve.EndParam)
                        - curve.GetDistanceAtParameter(curve.StartParam);
                }
                catch
                {
                    length = 0;
                }
            }

            foreach (var st in stations)
            {
                var samples = new List<GroundSample>();
                Vector2d perp;
                Point3d at;

                if (curve is not null && length > 1e-6
                    && TryPointAndPerp(curve, route, st.Chainage, length, out at, out perp))
                {
                    // ok
                }
                else
                {
                    at = new Point3d(st.X, st.Y, st.HasZ ? st.Z : 0);
                    perp = EstimatePerpFromNeighbors(stations, st);
                }

                for (var off = -left; off <= right + 1e-9; off += step)
                {
                    var o = Math.Round(off, 4);
                    if (o > right)
                        o = right;
                    var x = at.X + perp.X * o;
                    var y = at.Y + perp.Y * o;
                    var z = 0.0;
                    var hasZ = elevIndex is not null
                        && TerrainService.TryQuery(elevIndex, x, y, out z);
                    if (!hasZ && Math.Abs(o) < 1e-6 && st.HasZ)
                    {
                        z = st.Z;
                        hasZ = true;
                    }

                    samples.Add(new GroundSample
                    {
                        Offset = o,
                        X = x,
                        Y = y,
                        Z = hasZ ? z : 0,
                        HasZ = hasZ
                    });
                    if (Math.Abs(o - right) < 1e-9)
                        break;
                }

                // Đảm bảo có điểm đúng mép phải nếu bước không chia hết.
                if (samples.Count == 0 || Math.Abs(samples[^1].Offset - right) > 1e-6)
                {
                    var x = at.X + perp.X * right;
                    var y = at.Y + perp.Y * right;
                    var z = 0.0;
                    var hasZ = elevIndex is not null
                        && TerrainService.TryQuery(elevIndex, x, y, out z);
                    samples.Add(new GroundSample
                    {
                        Offset = right,
                        X = x,
                        Y = y,
                        Z = hasZ ? z : 0,
                        HasZ = hasZ
                    });
                }

                var tangent = new Vector2d(perp.Y, -perp.X); // ngược phép quay 90° CCW của perp
                if (tangent.Length > 1e-9)
                    tangent = tangent.GetNormal();
                else
                    tangent = new Vector2d(1, 0);

                cuts.Add(new SectionCut
                {
                    Station = st,
                    Chainage = st.Chainage,
                    StationX = at.X,
                    StationY = at.Y,
                    TangentX = tangent.X,
                    TangentY = tangent.Y,
                    PerpX = perp.X,
                    PerpY = perp.Y,
                    Samples = samples
                });
            }

            tr.Commit();
        }

        return cuts;
    }

    private static bool TryPointAndPerp(
        Curve curve,
        RouteRecord route,
        double chainage,
        double length,
        out Point3d point,
        out Vector2d perp)
    {
        point = Point3d.Origin;
        perp = new Vector2d(0, 1);
        try
        {
            var distance = chainage - route.StartChainage;
            var along = route.Reversed ? length - distance : distance;
            along = Math.Max(0, Math.Min(length, along));
            point = curve.GetPointAtDist(along);
            var param = curve.GetParameterAtDistance(along);
            var tangent = curve.GetFirstDerivative(param);
            var flat = new Vector2d(tangent.X, tangent.Y);
            if (flat.Length <= 1e-9)
                flat = new Vector2d(1, 0);
            else
                flat = flat.GetNormal();
            // Trái = quay 90° CCW so với hướng lý trình tăng.
            if (route.Reversed)
                flat = new Vector2d(-flat.X, -flat.Y);
            perp = new Vector2d(-flat.Y, flat.X);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static Vector2d EstimatePerpFromNeighbors(List<StationRecord> stations, StationRecord st)
    {
        StationRecord? prev = null;
        StationRecord? next = null;
        foreach (var s in stations)
        {
            if (s.Chainage < st.Chainage - 1e-6)
                prev = s;
            else if (s.Chainage > st.Chainage + 1e-6)
            {
                next = s;
                break;
            }
        }

        var dx = 1.0;
        var dy = 0.0;
        if (prev is not null && next is not null)
        {
            dx = next.X - prev.X;
            dy = next.Y - prev.Y;
        }
        else if (prev is not null)
        {
            dx = st.X - prev.X;
            dy = st.Y - prev.Y;
        }
        else if (next is not null)
        {
            dx = next.X - st.X;
            dy = next.Y - st.Y;
        }

        var flat = new Vector2d(dx, dy);
        if (flat.Length <= 1e-9)
            flat = new Vector2d(1, 0);
        else
            flat = flat.GetNormal();
        return new Vector2d(-flat.Y, flat.X);
    }

    private static bool TryOpenCurve(Transaction tr, Database db, string handleText, out Curve? curve)
    {
        curve = null;
        if (string.IsNullOrWhiteSpace(handleText))
            return false;
        try
        {
            var handle = new Handle(Convert.ToInt64(handleText, 16));
            if (!db.TryGetObjectId(handle, out var id) || id.IsNull)
                return false;
            if (tr.GetObject(id, OpenMode.ForRead) is not Curve c || c.IsErased)
                return false;
            curve = c;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
