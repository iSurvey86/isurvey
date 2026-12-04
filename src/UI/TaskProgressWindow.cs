using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using WpfButton = System.Windows.Controls.Button;
using WpfColor = System.Windows.Media.Color;
using WpfFontFamily = System.Windows.Media.FontFamily;
using WpfProgressBar = System.Windows.Controls.ProgressBar;
using WpfSolid = System.Windows.Media.SolidColorBrush;
using WpfStack = System.Windows.Controls.StackPanel;
using WpfText = System.Windows.Controls.TextBlock;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace iSurvey.UI;

/// <summary>Giao diện tiến trình dùng chung (chạy trên UI thread AutoCAD hoặc STA thread riêng).</summary>
public interface ITaskProgress
{
    bool Cancelled { get; }
    void SetHeading(string heading);
    void Report(int done, int total, string text);
    void ForceClose();
}

/// <summary>
/// Hộp thoại tiến trình modeless dùng chung. Đóng bằng <see cref="ForceClose"/> khi xong.
/// Nút Hủy bỏ / đóng cửa sổ chỉ đặt <see cref="Cancelled"/> — lệnh gọi phải dừng khi thấy cờ.
/// </summary>
public sealed class TaskProgressWindow : Window, ITaskProgress
{
    private readonly WpfText _heading;
    private readonly WpfText _detail;
    private readonly WpfProgressBar _bar;
    private bool _allowClose;

    public bool Cancelled { get; private set; }

    private TaskProgressWindow(string title, string heading)
    {
        Title = title;
        Width = 460;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ResizeMode = ResizeMode.NoResize;
        WindowStyle = WindowStyle.ToolWindow;
        Topmost = true;
        ShowInTaskbar = false;
        Background = new WpfSolid(WpfColor.FromRgb(0xF3, 0xF5, 0xF8));
        FontFamily = new WpfFontFamily("Segoe UI");
        FontSize = 13;

        _heading = new WpfText
        {
            Text = heading,
            FontSize = 16,
            FontWeight = FontWeights.SemiBold,
            Foreground = new WpfSolid(WpfColor.FromRgb(0x24, 0x30, 0x40))
        };
        _detail = new WpfText
        {
            Text = "Đang chuẩn bị...",
            Margin = new Thickness(0, 8, 0, 0),
            TextWrapping = TextWrapping.Wrap,
            Foreground = new WpfSolid(WpfColor.FromRgb(0x5C, 0x6B, 0x7A))
        };
        _bar = new WpfProgressBar
        {
            Height = 12,
            Margin = new Thickness(0, 14, 0, 0),
            Minimum = 0,
            Maximum = 100,
            IsIndeterminate = true
        };
        var cancel = new WpfButton
        {
            Content = "Hủy bỏ",
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
            Margin = new Thickness(0, 16, 0, 0),
            MinWidth = 88,
            IsCancel = true,
            Style = Cta.Style("CtaDanger")
        };
        cancel.Click += (_, _) => Cancelled = true;

        Content = new WpfStack
        {
            Margin = new Thickness(20),
            Children = { _heading, _detail, _bar, cancel }
        };
        Closing += OnClosing;
    }

    public static TaskProgressWindow ShowNew(string title, string heading, string? firstDetail = null)
    {
        var window = new TaskProgressWindow(title, heading);
        AcadApp.ShowModelessWindow(window);
        window.Report(0, 0, firstDetail ?? "Đang chuẩn bị...");
        return window;
    }

    /// <summary>
    /// Mở hộp tiến trình trên STA thread riêng, không lấy focus (WS_EX_NOACTIVATE).
    /// Thanh tiến trình và đồng hồ giây vẫn chạy mượt ngay cả khi AutoCAD bị chặn bởi Editor.Command.
    /// </summary>
    public static ITaskProgress ShowThreaded(string title, string heading, string? firstDetail = null)
        => ThreadedTaskProgress.Start(title, heading, firstDetail ?? "Đang chuẩn bị...");

    public void SetHeading(string heading) => _heading.Text = heading;

