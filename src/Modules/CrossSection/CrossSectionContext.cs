namespace iSurvey.Modules.CrossSection;

/// <summary>Bảng Khảo sát ghi bản TN đang chọn trước khi gửi lệnh.</summary>
public static class CrossSectionContext
{
    public static string? CrossSectionId { get; set; }

    public static string? TakeCrossSection()
    {
        var id = CrossSectionId;
        CrossSectionId = null;
        return id;
    }
}
