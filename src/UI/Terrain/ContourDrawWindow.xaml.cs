using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using iSurvey.Modules.Terrain;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;
using MediaColor = System.Windows.Media.Color;
using WpfBrush = System.Windows.Media.SolidColorBrush;
using WpfComboBox = System.Windows.Controls.ComboBox;
using WpfComboBoxItem = System.Windows.Controls.ComboBoxItem;

namespace iSurvey.UI.Terrain;

public partial class ContourDrawWindow : Window
{
    // Màu mặc định kiểu bản đồ địa hình: con nhạt, cái đậm hơn (nâu).
    private MediaColor _minorColor = MediaColor.FromRgb(0xC4, 0x7A, 0x2A);
    private MediaColor _majorColor = MediaColor.FromRgb(0x8B, 0x45, 0x13);

    // Giá trị = 1/100 mm (chuẩn LineWeight AutoCAD).
    private static readonly short[] WeightChoices =
    [
        0, 5, 9, 13, 15, 18, 20, 25, 30, 35, 40, 50, 53, 60, 70, 80, 90, 100, 106, 120, 140, 158, 200, 211
    ];

    public ContourDrawWindow(string modelName, int triangleCount, double? suggestInterval = null)
    {
        InitializeComponent();
        ApplySwatch(MinorColorBtn, _minorColor);
        ApplySwatch(MajorColorBtn, _majorColor);
        FillWeights(MinorWeightBox, 18);
        FillWeights(MajorWeightBox, 35);
        if (suggestInterval is > 0)
            IntervalBox.Text = suggestInterval.Value.ToString("0.###", CultureInfo.CurrentCulture);
    }

    public ContourDrawOptions? Options { get; private set; }

    public static ContourDrawOptions? Prompt(string modelName, int triangleCount, double? suggestInterval = null)
    {
        var window = new ContourDrawWindow(modelName, triangleCount, suggestInterval);
        AcadApp.ShowModalWindow(window);
        return window.Options;
    }

    private void MinorColor_Click(object sender, RoutedEventArgs e)
    {
        if (!TryPickColor(ref _minorColor))
            return;
        ApplySwatch(MinorColorBtn, _minorColor);
    }

    private void MajorColor_Click(object sender, RoutedEventArgs e)
    {
        if (!TryPickColor(ref _majorColor))
            return;
        ApplySwatch(MajorColorBtn, _majorColor);
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (!TryParsePositive(IntervalBox.Text, out var interval))
        {
            System.Windows.MessageBox.Show(this, "Bước đồng mức con phải là số > 0.", "iSurvey");
            return;
        }

        if (!int.TryParse(MajorBox.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var major)
            || major < 1)
        {
            System.Windows.MessageBox.Show(this, "Bội số đường cái phải là số nguyên ≥ 1.", "iSurvey");
            return;
        }

        Options = new ContourDrawOptions
        {
            MinorInterval = interval,
            MajorEvery = major,
            Smooth = SmoothBox.IsChecked == true,
            ReplaceExisting = ReplaceBox.IsChecked == true,
            MinorColorR = _minorColor.R,
            MinorColorG = _minorColor.G,
            MinorColorB = _minorColor.B,
            MajorColorR = _majorColor.R,
            MajorColorG = _majorColor.G,
            MajorColorB = _majorColor.B,
            MinorLineWeight = SelectedWeight(MinorWeightBox, 18),
            MajorLineWeight = SelectedWeight(MajorWeightBox, 35)
        };
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Options = null;
        Close();
    }

    private void Header_Drag(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
            return;
        Options = null;
        Close();
    }

    private static void FillWeights(WpfComboBox box, short selected)
    {
        box.Items.Clear();
        WpfComboBoxItem? pick = null;
        foreach (var w in WeightChoices)
        {
            var item = new WpfComboBoxItem
            {
                Content = (w / 100.0).ToString("0.00", CultureInfo.InvariantCulture) + " mm",
                Tag = w
            };
            box.Items.Add(item);
            if (w == selected)
                pick = item;
        }

        box.SelectedItem = pick ?? box.Items[0];
    }

    private static short SelectedWeight(WpfComboBox box, short fallback)
    {
        if (box.SelectedItem is WpfComboBoxItem item && item.Tag is short w)
            return w;
        return fallback;
    }

    private static bool TryPickColor(ref MediaColor current)
    {
        using var dialog = new System.Windows.Forms.ColorDialog
        {
            Color = System.Drawing.Color.FromArgb(current.R, current.G, current.B),
            FullOpen = true
        };
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
            return false;
        current = MediaColor.FromRgb(dialog.Color.R, dialog.Color.G, dialog.Color.B);
        return true;
    }

    private static void ApplySwatch(System.Windows.Controls.Button button, MediaColor color)
    {
        button.Background = new WpfBrush(color);
        button.Content = null;
    }

    private static bool TryParsePositive(string text, out double value)
    {
        value = 0;
        text = (text ?? "").Trim().Replace(',', '.');
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value > 1e-9;
    }
}
