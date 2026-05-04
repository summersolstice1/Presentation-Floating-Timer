using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Reflection;
using PresentationFloatingTimer.Config;
using PresentationFloatingTimer.Services;

namespace PresentationFloatingTimer;

public partial class MainWindow : Window
{
    private readonly TimerService _timerService = new();
    private readonly DispatcherTimer _topmostGuardTimer = new();
    private double _surfaceTransparency = 0.2;
    private Color _normalTextColor = Colors.White;
    private SolidColorBrush _normalTextBrush = Brushes.White;
    private HotkeyService? _hotkeyService;

    public MainWindow()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        SourceInitialized += OnSourceInitialized;
        Activated += (_, _) => TopmostService.EnsureTopmost(this);
        IsVisibleChanged += (_, _) =>
        {
            if (IsVisible)
            {
                TopmostService.EnsureTopmost(this);
            }
        };
        Closed += OnClosed;

        _timerService.TimeChanged += (_, _) => RefreshTimerView();
        _timerService.TimerCompleted += (_, _) => RefreshTimerView();

        _topmostGuardTimer.Interval = TimeSpan.FromSeconds(2);
        _topmostGuardTimer.Tick += (_, _) =>
        {
            if (IsVisible)
            {
                TopmostService.EnsureTopmost(this);
            }
        };

