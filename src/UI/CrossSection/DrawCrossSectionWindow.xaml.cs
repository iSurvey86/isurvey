using System.Windows;
using System.Windows.Input;
using iSurvey.Modules.CrossSection;
using iSurvey.Modules.Tuyen;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace iSurvey.UI.CrossSection;

public sealed class DrawCrossSectionDialogResult
{
    public bool Confirmed { get; init; }

    public CrossSectionOptions? Options { get; init; }
}

public partial class DrawCrossSectionWindow : Window
{
    private readonly DrawCrossSectionViewModel _vm;

    public DrawCrossSectionDialogResult? Result { get; private set; }

    public DrawCrossSectionWindow(IReadOnlyList<RouteRecord> routes, string? preferredRouteId)
    {
        InitializeComponent();
        _vm = new DrawCrossSectionViewModel(routes, preferredRouteId, CrossSectionSettingsStore.Load());
        DataContext = _vm;
    }

    public static DrawCrossSectionDialogResult? Prompt(IReadOnlyList<RouteRecord> routes, string? preferredRouteId)
    {
        var window = new DrawCrossSectionWindow(routes, preferredRouteId);
        AcadApp.ShowModalWindow(window);
        return window.Result;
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

        Result = new DrawCrossSectionDialogResult { Confirmed = true, Options = opts };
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