    /// <param name="total">≤ 0 thì thanh không xác định; &gt; 0 thì done/total.</param>
    public void Report(int done, int total, string text)
    {
        if (Cancelled && !_allowClose)
            return;

        _detail.Text = text;
        if (total <= 0)
        {
            _bar.IsIndeterminate = true;
        }
        else
        {
            _bar.IsIndeterminate = false;
            _bar.Minimum = 0;
            _bar.Maximum = Math.Max(1, total);
            _bar.Value = Math.Max(0, Math.Min(done, total));
        }

        Pump();
    }

    public void ForceClose()
    {
        _allowClose = true;
        try
        {
            Close();
        }
        catch
        {
            // cửa sổ có thể đã đóng
        }
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (_allowClose)
            return;
        Cancelled = true;
        e.Cancel = true;
    }

    private void Pump()
    {
        Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
        System.Windows.Forms.Application.DoEvents();
    }
}

/// <summary>
/// Hộp tiến trình chạy trên STA thread riêng, gắn WS_EX_NOACTIVATE để không cướp focus của AutoCAD/Civil 3D.
/// Tự cập nhật thời gian đã chạy mỗi 0,5 giây nên không bao giờ đứng hình khi lệnh đồng bộ chạy lâu.
/// </summary>
internal sealed class ThreadedTaskProgress : ITaskProgress
{
    private const int GwlExStyle = -20;
    private const int WsExNoActivate = 0x08000000;

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
    private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
    private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    private Dispatcher? _dispatcher;
    private Window? _window;
    private WpfText? _heading;
    private WpfText? _detail;
    private WpfText? _elapsedText;
    private WpfProgressBar? _bar;
    private WpfButton? _cancelButton;
    private DispatcherTimer? _timer;
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private volatile bool _cancelled;
    private volatile bool _allowClose;

    public bool Cancelled => _cancelled;

