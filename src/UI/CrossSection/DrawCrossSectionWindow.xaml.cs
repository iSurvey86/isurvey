using System.Windows;
using System.Windows.Input;
using iSurvey.Modules.CrossSection;
using iSurvey.Modules.Tuyen;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace iSurvey.UI.CrossSection;

public enum CrossSectionDialogMode
{
    Draw,
    Update
}

public sealed class DrawCrossSectionDialogResult
{
    public bool Confirmed { get; init; }

    public CrossSectionOptions? Options { get; init; }

    /// <summary>Chỉ dùng khi Sửa: hỏi điểm chèn mới.</summary>
    public bool Relocate { get; init; }
}

public partial class DrawCrossSectionWindow : Window
{
    private readonly DrawCrossSectionViewModel _vm;
    private readonly CrossSectionDialogMode _mode;

    public DrawCrossSectionDialogResult? Result { get; private set; }

    public DrawCrossSectionWindow(
        IReadOnlyList<RouteRecord> routes,
        string? preferredRouteId,
        CrossSectionOptions? seed = null,
        CrossSectionDialogMode mode = CrossSectionDialogMode.Draw)
    {
        InitializeComponent();
        _mode = mode;
        var options = seed ?? CrossSectionSettingsStore.Load();
        _vm = new DrawCrossSectionViewModel(routes, preferredRouteId, options, mode);
        DataContext = _vm;
        ApplyModeChrome();
    }

    public static DrawCrossSectionDialogResult? Prompt(
        IReadOnlyList<RouteRecord> routes,
        string? preferredRouteId,
        CrossSectionOptions? seed = null,
        CrossSectionDialogMode mode = CrossSectionDialogMode.Draw)
    {
        var window = new DrawCrossSectionWindow(routes, preferredRouteId, seed, mode);
        AcadApp.ShowModalWindow(window);
        return window.Result;
    }

    private void ApplyModeChrome()
    {
        if (_mode == CrossSectionDialogMode.Update)
        {
            Title = "iSurvey — Sửa Mặt Cắt Ngang";
            TitleText.Text = "Sửa mặt cắt ngang tự nhiên";
            PrimaryButton.Content = "Cập nhật";
            RelocateCheck.Visibility = Visibility.Visible;
        }
        else
        {
            Title = "iSurvey — Vẽ Mặt Cắt Ngang Tự Nhiên";
            TitleText.Text = "Vẽ mặt cắt ngang tự nhiên";
            PrimaryButton.Content = "Vẽ mặt cắt ngang";
            RelocateCheck.Visibility = Visibility.Collapsed;
        }
    }

    private void Draw_Click(object sender, RoutedEventArgs e) => Finish(true);

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Result = new DrawCrossSectionDialogResult { Confirmed = false };
        Close();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Cancel_Click(sender, e);

    private void AddRow_Click(object sender, RoutedEventArgs e) => _vm.AddRow();

    private void RemoveRow_Click(object sender, RoutedEventArgs e) => _vm.RemoveSelectedRow();

    private void BtnToggleOptions_Click(object sender, RoutedEventArgs e)
    {
        var open = OptionsPanel.Visibility != Visibility.Visible;
        OptionsPanel.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        OptionsArrow.Text = open ? "▾" : "▸";
        OptionsSummary.Visibility = open ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!_vm.TryBuildOptions(out var opts, out var error))
        {
            System.Windows.MessageBox.Show(this, error, "iSurvey");
            return;
        }

        CrossSectionSettingsStore.Save(opts);
        System.Windows.MessageBox.Show(this, "Đã lưu thiết lập VEMCN.", "iSurvey");
    }

    private void Finish(bool confirmed)
    {
        if (!confirmed)
        {
            Result = new DrawCrossSectionDialogResult { Confirmed = false };
            Close();
            return;
        }

        if (!_vm.TryBuildOptions(out var opts, out var error))
        {
            System.Windows.MessageBox.Show(this, error, "iSurvey");
            return;
        }

        Result = new DrawCrossSectionDialogResult
        {
            Confirmed = true,
            Options = opts,
            Relocate = _mode == CrossSectionDialogMode.Update && _vm.Relocate
        };
        Close();
    }

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Cancel_Click(sender, e);
            e.Handled = true;
        }
    }
}
