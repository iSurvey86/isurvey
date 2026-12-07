namespace iSurvey.Modules.CrossSection;

/// <summary>
/// Một hàng đầu bảng mặt cắt ngang.
/// Thứ tự trong danh sách: từ trên xuống (gần đường đất → đáy bảng).
/// </summary>
public sealed class CrossSectionBandRow
{
    public string Key { get; set; } = "";

    /// <summary>Nhãn cột trái (đầu bảng).</summary>
    public string Label { get; set; } = "";

    /// <summary>Loại nội dung: cao_do, le, so_hoa (hoa thị trong hàng), empty…</summary>
    public string Content { get; set; } = "";

    public string Layer { get; set; } = iSurveyLayers.TnChu;

    public string TextStyle { get; set; } = Profile.ProfileTextStyles.StyleName;

    /// <summary>Màu ACI (1–255). 256 = ByLayer.</summary>
    public int ColorAci { get; set; } = 256;

    public double TextHeight { get; set; } = 12;

    /// <summary>Cao hàng (đơn vị Model, cùng hệ offset mặt cắt).</summary>
    public double RowHeight { get; set; } = 50;

    public CrossSectionBandRow Clone() => new()
    {
        Key = Key,
        Label = Label,
        Content = Content,
        Layer = Layer,
        TextStyle = TextStyle,
        ColorAci = ColorAci,
        TextHeight = TextHeight,
        RowHeight = RowHeight
    };

    /// <summary>
    /// Mẫu mặc định TN tự nhiên: Cao độ 70; Khoảng cách lẻ 50 (chữ 12).
    /// Hoa thị vẽ riêng phía trên ô, không nằm trong bảng.
    /// </summary>
    public static IReadOnlyList<CrossSectionBandRow> DefaultRows { get; } =
    [
        new()
        {
            Key = "cao_do",
            Label = "Độ cao tự nhiên",
            Content = "cao_do",
            Layer = iSurveyLayers.TnChu,
            TextStyle = Profile.ProfileTextStyles.StyleName,
            ColorAci = 256,
            TextHeight = 12,
            RowHeight = 70
        },
        new()
        {
            Key = "le",
            Label = "Khoảng cách lẻ",
            Content = "le",
            Layer = iSurveyLayers.TnChu,
            TextStyle = Profile.ProfileTextStyles.StyleName,
            ColorAci = 256,
            TextHeight = 12,
            RowHeight = 50
        }
    ];

    public static List<CrossSectionBandRow> CreateDefaultList()
    {
        var list = new List<CrossSectionBandRow>(DefaultRows.Count);
        foreach (var row in DefaultRows)
            list.Add(row.Clone());
        return list;
    }

    public static double TotalHeight(IReadOnlyList<CrossSectionBandRow> rows)
    {
        var sum = 0.0;
        foreach (var row in rows)
            sum += Math.Max(1, row.RowHeight);
        return sum;
    }
}
