namespace iSurvey.Modules.Profile;

/// <summary>Bảng Khảo sát ghi mặt cắt đang chọn trước khi gửi lệnh.</summary>
public static class ProfileContext
{
    public static string? ProfileId { get; set; }

    public static string? TakeProfile()
    {
        var id = ProfileId;
        ProfileId = null;
        return id;
    }
}
