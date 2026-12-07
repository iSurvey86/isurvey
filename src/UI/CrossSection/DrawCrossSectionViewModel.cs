using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using iSurvey.Modules.CrossSection;
using iSurvey.Modules.Tuyen;

namespace iSurvey.UI.CrossSection;

public sealed class CrossSectionBandRowVm : INotifyPropertyChanged
{
    private string _label = "";
    private string _content = "";
    private string _layer = iSurveyLayers.TnChu;
    private string _textStyle = Modules.Profile.ProfileTextStyles.StyleName;
    private int _colorAci = 256;
    private double _textHeight = 12;
    private double _rowHeight = 50;
    private string _key = "";
    private int _stt = 1;

    public int Stt
    {
        get => _stt;
        set => Set(ref _stt, value);
    }

    public string Key
    {
        get => _key;
        set => Set(ref _key, value ?? "");
    }

    public string Label
    {
        get => _label;
        set => Set(ref _label, value ?? "");
    }

    public string Content
    {
        get => _content;
        set => Set(ref _content, value ?? "");
    }

    public string Layer
    {
        get => _layer;
        set => Set(ref _layer, value ?? iSurveyLayers.TnChu);
    }

    public string TextStyle
    {
        get => _textStyle;
        set => Set(ref _textStyle, value ?? "");
    }

    public int ColorAci
    {
        get => _colorAci;
        set => Set(ref _colorAci, value);
    }

    public double TextHeight
    {
        get => _textHeight;
        set => Set(ref _textHeight, value);
    }

    public double RowHeight
    {
        get => _rowHeight;
        set => Set(ref _rowHeight, value);
    }

    public static CrossSectionBandRowVm FromModel(CrossSectionBandRow row) => new()
    {
        Key = row.Key,
        Label = row.Label,
        Content = row.Content,
        Layer = row.Layer,
        TextStyle = string.IsNullOrWhiteSpace(row.TextStyle)
            ? Modules.Profile.ProfileTextStyles.StyleName
            : row.TextStyle,
        ColorAci = row.ColorAci,
        TextHeight = row.TextHeight,
        RowHeight = row.RowHeight
    };

    public CrossSectionBandRow ToModel() => new()
    {
        Key = string.IsNullOrWhiteSpace(Key) ? Guid.NewGuid().ToString("N")[..8] : Key,
        Label = Label,
        Content = string.IsNullOrWhiteSpace(Content) ? "empty" : Content,
        Layer = string.IsNullOrWhiteSpace(Layer) ? iSurveyLayers.TnChu : Layer,
        TextStyle = string.IsNullOrWhiteSpace(TextStyle)
            ? Modules.Profile.ProfileTextStyles.StyleName
            : TextStyle,
        ColorAci = ColorAci,
        TextHeight = TextHeight,
        RowHeight = RowHeight
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value))
            return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }
}

public sealed class DrawCrossSectionViewModel : INotifyPropertyChanged
{
    private string _leftWidthText = "25";
    private string _rightWidthText = "25";
    private string _sampleStepText = "1";
    private string _verticalScaleText = "100";
    private string _horizontalScaleText = "1000";
    private string _datumText = "0";
    private string _gridColumnsText = "3";
    private string _gridRowsText = "4";
    private string _cellGapXText = "50";
    private string _cellGapYText = "40";
    private string _labelWidthText = "120";
    private string _textHeightText = "12";
    private string _minGroundHeightText = "40";
    private string _flagHeightText = "15";
    private string _flagScaleText = "0.25";
    private bool _drawFlag = true;
    private bool _fillByRow = true;
    private bool _relocate;
    private string _optionsSummary = "";
    private CrossSectionBandRowVm? _selectedRow;
    private int _selectedRouteIndex;

    public DrawCrossSectionViewModel(
        IReadOnlyList<RouteRecord> routes,
        string? preferredRouteId,
        CrossSectionOptions saved,
        CrossSectionDialogMode mode = CrossSectionDialogMode.Draw)
    {
        Mode = mode;
        Routes = routes.Where(r => r.Stations is { Count: > 0 }).ToList();
        if (Routes.Count == 0)
            Routes = routes.ToList();

        foreach (var r in Routes)
            RouteNames.Add(r.Name);

        CrossSectionSettingsStore.Normalize(saved);
        _leftWidthText = F(saved.LeftWidthM);
        _rightWidthText = F(saved.RightWidthM);
        _sampleStepText = F(saved.SampleStepM);
        _verticalScaleText = saved.VerticalScale.ToString(CultureInfo.InvariantCulture);
        _horizontalScaleText = saved.HorizontalScale.ToString(CultureInfo.InvariantCulture);
        _datumText = F(saved.Datum);
        _gridColumnsText = saved.GridColumns.ToString(CultureInfo.InvariantCulture);
        _gridRowsText = saved.GridRows.ToString(CultureInfo.InvariantCulture);
        _cellGapXText = F(saved.CellGapX);
        _cellGapYText = F(saved.CellGapY);
        _labelWidthText = F(saved.LabelWidth);
        _textHeightText = F(saved.TextHeight);
        _minGroundHeightText = F(saved.MinGroundHeight);
        _drawFlag = saved.DrawFlag;
        _flagHeightText = F(saved.FlagHeight);
        _flagScaleText = F(saved.FlagScale);
        _fillByRow = saved.FillByRow;

        LoadRows(saved.Rows);
        Rows.CollectionChanged += Rows_CollectionChanged;

        var prefer = preferredRouteId;
        RouteRecord? pick = null;
        if (!string.IsNullOrWhiteSpace(prefer))
            pick = Routes.FirstOrDefault(r => string.Equals(r.Id, prefer, StringComparison.OrdinalIgnoreCase));
        if (pick is null && !string.IsNullOrWhiteSpace(saved.RouteId))
            pick = Routes.FirstOrDefault(r => string.Equals(r.Id, saved.RouteId, StringComparison.OrdinalIgnoreCase));
        pick ??= Routes.FirstOrDefault();
        if (pick is not null)
            SelectedRouteIndex = Routes.IndexOf(pick);

        UpdateOptionsSummary();
    }

