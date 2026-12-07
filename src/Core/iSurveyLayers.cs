namespace iSurvey;

/// <summary>Tên layer do iSurvey tạo. Luôn bắt đầu bằng iSurvey_.</summary>
public static class iSurveyLayers
{
    public const string Prefix = "iSurvey_";

    public const string DiemDo = Prefix + "DiemDo";
    public const string DiemDoTen = DiemDo + "_Ten";
    public const string DiemDoCaoDo = DiemDo + "_CaoDo";
    public const string SoThuTu = Prefix + "STT";
    public const string RanhGioiManh = Prefix + "RanhGioiManh";
    public const string MoHinh = Prefix + "MoHinh";

    public const string TdDat = Prefix + "TD_Dat";
    public const string TdBang = Prefix + "TD_Bang";
    public const string TdChu = Prefix + "TD_Chu";
    public const string TdLuoi = Prefix + "TD_Luoi";

    public const string TnDat = Prefix + "TN_Dat";
    public const string TnBang = Prefix + "TN_Bang";
    public const string TnChu = Prefix + "TN_Chu";
    public const string TnLuoi = Prefix + "TN_Luoi";
}
