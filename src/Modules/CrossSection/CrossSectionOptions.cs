namespace iSurvey.Modules.CrossSection;

/// <summary>Thiết lập vẽ mặt cắt ngang tự nhiên trên Model.</summary>
public sealed class CrossSectionOptions
{
    public string RouteId { get; set; } = "";

    /// <summary>Bề rộng bên trái tim (m, nhìn theo hướng lý trình tăng).</summary>
    public double LeftWidthM { get; set; } = 25;

    /// <summary>Bề rộng bên phải tim (m).</summary>
    public double RightWidthM { get; set; } = 25;

    /// <summary>Bước lấy mẫu trên lát (m).</summary>
    public double SampleStepM { get; set; } = 1;

    public int VerticalScale { get; set; } = 100;

    public int HorizontalScale { get; set; } = 100;

    /// <summary>Mức so sánh chung; NaN = tự gợi ý theo từng lát.</summary>
    public double Datum { get; set; } = double.NaN;

    public bool AutoDatum { get; set; } = true;

    /// <summary>1 = 1×1, 2 = 2×2, 4 = 4×4.</summary>
    public int GridSize { get; set; } = 2;

    /// <summary>Đệm ngang giữa các ô lưới (đơn vị Model = mét offset).</summary>
    public double CellGapX { get; set; } = 50;

    /// <summary>Đệm đứng giữa các hàng lưới.</summary>
    public double CellGapY { get; set; } = 40;

    public double TextHeight { get; set; } = 12;

    /// <summary>Chiều cao khung đất tối thiểu (m phóng theo phong).</summary>
    public double MinGroundHeight { get; set; } = 40;

    /// <summary>Rộng cột nhãn đầu bảng (trái).</summary>
    public double LabelWidth { get; set; } = 120;

    /// <summary>Hàng đầu bảng (trên → dưới = gần đất → đáy).</summary>
    public List<CrossSectionBandRow> Rows { get; set; } = CrossSectionBandRow.CreateDefaultList();
}
