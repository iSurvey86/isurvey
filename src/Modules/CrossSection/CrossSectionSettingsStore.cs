using System.Text.Json;
using System.Text.Json.Serialization;

namespace iSurvey.Modules.CrossSection;

/// <summary>Lưu thiết lập VEMCN tại %LocalAppData%\iSurvey\cross-section-settings.json.</summary>
public static class CrossSectionSettingsStore
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = null,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    public static string FilePath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "iSurvey",
            "cross-section-settings.json");

    public static CrossSectionOptions Load()
    {
        try
        {
            var path = FilePath;
            if (!File.Exists(path))
                return Normalize(new CrossSectionOptions());
            var text = File.ReadAllText(path);
            var opts = JsonSerializer.Deserialize<CrossSectionOptions>(text, Json);
            return Normalize(opts ?? new CrossSectionOptions());
        }
        catch
        {
            return Normalize(new CrossSectionOptions());
        }
    }

    public static void Save(CrossSectionOptions options)
    {
        var dir = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(Normalize(options), Json));
    }

    public static CrossSectionOptions Normalize(CrossSectionOptions options)
    {
        if (double.IsNaN(options.LeftWidthM) || double.IsInfinity(options.LeftWidthM) || options.LeftWidthM < 1)
            options.LeftWidthM = 25;
        if (double.IsNaN(options.RightWidthM) || double.IsInfinity(options.RightWidthM) || options.RightWidthM < 1)
            options.RightWidthM = 25;
        if (double.IsNaN(options.SampleStepM) || double.IsInfinity(options.SampleStepM) || options.SampleStepM < 0.1)
            options.SampleStepM = 1;
        if (options.VerticalScale <= 0)
            options.VerticalScale = 100;
        if (options.HorizontalScale <= 0)
            options.HorizontalScale = 1000;

        // Migrate lưới vuông cũ → cột×hàng.
        if (options.GridColumns < 1 || options.GridRows < 1)
        {
            if (options.GridSize is 1 or 2 or 4)
            {
                options.GridColumns = options.GridSize;
                options.GridRows = options.GridSize;
            }
            else
            {
                options.GridColumns = 3;
                options.GridRows = 4;
            }
        }

        if (options.GridColumns < 1)
            options.GridColumns = 3;
        if (options.GridColumns > 20)
            options.GridColumns = 20;
        if (options.GridRows < 1)
            options.GridRows = 4;
        if (options.GridRows > 20)
            options.GridRows = 20;
        options.GridSize = 0;

        if (double.IsNaN(options.CellGapX) || double.IsInfinity(options.CellGapX) || options.CellGapX < 0)
            options.CellGapX = 50;
        if (double.IsNaN(options.CellGapY) || double.IsInfinity(options.CellGapY) || options.CellGapY < 0)
            options.CellGapY = 40;
        if (double.IsNaN(options.TextHeight) || double.IsInfinity(options.TextHeight) || options.TextHeight <= 0)
            options.TextHeight = 12;
        if (double.IsNaN(options.MinGroundHeight) || double.IsInfinity(options.MinGroundHeight) || options.MinGroundHeight < 10)
            options.MinGroundHeight = 40;
        if (double.IsNaN(options.LabelWidth) || double.IsInfinity(options.LabelWidth) || options.LabelWidth < 40)
            options.LabelWidth = 120;

        // UI mới: luôn một số MSS; AutoDatum cũ → 0.
        if (options.AutoDatum || double.IsNaN(options.Datum) || double.IsInfinity(options.Datum))
            options.Datum = 0;
        options.AutoDatum = false;

        if (double.IsNaN(options.FlagHeight) || double.IsInfinity(options.FlagHeight) || options.FlagHeight < 1)
            options.FlagHeight = 15;
        if (double.IsNaN(options.FlagScale) || double.IsInfinity(options.FlagScale) || options.FlagScale <= 0)
            options.FlagScale = 0.25;

        if (options.Rows is null || options.Rows.Count == 0)
            options.Rows = CrossSectionBandRow.CreateDefaultList();
        else
        {
            // Gỡ hàng trùng liên tiếp (lỗi CloneOptions cũ từng nhân đôi mỗi lần cập nhật).
            var cleaned = new List<CrossSectionBandRow>();
            foreach (var row in options.Rows)
            {
                if (string.IsNullOrWhiteSpace(row.Key))
                    row.Key = Guid.NewGuid().ToString("N")[..8];
                if (string.IsNullOrWhiteSpace(row.Content))
                    row.Content = "empty";
                if (string.IsNullOrWhiteSpace(row.Layer))
                    row.Layer = iSurveyLayers.TnChu;
                if (string.IsNullOrWhiteSpace(row.TextStyle))
                    row.TextStyle = Profile.ProfileTextStyles.StyleName;
                if (double.IsNaN(row.TextHeight) || row.TextHeight <= 0)
                    row.TextHeight = 12;
                if (double.IsNaN(row.RowHeight) || row.RowHeight < 1)
                    row.RowHeight = 50;
                if (row.ColorAci is < 1 or > 256)
                    row.ColorAci = 256;

                if (cleaned.Count > 0)
                {
                    var prev = cleaned[^1];
                    if (string.Equals(prev.Content, row.Content, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(prev.Label, row.Label, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                cleaned.Add(row);
            }

            // Nếu vẫn lặp theo chu kỳ cao_do/le (×N), giữ một chu kỳ đầu.
            cleaned = CollapseRepeatedBandCycle(cleaned);
            options.Rows = cleaned.Count > 0 ? cleaned : CrossSectionBandRow.CreateDefaultList();
        }

        return options;
    }

    /// <summary>Thu gọn [A,B,A,B,A,B] → [A,B] khi chu kỳ lặp đều.</summary>
    private static List<CrossSectionBandRow> CollapseRepeatedBandCycle(List<CrossSectionBandRow> rows)
    {
        if (rows.Count < 4)
            return rows;
        for (var cycle = 1; cycle <= rows.Count / 2; cycle++)
        {
            if (rows.Count % cycle != 0)
                continue;
            var blocks = rows.Count / cycle;
            if (blocks < 2)
                continue;
            var ok = true;
            for (var b = 1; b < blocks && ok; b++)
            {
                for (var i = 0; i < cycle; i++)
                {
                    var a = rows[i];
                    var c = rows[b * cycle + i];
                    if (!string.Equals(a.Content, c.Content, StringComparison.OrdinalIgnoreCase)
                        || !string.Equals(a.Label, c.Label, StringComparison.OrdinalIgnoreCase))
                    {
                        ok = false;
                        break;
                    }
                }
            }

            if (ok)
                return rows.GetRange(0, cycle);
        }

        return rows;
    }
}
