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
    private string _horizontalScaleText = "100";
    private string _datumText = "";
    private bool _autoDatum = true;
    private int _gridSize = 2;
    private string _cellGapXText = "50";
    private string _cellGapYText = "40";
    private string _labelWidthText = "120";
    private string _hint = "";
    private CrossSectionBandRowVm? _selectedRow;
    private int _selectedRouteIndex;

    public DrawCrossSectionViewModel(IReadOnlyList<RouteRecord> routes, string? preferredRouteId, CrossSectionOptions saved)
    {
        Routes = routes.Where(r => r.Stations is { Count: > 0 }).ToList();
        if (Routes.Count == 0)
            Routes = routes.ToList();

        foreach (var r in Routes)
            RouteNames.Add(r.Name);

        CrossSectionSettingsStore.Normalize(saved);
        _leftWidthText = saved.LeftWidthM.ToString(CultureInfo.InvariantCulture);
        _rightWidthText = saved.RightWidthM.ToString(CultureInfo.InvariantCulture);
        _sampleStepText = saved.SampleStepM.ToString(CultureInfo.InvariantCulture);
        _verticalScaleText = saved.VerticalScale.ToString(CultureInfo.InvariantCulture);
        _horizontalScaleText = saved.HorizontalScale.ToString(CultureInfo.InvariantCulture);
        _autoDatum = saved.AutoDatum;
        _datumText = saved.AutoDatum || double.IsNaN(saved.Datum)
            ? ""
            : saved.Datum.ToString(CultureInfo.InvariantCulture);
        _gridSize = saved.GridSize is 1 or 2 or 4 ? saved.GridSize : 2;
        _cellGapXText = saved.CellGapX.ToString(CultureInfo.InvariantCulture);
        _cellGapYText = saved.CellGapY.ToString(CultureInfo.InvariantCulture);
        _labelWidthText = saved.LabelWidth.ToString(CultureInfo.InvariantCulture);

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
        {
            SelectedRouteIndex = Routes.IndexOf(pick);
        }

        UpdateHint();
    }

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
        set
        {
            if (!Set(ref _selectedRouteIndex, value))
                return;
            UpdateHint();
        }
    }

    public string LeftWidthText
    {
        get => _leftWidthText;
        set { if (Set(ref _leftWidthText, value)) UpdateHint(); }
    }

    public string RightWidthText
    {
        get => _rightWidthText;
        set { if (Set(ref _rightWidthText, value)) UpdateHint(); }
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

    public bool AutoDatum
    {
        get => _autoDatum;
        set
        {
            if (Set(ref _autoDatum, value))
                OnPropertyChanged(nameof(DatumEnabled));
        }
    }

    public bool DatumEnabled => !_autoDatum;

    public bool Grid1
    {
        get => _gridSize == 1;
        set { if (value) SetGrid(1); }
    }

    public bool Grid2
    {
        get => _gridSize == 2;
        set { if (value) SetGrid(2); }
    }

    public bool Grid4
    {
        get => _gridSize == 4;
        set { if (value) SetGrid(4); }
    }

    public string CellGapXText
    {
        get => _cellGapXText;
        set => Set(ref _cellGapXText, value);
    }

    public string CellGapYText
    {
        get => _cellGapYText;
        set => Set(ref _cellGapYText, value);
    }

    public string LabelWidthText
    {
        get => _labelWidthText;
        set => Set(ref _labelWidthText, value);
    }

    public string Hint
    {
        get => _hint;
        private set => Set(ref _hint, value);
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
            error = "Tỷ lệ H/V phải là số nguyên dương.";
            return false;
        }

        double datum = double.NaN;
        if (!AutoDatum)
        {
            if (!TryDouble(DatumText, out datum))
            {
                error = "Mức so sánh không hợp lệ.";
                return false;
            }
        }

        if (!TryDouble(CellGapXText, out var gapX) || gapX < 0
            || !TryDouble(CellGapYText, out var gapY) || gapY < 0)
        {
            error = "Đệm lưới không hợp lệ.";
            return false;
        }

        if (!TryDouble(LabelWidthText, out var labelW) || labelW < 40)
        {
            error = "Rộng đầu bảng phải ≥ 40.";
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
            AutoDatum = AutoDatum,
            Datum = AutoDatum ? double.NaN : datum,
            GridSize = _gridSize,
            CellGapX = gapX,
            CellGapY = gapY,
            TextHeight = 12,
            LabelWidth = labelW,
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

    private void SetGrid(int size)
    {
        _gridSize = size;
        OnPropertyChanged(nameof(Grid1));
        OnPropertyChanged(nameof(Grid2));
        OnPropertyChanged(nameof(Grid4));
        UpdateHint();
    }

    private void UpdateHint()
    {
        var n = 0;
        if (SelectedRouteIndex >= 0 && SelectedRouteIndex < Routes.Count)
            n = Routes[SelectedRouteIndex].Stations?.Count ?? 0;
        var perPage = _gridSize * _gridSize;
        var pages = n == 0 ? 0 : (int)Math.Ceiling(n / (double)perPage);
        Hint = n == 0
            ? "Tuyến chưa có cọc."
            : $"{n} cọc → lưới {_gridSize}×{_gridSize} ({perPage}/trang), khoảng {pages} trang trên Model.";
    }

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
