using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class AppBarProbe
{
    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    private struct APPBARDATA
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public IntPtr lParam;
    }
    [DllImport("shell32.dll", SetLastError = true)]
    private static extern UIntPtr SHAppBarMessage(uint msg, ref APPBARDATA data);
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [STAThread]
    private static void Main(string[] args)
    {
        string log = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "appbar-probe.log");
        Form f = new Form();
        f.Text = "AppBarProbe";
        f.ShowInTaskbar = false;
        f.FormBorderStyle = FormBorderStyle.None;
        f.StartPosition = FormStartPosition.Manual;
        f.Bounds = new System.Drawing.Rectangle(40, 40, 120, 80);
        f.Shown += delegate
        {
            APPBARDATA abd = new APPBARDATA();
            abd.cbSize = (uint)Marshal.SizeOf(typeof(APPBARDATA));
            abd.hWnd = f.Handle;
            uint callback = 0x8000 + 0x412;
            if (args.Length > 1) uint.TryParse(args[1], System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out callback);
            abd.uCallbackMessage = callback;
            abd.uEdge = 2;
            UIntPtr r = SHAppBarMessage(0, ref abd);
            int err = Marshal.GetLastWin32Error();
            File.AppendAllText(log, "size=" + abd.cbSize + " hwnd=" + f.Handle + " fg=" + GetForegroundWindow() + " result=" + r + " err=" + err + Environment.NewLine);
            if (r != UIntPtr.Zero) SHAppBarMessage(1, ref abd);
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 250;
            t.Tick += delegate { t.Stop(); f.Close(); };
            t.Start();
        };
        Application.Run(f);
    }
}
