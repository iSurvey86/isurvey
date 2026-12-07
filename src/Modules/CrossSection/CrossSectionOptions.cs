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

    /// <summary>Tỷ lệ đứng (phóng cao). Mặc định 100 → phóng đứng ×10 khi ngang 1000.</summary>
    public int VerticalScale { get; set; } = 100;

    public int HorizontalScale { get; set; } = 1000;

    /// <summary>Mức so sánh dùng chung cho lần vẽ. Luôn là số (không còn Auto trên UI).</summary>
    public double Datum { get; set; } = 0;

    /// <summary>Giữ tương thích JSON cũ; UI mới không dùng.</summary>
    public bool AutoDatum { get; set; }

    /// <summary>Số cột mỗi khối bố trí (kiểu Insert Table).</summary>
    public int GridColumns { get; set; } = 3;

    /// <summary>Số hàng mỗi khối bố trí.</summary>
    public int GridRows { get; set; } = 4;

    /// <summary>JSON cũ 1/2/4 — Normalize chuyển sang Columns/Rows rồi bỏ dùng.</summary>
    public int GridSize { get; set; }

    /// <summary>true = trái→phải hết hàng rồi xuống; false = trên→dưới hết cột rồi sang phải.</summary>
    public bool FillByRow { get; set; } = true;

    /// <summary>Đệm ngang giữa các ô (đã cộng vào stride).</summary>
    public double CellGapX { get; set; } = 50;

    /// <summary>Đệm đứng giữa các hàng.</summary>
    public double CellGapY { get; set; } = 40;

    public double TextHeight { get; set; } = 12;

    /// <summary>Chiều cao khung đất tối thiểu.</summary>
    public double MinGroundHeight { get; set; } = 40;

    /// <summary>Rộng cột nhãn đầu bảng (trái).</summary>
    public double LabelWidth { get; set; } = 120;

    /// <summary>Vẽ hoa thị / đầu cờ góc trên phải mỗi ô.</summary>
    public bool DrawFlag { get; set; } = true;

    /// <summary>Chiều cao đầu cờ (đơn vị Model).</summary>
    public double FlagHeight { get; set; } = 15;

    /// <summary>Hệ số phóng thêm đầu cờ (ADS «tỷ lệ đầu cờ»).</summary>
    public double FlagScale { get; set; } = 0.25;

    /// <summary>Hàng đầu bảng (trên → dưới = gần đất → đáy).</summary>
    public List<CrossSectionBandRow> Rows { get; set; } = CrossSectionBandRow.CreateDefaultList();
}