    public CrossSectionDialogMode Mode { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public List<RouteRecord> Routes { get; }

    public ObservableCollection<string> RouteNames { get; } = new();

    public ObservableCollection<CrossSectionBandRowVm> Rows { get; } = new();

    public CrossSectionBandRowVm? SelectedRow
    {
        get => _selectedRow;
        set => Set(ref _selectedRow, value);
    }

    public int SelectedRouteIndex
    {
        get => _selectedRouteIndex;
        set => Set(ref _selectedRouteIndex, value);
    }

    public string LeftWidthText
    {
        get => _leftWidthText;
        set => Set(ref _leftWidthText, value);
    }

    public string RightWidthText
    {
        get => _rightWidthText;
        set => Set(ref _rightWidthText, value);
    }

    public string SampleStepText
    {
        get => _sampleStepText;
        set => Set(ref _sampleStepText, value);
    }

    public string VerticalScaleText
    {
        get => _verticalScaleText;
        set => Set(ref _verticalScaleText, value);
    }

    public string HorizontalScaleText
    {
        get => _horizontalScaleText;
        set => Set(ref _horizontalScaleText, value);
    }

    public string DatumText
    {
        get => _datumText;
        set => Set(ref _datumText, value);
    }

    public string GridColumnsText
    {
        get => _gridColumnsText;
        set => Set(ref _gridColumnsText, value);
    }

    public string GridRowsText
    {
        get => _gridRowsText;
        set => Set(ref _gridRowsText, value);
    }

    public bool Relocate
    {
        get => _relocate;
        set => Set(ref _relocate, value);
    }

    public string CellGapXText
    {
        get => _cellGapXText;
        set { if (Set(ref _cellGapXText, value)) UpdateOptionsSummary(); }
    }

    public string CellGapYText
    {
        get => _cellGapYText;
        set { if (Set(ref _cellGapYText, value)) UpdateOptionsSummary(); }
    }

    public string LabelWidthText
    {
        get => _labelWidthText;
        set { if (Set(ref _labelWidthText, value)) UpdateOptionsSummary(); }
    }

    public string TextHeightText
    {
        get => _textHeightText;
        set { if (Set(ref _textHeightText, value)) UpdateOptionsSummary(); }
    }

    public string MinGroundHeightText
    {
        get => _minGroundHeightText;
        set => Set(ref _minGroundHeightText, value);
    }

    public bool DrawFlag
    {
        get => _drawFlag;
        set
        {
            if (Set(ref _drawFlag, value))
                UpdateOptionsSummary();
        }
    }

    public string FlagHeightText
    {
        get => _flagHeightText;
        set { if (Set(ref _flagHeightText, value)) UpdateOptionsSummary(); }
    }

    public string FlagScaleText
    {
        get => _flagScaleText;
        set { if (Set(ref _flagScaleText, value)) UpdateOptionsSummary(); }
    }

    public bool FillByRow
    {
        get => _fillByRow;
        set
        {
            if (Set(ref _fillByRow, value))
            {
                OnPropertyChanged(nameof(FillByColumn));
                UpdateOptionsSummary();
            }
        }
    }

    public bool FillByColumn
    {
        get => !_fillByRow;
        set => FillByRow = !value;
    }

    public string OptionsSummary
    {
        get => _optionsSummary;
        private set => Set(ref _optionsSummary, value);
    }

    public void AddRow()
    {
        var row = new CrossSectionBandRowVm
        {
            Key = Guid.NewGuid().ToString("N")[..8],
            Label = "Hàng mới",
            Content = "empty",
            Layer = iSurveyLayers.TnChu,
            TextHeight = 12,
            RowHeight = 50,
            ColorAci = 256
        };
        Rows.Add(row);
        Renumber();
        SelectedRow = row;
    }

    public void RemoveSelectedRow()
    {
        if (SelectedRow is null)
            return;
        var idx = Rows.IndexOf(SelectedRow);
        Rows.Remove(SelectedRow);
        Renumber();
        if (Rows.Count == 0)
            SelectedRow = null;
        else
            SelectedRow = Rows[Math.Min(idx, Rows.Count - 1)];
    }

    public bool TryBuildOptions(out CrossSectionOptions options, out string error)
    {
        options = new CrossSectionOptions();
        error = "";
        if (Routes.Count == 0)
        {
            error = "Không có tuyến có cọc.";
            return false;
        }

        if (SelectedRouteIndex < 0 || SelectedRouteIndex >= Routes.Count)
        {
            error = "Chọn tuyến.";
            return false;
        }

        if (!TryDouble(LeftWidthText, out var left) || left < 1)
        {
            error = "Bề rộng trái phải ≥ 1 m.";
            return false;
        }

        if (!TryDouble(RightWidthText, out var right) || right < 1)
        {
            error = "Bề rộng phải phải ≥ 1 m.";
            return false;
        }

        if (!TryDouble(SampleStepText, out var step) || step < 0.1)
        {
            error = "Bước lấy mẫu phải ≥ 0.1 m.";
            return false;
        }

        if (!TryInt(VerticalScaleText, out var vs) || vs <= 0
            || !TryInt(HorizontalScaleText, out var hs) || hs <= 0)
        {
            error = "Tỷ lệ đứng/ngang phải là số nguyên dương.";
            return false;
        }

        if (!TryDouble(DatumText, out var datum))
        {
            error = "Mức so sánh không hợp lệ.";
            return false;
        }

        if (!TryInt(GridColumnsText, out var cols) || cols < 1 || cols > 20)
        {
            error = "Số cột phải từ 1 đến 20.";
            return false;
        }

        if (!TryInt(GridRowsText, out var gridRows) || gridRows < 1 || gridRows > 20)
        {
            error = "Số hàng phải từ 1 đến 20.";
            return false;
        }

        if (!TryDouble(CellGapXText, out var gapX) || gapX < 0
            || !TryDouble(CellGapYText, out var gapY) || gapY < 0)
        {
            error = "Cách cột/hàng không hợp lệ.";
            return false;
        }

        if (!TryDouble(LabelWidthText, out var labelW) || labelW < 40)
        {
            error = "Rộng đầu bảng phải ≥ 40.";
            return false;
        }

        if (!TryDouble(TextHeightText, out var textH) || textH <= 0)
        {
            error = "Cao chữ chung phải > 0.";
            return false;
        }

        if (!TryDouble(MinGroundHeightText, out var minGround) || minGround < 10)
        {
            error = "Cao đất tối thiểu phải ≥ 10.";
            return false;
        }

        if (!TryDouble(FlagHeightText, out var flagH) || flagH < 1)
        {
            error = "Chiều cao đầu cờ phải ≥ 1.";
            return false;
        }

        if (!TryDouble(FlagScaleText, out var flagScale) || flagScale <= 0)
        {
            error = "Tỷ lệ đầu cờ phải > 0.";
            return false;
        }

        if (Rows.Count == 0)
        {
            error = "Cần ít nhất một hàng đầu bảng.";
            return false;
        }

        var bandRows = new List<CrossSectionBandRow>();
        foreach (var vm in Rows)
            bandRows.Add(vm.ToModel());

        options = CrossSectionSettingsStore.Normalize(new CrossSectionOptions
        {
            RouteId = Routes[SelectedRouteIndex].Id,
            LeftWidthM = left,
            RightWidthM = right,
            SampleStepM = step,
            VerticalScale = vs,
            HorizontalScale = hs,
            AutoDatum = false,
            Datum = datum,
            GridColumns = cols,
            GridRows = gridRows,
            FillByRow = FillByRow,
            CellGapX = gapX,
            CellGapY = gapY,
            TextHeight = textH,
            MinGroundHeight = minGround,
            LabelWidth = labelW,
            DrawFlag = DrawFlag,
            FlagHeight = flagH,
            FlagScale = flagScale,
            Rows = bandRows
        });
        return true;
    }

    private void LoadRows(IReadOnlyList<CrossSectionBandRow>? source)
    {
        Rows.Clear();
        var list = source is { Count: > 0 } ? source : CrossSectionBandRow.CreateDefaultList();
        foreach (var row in list)
            Rows.Add(CrossSectionBandRowVm.FromModel(row));
        Renumber();
        SelectedRow = Rows.FirstOrDefault();
    }

    private void Rows_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Renumber();

    private void Renumber()
    {
        for (var i = 0; i < Rows.Count; i++)
            Rows[i].Stt = i + 1;
    }

    private void UpdateOptionsSummary()
    {
        var flag = DrawFlag ? "Đầu cờ " + FlagHeightText : "Không đầu cờ";
        var dir = FillByRow ? "theo hàng" : "theo cột";
        OptionsSummary = flag
            + " · Cách " + CellGapXText + "×" + CellGapYText
            + " · chữ " + TextHeightText
            + " · nhãn " + LabelWidthText
            + " · " + dir;
    }

    private static string F(double value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);

    private static bool TryDouble(string? text, out double value) =>
        double.TryParse((text ?? "").Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private static bool TryInt(string? text, out int value) =>
        int.TryParse((text ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
