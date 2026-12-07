namespace iSurvey.Modules.CrossSection;

/// <summary>Một bộ mặt cắt ngang đã vẽ trên Model (theo tuyến).</summary>
public sealed class CrossSectionRecord
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string RouteId { get; set; } = "";

    public double InsertX { get; set; }

    public double InsertY { get; set; }

    public CrossSectionOptions Options { get; set; } = new();

    public List<string> EntityHandles { get; set; } = new();

    public int CutCount { get; set; }

    public string Summary()
    {
        var o = Options ?? new CrossSectionOptions();
        return "Bố trí " + o.GridColumns + "×" + o.GridRows
            + ". Tỷ lệ 1/" + o.VerticalScale + "; 1/" + o.HorizontalScale
            + ". MSS " + o.Datum.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            + ". " + CutCount + " lát.";
    }

    public static CrossSectionRecord FromDraw(
        string id,
        string name,
        string routeId,
        CrossSectionOptions options,
        double insertX,
        double insertY,
        List<string> handles,
        int cutCount)
    {
        var snap = CloneOptions(options);
        return new CrossSectionRecord
        {
            Id = id,
            Name = name,
            RouteId = routeId,
            InsertX = insertX,
            InsertY = insertY,
            Options = snap,
            EntityHandles = handles ?? new List<string>(),
            CutCount = cutCount
        };
    }

    public static CrossSectionOptions CloneOptions(CrossSectionOptions src)
    {
        // Normalize sau khi đã chép Rows — nếu Rows rỗng rồi Normalize trước sẽ gắn mặc định
        // rồi vòng Add phía sau nhân đôi đầu bảng mỗi lần SUATN.
        var rows = new List<CrossSectionBandRow>();
        foreach (var row in src.Rows ?? CrossSectionBandRow.CreateDefaultList())
            rows.Add(row.Clone());
        if (rows.Count == 0)
            rows = CrossSectionBandRow.CreateDefaultList();

        return CrossSectionSettingsStore.Normalize(new CrossSectionOptions
        {
            RouteId = src.RouteId,
            LeftWidthM = src.LeftWidthM,
            RightWidthM = src.RightWidthM,
            SampleStepM = src.SampleStepM,
            VerticalScale = src.VerticalScale,
            HorizontalScale = src.HorizontalScale,
            Datum = src.Datum,
            AutoDatum = false,
            GridColumns = src.GridColumns,
            GridRows = src.GridRows,
            FillByRow = src.FillByRow,
            CellGapX = src.CellGapX,
            CellGapY = src.CellGapY,
            TextHeight = src.TextHeight,
            MinGroundHeight = src.MinGroundHeight,
            LabelWidth = src.LabelWidth,
            DrawFlag = src.DrawFlag,
            FlagHeight = src.FlagHeight,
            FlagScale = src.FlagScale,
            Rows = rows
        });
    }
}