    public static ThreadedTaskProgress Start(string title, string heading, string firstDetail)
    {
        var host = new ThreadedTaskProgress();
        using var ready = new ManualResetEventSlim(false);

        var thread = new Thread(() =>
        {
            try
            {
                var dispatcher = Dispatcher.CurrentDispatcher;
                host._dispatcher = dispatcher;
                host.BuildAndShow(title, heading, firstDetail);
                ready.Set();
                Dispatcher.Run();
            }
            catch
            {
                ready.Set();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Name = "iSurvey.TaskProgress";
        thread.Start();

        ready.Wait(TimeSpan.FromSeconds(3));
        return host;
    }

    private void BuildAndShow(string title, string heading, string firstDetail)
    {
        var win = new Window
        {
            Title = title,
            Width = 460,
            SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ResizeMode = ResizeMode.NoResize,
            WindowStyle = WindowStyle.ToolWindow,
            Topmost = true,
            ShowActivated = false,
            ShowInTaskbar = false,
            Background = new WpfSolid(WpfColor.FromRgb(0xF3, 0xF5, 0xF8)),
            FontFamily = new WpfFontFamily("Segoe UI"),
            FontSize = 13
        };

        win.SourceInitialized += (_, _) =>
        {
            try
            {
                var hwnd = new WindowInteropHelper(win).Handle;
                if (hwnd != IntPtr.Zero)
                {
                    var ex = GetWindowLongPtr64(hwnd, GwlExStyle);
                    SetWindowLongPtr64(hwnd, GwlExStyle, new IntPtr(ex.ToInt64() | WsExNoActivate));
                }
            }
            catch
            {
                // bỏ qua nếu không đặt được style
            }
        };

        _heading = new WpfText
        {
            Text = heading,
            FontSize = 16,
            FontWeight = FontWeights.SemiBold,
            Foreground = new WpfSolid(WpfColor.FromRgb(0x24, 0x30, 0x40))
        };
        _detail = new WpfText
        {
            Text = firstDetail,
            Margin = new Thickness(0, 8, 0, 0),
            TextWrapping = TextWrapping.Wrap,
            Foreground = new WpfSolid(WpfColor.FromRgb(0x3B, 0x48, 0x56))
        };
        _elapsedText = new WpfText
        {
            Text = "Đang xử lý — đã chạy 00:00",
            Margin = new Thickness(0, 6, 0, 0),
            FontSize = 12,
            Foreground = new WpfSolid(WpfColor.FromRgb(0x5C, 0x6B, 0x7A))
        };
        _bar = new WpfProgressBar
        {
            Height = 12,
            Margin = new Thickness(0, 12, 0, 0),
            Minimum = 0,
            Maximum = 100,
            IsIndeterminate = true
        };
        _cancelButton = new WpfButton
        {
            Content = "Hủy bỏ",
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
            Margin = new Thickness(0, 16, 0, 0),
            MinWidth = 88,
            Padding = new Thickness(14, 6, 14, 6),
            Background = new WpfSolid(WpfColor.FromRgb(0xDC, 0x26, 0x26)),
            Foreground = new WpfSolid(WpfColor.FromRgb(0xFF, 0xFF, 0xFF)),
            BorderThickness = new Thickness(0),
            Cursor = System.Windows.Input.Cursors.Hand
        };
        _cancelButton.Click += (_, _) => RequestCancel();

        win.Content = new WpfStack
        {
            Margin = new Thickness(20),
            Children = { _heading, _detail, _elapsedText, _bar, _cancelButton }
        };
        win.Closing += (_, e) =>
        {
            if (_allowClose)
                return;
            RequestCancel();
            e.Cancel = true;
        };
        win.Closed += (_, _) =>
        {
            _timer?.Stop();
            _dispatcher?.BeginInvokeShutdown(DispatcherPriority.Background);
        };

        _timer = new DispatcherTimer(DispatcherPriority.Normal, win.Dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _timer.Tick += (_, _) => UpdateElapsed();
        _timer.Start();

        _window = win;
        win.Show();
    }

    private void RequestCancel()
    {
        _cancelled = true;
        if (_cancelButton is not null)
        {
            _cancelButton.Content = "Đang hủy...";
            _cancelButton.IsEnabled = false;
        }
        if (_elapsedText is not null)
            _elapsedText.Text = "Đang chờ bước hiện tại kết thúc để hủy…";
    }

    private void UpdateElapsed()
    {
        if (_elapsedText is null || _cancelled)
            return;
        var e = _stopwatch.Elapsed;
        var fmt = e.TotalHours >= 1 ? e.ToString(@"hh\:mm\:ss") : e.ToString(@"mm\:ss");
        _elapsedText.Text = $"Đang xử lý — đã chạy {fmt}";
    }

    public void SetHeading(string heading)
    {
        var d = _dispatcher;
        if (d is null || d.HasShutdownStarted)
            return;
        d.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
        {
            if (_heading is not null)
                _heading.Text = heading;
        }));
    }

    public void Report(int done, int total, string text)
    {
        if (_cancelled && !_allowClose)
            return;
        var d = _dispatcher;
        if (d is null || d.HasShutdownStarted)
            return;
        d.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
        {
            if (_cancelled && !_allowClose)
                return;
            if (_detail is not null)
                _detail.Text = text;
            if (_bar is not null)
            {
                if (total <= 0)
                {
                    _bar.IsIndeterminate = true;
                }
                else
                {
                    _bar.IsIndeterminate = false;
                    _bar.Minimum = 0;
                    _bar.Maximum = Math.Max(1, total);
                    _bar.Value = Math.Max(0, Math.Min(done, total));
                }
            }
            UpdateElapsed();
        }));
    }

    public void ForceClose()
    {
        _allowClose = true;
        var d = _dispatcher;
        if (d is null || d.HasShutdownStarted)
            return;
        d.BeginInvoke(DispatcherPriority.Send, new Action(() =>
        {
            try
            {
                _timer?.Stop();
                _window?.Close();
            }
            catch
            {
                // bỏ qua nếu cửa sổ đã đóng
            }
            finally
            {
                d.BeginInvokeShutdown(DispatcherPriority.Background);
            }
        }));
    }
}
