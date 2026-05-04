using System.Windows.Threading;
using PresentationFloatingTimer.Config;

namespace PresentationFloatingTimer.Services;

public sealed class TimerService
{
    private readonly DispatcherTimer _timer;

    public TimerService()
    {
        TotalTime = TimeSpan.FromMinutes(AppConfig.DefaultMinutes);
        RemainingTime = TotalTime;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTick;
    }

    public TimeSpan TotalTime { get; private set; }

    public TimeSpan RemainingTime { get; private set; }

    public bool IsRunning => _timer.IsEnabled;

    public int WarningSeconds { get; private set; } = AppConfig.WarningSeconds;

    public bool IsWarning => RemainingTime.TotalSeconds <= WarningSeconds;

    public event EventHandler? TimeChanged;

    public event EventHandler? TimerCompleted;

    public void ToggleStartPause()
    {
        if (IsRunning)
        {
            Pause();
            return;
        }

        if (RemainingTime > TimeSpan.Zero)
        {
            _timer.Start();
        }
    }

    public void Pause()
    {
        _timer.Stop();
    }

    public void Reset()
    {
        _timer.Stop();
        RemainingTime = TotalTime;
        RaiseTimeChanged();
    }

    public void SetPresetMinutes(int minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes), "Preset minutes must be greater than zero.");
        }

        _timer.Stop();
        TotalTime = TimeSpan.FromMinutes(minutes);
        RemainingTime = TotalTime;
        RaiseTimeChanged();
    }

    public void SetDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be greater than zero.");
        }

        _timer.Stop();
        TotalTime = duration;
        RemainingTime = TotalTime;
        RaiseTimeChanged();
    }

    public void SetWarningSeconds(int seconds)
    {
        WarningSeconds = Math.Clamp(seconds, 0, 9999);
        RaiseTimeChanged();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (RemainingTime <= TimeSpan.Zero)
        {
            CompleteTimer();
            return;
        }

        RemainingTime = RemainingTime.Subtract(TimeSpan.FromSeconds(1));

        if (RemainingTime <= TimeSpan.Zero)
        {
            RemainingTime = TimeSpan.Zero;
            RaiseTimeChanged();
            CompleteTimer();
            return;
        }

        RaiseTimeChanged();
    }

    private void CompleteTimer()
    {
        _timer.Stop();
        RemainingTime = TimeSpan.Zero;
        TimerCompleted?.Invoke(this, EventArgs.Empty);
    }

    private void RaiseTimeChanged()
    {
        TimeChanged?.Invoke(this, EventArgs.Empty);
    }
}
