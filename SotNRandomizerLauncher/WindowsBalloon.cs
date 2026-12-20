using System;
using System.Runtime.InteropServices;

namespace SotNRandomizerLauncher;

// Use the existing Avalonia HWND for shell notification clicks. The tray
// remains functional on desktops which suppress notification balloons.
internal sealed class WindowsBalloon(Window owner, Action clicked) : IDisposable
{
    private const uint Callback = 0x8000 + 140;
    private bool installed;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Notification
    {
        public uint Size;
        public nint Window;
        public uint Id, Flags, Message;
        public nint Icon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Tip;
        public uint State, StateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Body;
        public uint Timeout;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string Title;
        public uint Kind;
        public Guid Guid;
        public nint BalloonIcon;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(uint command, ref Notification notification);
    [DllImport("user32.dll")]
    private static extern nint LoadIcon(nint module, nint id);

    private Notification notification;

    public void Show(string title, string body)
    {
        var handle = owner.TryGetPlatformHandle();
        if (handle == null) return;
        notification = new Notification
        {
            Size = (uint)Marshal.SizeOf<Notification>(), Window = handle.Handle, Id = 140,
            Flags = 1 | 2 | 4 | 16, Message = Callback, Icon = LoadIcon(0, 32516),
            Tip = "SotN matchmaking", Body = body, Title = title, Kind = 1, Timeout = 8000
        };
        if (!installed)
        {
            Win32Properties.AddWndProcHookCallback(owner, Handle);
            installed = true;
            Shell_NotifyIcon(0, ref notification);
        }
        else Shell_NotifyIcon(1, ref notification);
    }

    private nint Handle(nint hwnd, uint msg, nint wParam, nint lParam, ref bool handled)
    {
        if (msg == Callback && (lParam == 0x405 || lParam == 0x202))
        {
            handled = true;
            Dispatcher.UIThread.Post(clicked);
        }
        return 0;
    }

    public void Dispose()
    {
        if (!installed) return;
        Shell_NotifyIcon(2, ref notification);
        Win32Properties.RemoveWndProcHookCallback(owner, Handle);
        installed = false;
    }
}
