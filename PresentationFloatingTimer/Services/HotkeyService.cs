using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace PresentationFloatingTimer.Services;

public sealed class HotkeyService : IDisposable
{
    public const int HotkeyStartPause = 9001;
    public const int HotkeyReset = 9002;
    public const int HotkeyToggleVisible = 9003;

    private const int WmHotkey = 0x0312;
    private const uint NoModifiers = 0x0000;
    private const uint VkF9 = 0x78;
    private const uint VkF10 = 0x79;
    private const uint VkF11 = 0x7A;

    private readonly IntPtr _windowHandle;
    private readonly HwndSource? _source;
    private readonly HashSet<int> _registeredIds = [];
    private bool _disposed;

    public HotkeyService(IntPtr windowHandle)
    {
        _windowHandle = windowHandle;
        _source = HwndSource.FromHwnd(windowHandle);
        _source?.AddHook(WndProc);
    }

    public event EventHandler<int>? HotkeyPressed;

    public void RegisterDefaultHotkeys()
    {
        Register(HotkeyStartPause, VkF9, "F9");
        Register(HotkeyReset, VkF10, "F10");
        Register(HotkeyToggleVisible, VkF11, "F11");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        foreach (int id in _registeredIds)
        {
            UnregisterHotKey(_windowHandle, id);
        }

        _registeredIds.Clear();
        _source?.RemoveHook(WndProc);
        _disposed = true;
    }

    private void Register(int id, uint virtualKey, string name)
    {
        if (RegisterHotKey(_windowHandle, id, NoModifiers, virtualKey))
        {
            _registeredIds.Add(id);
            return;
        }

        Debug.WriteLine($"Global hotkey registration failed: {name}. It may be occupied by another application.");
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey)
        {
            int id = wParam.ToInt32();
            HotkeyPressed?.Invoke(this, id);
            handled = true;
        }

        return IntPtr.Zero;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