        RefreshTimerView();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        PlaceAtDefaultPosition();
        TopmostService.EnsureTopmost(this);
        _topmostGuardTimer.Start();
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        IntPtr handle = new WindowInteropHelper(this).Handle;
        _hotkeyService = new HotkeyService(handle);
        _hotkeyService.HotkeyPressed += OnHotkeyPressed;
        _hotkeyService.RegisterDefaultHotkeys();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _topmostGuardTimer.Stop();
        _hotkeyService?.Dispose();
    }

    private void OnHotkeyPressed(object? sender, int hotkeyId)
    {
        switch (hotkeyId)
        {
            case HotkeyService.HotkeyStartPause:
                ToggleStartPause();
                break;
            case HotkeyService.HotkeyReset:
                ResetTimer();
                break;
            case HotkeyService.HotkeyToggleVisible:
                ToggleVisible();
                break;
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        // Fallback path for machines where another application occupies the global hotkeys.
        switch (e.Key)
        {
            case Key.F9:
                ToggleStartPause();
                e.Handled = true;
                break;
            case Key.F10:
                ResetTimer();
                e.Handled = true;
                break;
            case Key.F11:
                ToggleVisible();
                e.Handled = true;
                break;
        }
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState != MouseButtonState.Pressed)
        {
            return;
        }

        try
        {
            DragMove();
        }
        catch (InvalidOperationException)
        {
            // DragMove can throw when the mouse state changes during the operation.
        }
    }

    private void StartPauseMenuItem_Click(object sender, RoutedEventArgs e) => ToggleStartPause();

    private void ResetMenuItem_Click(object sender, RoutedEventArgs e) => ResetTimer();

    private void Preset3MenuItem_Click(object sender, RoutedEventArgs e) => SetPreset(3);

    private void Preset5MenuItem_Click(object sender, RoutedEventArgs e) => SetPreset(5);

    private void Preset8MenuItem_Click(object sender, RoutedEventArgs e) => SetPreset(8);

    private void Preset10MenuItem_Click(object sender, RoutedEventArgs e) => SetPreset(10);

    private void CustomDurationMenuItem_Click(object sender, RoutedEventArgs e)
    {
        CustomDurationDialog dialog = new(_timerService.TotalTime)
        {
            Owner = this,
            Topmost = true
        };

        if (ShowOwnedDialog(dialog) == true)
        {
            SetDuration(dialog.SelectedDuration);
        }
    }

    private void OpacityMenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string opacityText }
            || !double.TryParse(opacityText, out double opacity))
        {
            return;
        }

        SetSurfaceTransparency(opacity);
        TopmostService.EnsureTopmost(this);
    }

    private void TextColorMenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string colorText })
        {
            return;
        }

        Color color = (Color)ColorConverter.ConvertFromString(colorText);
        SetNormalTextColor(color);
        TopmostService.EnsureTopmost(this);
    }

    private void CustomSettingsMenuItem_Click(object sender, RoutedEventArgs e)
    {
        SettingsDialog dialog = new(_surfaceTransparency, _normalTextColor, _timerService.WarningSeconds, Width, Height)
        {
            Owner = this
        };

        if (ShowOwnedDialog(dialog) == true)
        {
            SetSurfaceTransparency(dialog.SelectedTransparency);
            SetNormalTextColor(dialog.SelectedTextColor);
            _timerService.SetWarningSeconds(dialog.SelectedWarningSeconds);
            SetTimerWindowSize(dialog.SelectedWindowWidth, dialog.SelectedWindowHeight);
            RefreshTimerView();
        }

        TopmostService.EnsureTopmost(this);
    }

    private void HelpMenuItem_Click(object sender, RoutedEventArgs e)
    {
        string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.5.0";
        MessageBox.Show(
            this,
            $"答辩悬浮倒计时工具 v{version}\n\n" +
            "快捷键：\n" +
            "F9：开始 / 暂停\n" +
            "F10：重置\n" +
            "F11：隐藏 / 显示\n\n" +
            "右键菜单：\n" +
            "可设置 3 / 5 / 8 / 10 分钟、自定义时分秒、透明度、数字颜色、提前变红时间和窗口大小。\n\n" +
            "提示：倒计时结束停在 00:00，不会播放声音。",
            "说明 / 快捷键",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
        TopmostService.EnsureTopmost(this);
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

    private void ToggleStartPause()
    {
        _timerService.ToggleStartPause();
        TopmostService.EnsureTopmost(this);
    }

    private void ResetTimer()
    {
        _timerService.Reset();
        TopmostService.EnsureTopmost(this);
    }

    private void SetPreset(int minutes)
    {
        _timerService.SetPresetMinutes(minutes);
        TopmostService.EnsureTopmost(this);
    }

    private void SetDuration(TimeSpan duration)
    {
        _timerService.SetDuration(duration);
        TopmostService.EnsureTopmost(this);
    }

    private void ToggleVisible()
    {
        if (IsVisible)
        {
            Hide();
            return;
        }

        Show();
        Activate();
        TopmostService.EnsureTopmost(this);
    }

    private void RefreshTimerView()
    {
        TimeSpan remaining = _timerService.RemainingTime;
        bool showHours = remaining.TotalHours >= 1;
        TimerText.Text = showHours
            ? $"{(int)remaining.TotalHours:00}:{remaining.Minutes:00}:{remaining.Seconds:00}"
            : $"{(int)remaining.TotalMinutes:00}:{remaining.Seconds:00}";
        TimerText.FontSize = Math.Clamp(Height * (showHours ? 0.42 : 0.56), 28, 128);
        TimerText.Foreground = _timerService.IsWarning ? Brushes.Red : _normalTextBrush;
    }

    private bool? ShowOwnedDialog(Window dialog)
    {
        _topmostGuardTimer.Stop();
        Topmost = false;

        try
        {
            dialog.Topmost = true;
            return dialog.ShowDialog();
        }
        finally
        {
            TopmostService.EnsureTopmost(this);
            _topmostGuardTimer.Start();
        }
    }

    private void SetSurfaceTransparency(double transparency)
    {
        _surfaceTransparency = Math.Clamp(transparency, 0, 1.0);
        double opacity = 1.0 - _surfaceTransparency;
        byte alpha = (byte)Math.Round(opacity * 255);
        TimerSurface.Background = new SolidColorBrush(Color.FromArgb(alpha, 0, 0, 0));
    }

    private void SetNormalTextColor(Color color)
    {
        _normalTextColor = color;
        _normalTextBrush = new SolidColorBrush(color);
        RefreshTimerView();
    }

    private void SetTimerWindowSize(double width, double height)
    {
        Width = Math.Clamp(width, 160, 520);
        Height = Math.Clamp(height, 70, 240);
        RefreshTimerView();
    }

    private void PlaceAtDefaultPosition()
    {
        Rect workArea = SystemParameters.WorkArea;
        Left = workArea.Right - AppConfig.WindowWidth - AppConfig.DefaultRightOffset;
        Top = workArea.Top + AppConfig.DefaultTopOffset;
    }
}
