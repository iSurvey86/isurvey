namespace iSurvey.Modules.Tuyen;

/// <summary>Cách chạy lệnh XOACOC: hỏi người dùng, chỉ chọn cọc, hoặc xóa hết cọc của tuyến.</summary>
public enum StationRemoveMode
{
    Ask,
    Pick,
    ClearAll
}

/// <summary>Bảng Khảo sát ghi tuyến và chế độ đang chọn trước khi gửi lệnh.</summary>
public static class RouteContext
{
    public static string? RouteId { get; set; }

    public static StationRemoveMode RemoveMode { get; set; } = StationRemoveMode.Ask;

    public static string? TakeRoute()
    {
        var id = RouteId;
        RouteId = null;
        return id;
    }

    public static StationRemoveMode TakeRemoveMode()
    {
        var mode = RemoveMode;
        RemoveMode = StationRemoveMode.Ask;
        return mode;
    }
}
