using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("Win Stage Manager")]
[assembly: System.Reflection.AssemblyProduct("Win Stage Manager")]
[assembly: System.Reflection.AssemblyCompany("Win Stage Manager")]
[assembly: System.Reflection.AssemblyDescription("面向 Windows 的轻量「台前调度」式窗口管理器")]
[assembly: System.Reflection.AssemblyVersion("1.2.10.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.2.10.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.2.10")]

namespace RightStage
{
    internal static class Native
    {
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        public const int GWL_EXSTYLE = -20;
        public const int GW_OWNER = 4;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const int SW_SHOW = 5;
        public const int SW_MINIMIZE = 6;
        public const int SW_RESTORE = 9;

        public const uint WM_GETICON = 0x007F;
        public const uint WM_HOTKEY = 0x0312;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_NOREPEAT = 0x4000;
        public const uint VK_SPACE = 0x20;

        public const uint ABM_NEW = 0x00000000;
        public const uint ABM_REMOVE = 0x00000001;
        public const uint ABM_QUERYPOS = 0x00000002;
        public const uint ABM_SETPOS = 0x00000003;
        public const uint ABE_RIGHT = 0x00000002;
        public const int ABN_POSCHANGED = 0x00000001;
        public const int ABN_FULLSCREENAPP = 0x00000002;
        public const int ABN_WINDOWARRANGE = 0x00000003;

        public const uint DWMWA_CLOAKED = 14;
        public const int DWM_TNP_RECTDESTINATION = 0x00000001;
        public const int DWM_TNP_OPACITY = 0x00000004;
        public const int DWM_TNP_VISIBLE = 0x00000008;
        public const int DWM_TNP_SOURCECLIENTAREAONLY = 0x00000010;

        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint NIM_ADD = 0x00000000;
        public const uint NIM_MODIFY = 0x00000001;
        public const uint NIM_DELETE = 0x00000002;
        public const uint NIF_MESSAGE = 0x00000001;
        public const uint NIF_ICON = 0x00000002;
        public const uint NIF_TIP = 0x00000004;
        public const uint NIF_INFO = 0x00000010;
        public const uint NIIF_INFO = 0x00000001;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DWM_THUMBNAIL_PROPERTIES
        {
            public int dwFlags;
            public RECT rcDestination;
            public RECT rcSource;
            public byte opacity;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fVisible;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fSourceClientAreaOnly;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct APPBARDATA
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uCallbackMessage;
            public uint uEdge;
            public RECT rc;
            public IntPtr lParam;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct NOTIFYICONDATA
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uID;
            public uint uFlags;
            public uint uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szTip;
            public uint dwState;
            public uint dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szInfo;
            public uint uVersionOrTimeout;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string szInfoTitle;
            public uint dwInfoFlags;
            public Guid guidItem;
            public IntPtr hBalloonIcon;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool Shell_NotifyIcon(uint dwMessage, ref NOTIFYICONDATA lpData);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, [MarshalAs(UnmanagedType.Bool)] bool fAttach);

        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern IntPtr SetFocus(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern void SwitchToThisWindow(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool fAltTab);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, uint dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
        public static extern int DwmGetWindowAttributeRect(IntPtr hwnd, uint dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmRegisterThumbnail(IntPtr hwndDestination, IntPtr hwndSource, out IntPtr phThumbnailId);

        [DllImport("dwmapi.dll")]
        public static extern int DwmUnregisterThumbnail(IntPtr hThumbnailId);

        [DllImport("dwmapi.dll")]
        public static extern int DwmUpdateThumbnailProperties(IntPtr hThumbnailId, ref DWM_THUMBNAIL_PROPERTIES ptnProps);

        [DllImport("shell32.dll", SetLastError = true)]
        public static extern UIntPtr SHAppBarMessage(uint dwMessage, ref APPBARDATA pData);

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, uint dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);
    }

    internal sealed class FoundWindow
    {
        public IntPtr Hwnd;
        public int Pid;
        public string Title;
        public string ProcessName;
    }

    internal sealed class WindowItem : IDisposable
    {
        public IntPtr Hwnd;
        public int Pid;
        public string Title;
        public string ProcessName;
        public Bitmap Icon;
        public IntPtr Thumb;
        public bool ThumbFailed;
        public bool Minimized;
        public bool EverForeground;
        public bool ThumbShowing;
        public bool ShownInStrip;
        public Bitmap Snapshot;
        public DateTime LastSnapshotUtc = DateTime.MinValue;
        public DateTime ActiveSinceUtc = DateTime.MinValue;
        public Rectangle CardRect;
        public Rectangle ThumbRect;

        public WindowItem(IntPtr hwnd, int pid, string title, string processName)
        {
            Hwnd = hwnd;
            Pid = pid;
            Title = title;
            ProcessName = processName;
        }

        public void Dispose()
        {
            if (Icon != null)
            {
                Icon.Dispose();
                Icon = null;
            }
            if (Snapshot != null)
            {
                Snapshot.Dispose();
                Snapshot = null;
            }
        }
    }

    internal sealed class StageForm : Form
    {
        // Layout constants are physical pixels at 96 DPI. The app uses DPI-aware drawing,
        // so a small scale factor is applied on higher-DPI displays.
        private const int BaseWidth = 192;
        private const int BaseHeaderHeight = 46;
        private const int BaseCardMarginX = 8;
        private const int BaseCardGap = 7;
        private const int BaseCardPad = 4;
        private const int BaseThumbHeight = 94;
        private const int BaseCardHeight = 131;
        private const int BaseRounded = 8;
        private const int MaxVisibleItems = 6;
        private const double PanelOpacity = 0.86;
        private const int BaseTriggerWidth = 2;
        private const int DefaultRecentUsageMinutes = 30;

        private const int WM_APPBAR = 0x8000 + 0x412;
        private const int WM_TRAYICON = 0x8000 + 0x413;
        private const uint TrayIconId = 1;
        private const int WM_RBUTTONUP = 0x0205;
        private const int WM_CONTEXTMENU = 0x007B;
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "WinStageManager";

        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private readonly List<WindowItem> _items = new List<WindowItem>();
        private readonly List<WindowItem> _display = new List<WindowItem>();
        private readonly List<IntPtr> _mru = new List<IntPtr>();
        private readonly Dictionary<IntPtr, List<DateTime>> _usageHistory = new Dictionary<IntPtr, List<DateTime>>();
        private readonly HashSet<string> _onlyProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly bool _useAppBar;
        private readonly bool _noSettings;
        private readonly string _settingsPath;
        private readonly int _selfPid = Process.GetCurrentProcess().Id;

        private StreamWriter _log;
        private bool _trayIconAdded;
        private string _trayTooltip = "Win Stage Manager（右键退出）";
        private uint _taskbarCreatedMessage;
        private ContextMenuStrip _menu;
        private Font _fontHeader;
        private Font _fontCard;
        private Font _fontSmall;
        private Font _fontEmpty;
        private Icon _trayIcon;
        private Icon _windowIcon;

        private float _scale = 1f;
        private int _width;
        private int _headerHeight;
        private int _cardMarginX;
        private int _cardGap;
        private int _cardPad;
        private int _thumbHeight;
        private int _cardHeight;
        private int _listTop;
        private int _bottomPad;
        private int _peekWidth;
        private int _peekHeight;
        private Rectangle _headerRect;

        private bool _autoTidy = true;
        private bool _visible = true;
        private bool _appBarRegistered;
        private bool _docking;
        private bool _refreshing;
        private IntPtr _pendingTarget = IntPtr.Zero;
        private DateTime _pendingDeadlineUtc = DateTime.MinValue;
        private DateTime _pendingStartUtc = DateTime.MinValue;
        private bool _pendingTucked;
        private bool _pendingRestoreFallbackPosted;
        private bool _closing;
        private bool _testVisible;
        private IntPtr _observedForeground = IntPtr.Zero;
        private IntPtr _activeHwnd = IntPtr.Zero;
        private bool _overlayMode;
        private bool _collapsed;
        private Rectangle _overlayRect;
        private DateTime _forceExpandedUntil = DateTime.MinValue;
        private int _firstIndex;
        private int _capacity = 1;
        private int _hoverIndex = -1;
        private int _maxFirstIndex;
        private int _lastDiagFound = -1;
        private readonly HashSet<IntPtr> _diagSkipped = new HashSet<IntPtr>();
        private int _recentUsageMinutes = DefaultRecentUsageMinutes;
        private bool _sortOnNextRefresh;

        private Color _cBg = Color.FromArgb(24, 28, 37);
        private Color _cHeaderBg = Color.FromArgb(24, 28, 37);
        private Color _cCard = Color.FromArgb(36, 42, 54);
        private Color _cCardHover = Color.FromArgb(48, 57, 74);
        private Color _cCardActive = Color.FromArgb(38, 58, 88);
        private Color _cBorder = Color.FromArgb(45, 53, 69);
        private Color _cAccent = Color.FromArgb(78, 155, 255);
        private Color _cText = Color.FromArgb(234, 240, 250);
        private Color _cTextDim = Color.FromArgb(143, 156, 178);
        private Color _cThumbBack = Color.FromArgb(15, 19, 27);

        public StageForm(string[] args)
        {
            _taskbarCreatedMessage = Native.RegisterWindowMessage("TaskbarCreated");
            _settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinStageManager", "settings.ini");
            // Collapsible overlay is the default. Reserving a permanent AppBar area made the
            // strip impossible to tuck away, so native AppBar docking is intentionally off.
            _useAppBar = false;
            _noSettings = false;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a.StartsWith("--only=", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string part in a.Substring(7).Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        _onlyProcesses.Add(part.Trim());
                    }
                }
                else if (a.StartsWith("--log=", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        string p = Path.GetFullPath(a.Substring(6));
                        string dir = Path.GetDirectoryName(p);
                        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                        _log = new StreamWriter(p, false, new UTF8Encoding(false));
                        _log.AutoFlush = true;
                    }
                    catch
                    {
                        _log = null;
                    }
                }
                else if (a.Equals("--no-appbar", StringComparison.OrdinalIgnoreCase))
                {
                    _useAppBar = false;
                }
                else if (a.Equals("--no-tidy", StringComparison.OrdinalIgnoreCase))
                {
                    _autoTidy = false;
                }
                else if (a.Equals("--no-settings", StringComparison.OrdinalIgnoreCase))
                {
                    _noSettings = true;
                }
                else if (a.Equals("--test-visible", StringComparison.OrdinalIgnoreCase))
                {
                    _testVisible = true;
                }
            }

            if (_log == null)
            {
                // Keep a small per-launch diagnostic log so tray-initialization problems can be
                // investigated even when the app is started from a desktop shortcut (no args).
                try
                {
                    string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WinStageManager");
                    Directory.CreateDirectory(dir);
                    _log = new StreamWriter(Path.Combine(dir, "runtime.log"), false, new UTF8Encoding(false));
                    _log.AutoFlush = true;
                }
                catch
                {
                    _log = null;
                }
            }
            if (!_noSettings) LoadSettings();
            Log("start version=1.2.10 pid=" + _selfPid + " appbar=" + _useAppBar + " autotidy=" + _autoTidy + " usageWindowMin=" + _recentUsageMinutes
                + " scope=" + (_onlyProcesses.Count == 0 ? "(all)" : string.Join(",", new List<string>(_onlyProcesses).ToArray())));

            Text = "Win Stage Manager";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = _testVisible;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ControlBox = false;
            MaximizeBox = false;
            MinimizeBox = false;
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = false;
            BackColor = _cBg;
            Opacity = PanelOpacity;
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            _timer.Interval = 300;
            _timer.Tick += delegate { TimerTick(); };

            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    _scale = Math.Max(1f, Math.Min(2.5f, g.DpiX / 96f));
                }
            }
            catch
            {
                _scale = 1f;
            }
            InitializeMetrics();
            InitializeTray();
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000008 /* WS_EX_TOPMOST */ | 0x08000000 /* WS_EX_NOACTIVATE */;
                if (_testVisible) cp.ExStyle |= 0x00040000 /* WS_EX_APPWINDOW */;
                else cp.ExStyle |= 0x00000080 /* WS_EX_TOOLWINDOW */;
                return cp;
            }
        }

        private int S(float px)
        {
            return (int)Math.Round(px * _scale);
        }

        private void InitializeMetrics()
        {
            _width = S(BaseWidth);
            _headerHeight = S(BaseHeaderHeight);
            _cardMarginX = S(BaseCardMarginX);
            _cardGap = S(BaseCardGap);
            _cardPad = S(BaseCardPad);
            _thumbHeight = S(BaseThumbHeight);
            _cardHeight = S(BaseCardHeight);
            _listTop = _headerHeight + S(2);
            _bottomPad = S(6);
            // Match the previous version's visible blue pill exactly: 4 x 72 px at 96 DPI.
            _peekWidth = Math.Max(3, S(4));
            _peekHeight = S(72);
            _headerRect = new Rectangle(0, 0, _width, _headerHeight);
            _fontHeader = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
            _fontCard = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            _fontSmall = new Font("Microsoft YaHei UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);
            _fontEmpty = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        }

        private void InitializeTray()
        {
            _menu = new ContextMenuStrip();
            ToolStripMenuItem exit = new ToolStripMenuItem("退出");
            exit.Click += delegate { Log("tray menu exit clicked"); Close(); };
            // The tray context menu intentionally contains only Exit. Collapse/expand is
            // fully automatic via the right-edge hover zone; there are no manual toggles.
            _menu.Items.Add(exit);

            // Load plain RGBA PNG resources and convert them through GetHicon(). This avoids
            // both the shell's stale associated-icon cache and the .NET Framework ICO-stream
            // parser, which misread the PNG-compressed small frames of the generated ICO.
            _windowIcon = LoadEmbeddedPngIcon("WinStageManager.app32.png");
            if (_windowIcon != null) Icon = _windowIcon;
            _trayIcon = LoadEmbeddedPngIcon("WinStageManager.tray16.png");
            string trayIconSource = _trayIcon != null ? "embedded" : "fallback";
            if (_trayIcon == null) _trayIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Log("tray icon source=" + trayIconSource + " size=" + (_trayIcon != null ? _trayIcon.Width + "x" + _trayIcon.Height + " handle=0x" + _trayIcon.Handle.ToInt64().ToString("X", CultureInfo.InvariantCulture) : "none"));
        }

        private Native.NOTIFYICONDATA NewTrayData()
        {
            Native.NOTIFYICONDATA d = new Native.NOTIFYICONDATA();
            d.cbSize = (uint)Marshal.SizeOf(typeof(Native.NOTIFYICONDATA));
            d.hWnd = Handle;
            d.uID = TrayIconId;
            d.uCallbackMessage = (uint)WM_TRAYICON;
            d.szTip = "";
            d.szInfo = "";
            d.szInfoTitle = "";
            return d;
        }

        private void AddTrayIcon()
        {
            if (_trayIconAdded || _closing || !IsHandleCreated) return;
            try
            {
                Native.NOTIFYICONDATA d = NewTrayData();
                d.uFlags = Native.NIF_MESSAGE | Native.NIF_ICON | Native.NIF_TIP;
                d.hIcon = _trayIcon != null ? _trayIcon.Handle : SystemIcons.Application.Handle;
                d.szTip = _trayTooltip;
                bool ok = Native.Shell_NotifyIcon(Native.NIM_ADD, ref d);
                int err = Marshal.GetLastWin32Error();
                _trayIconAdded = ok;
                Log("tray NIM_ADD ok=" + ok + " err=" + err + " cbSize=" + d.cbSize + " hwnd=" + d.hWnd + " hIcon=0x" + d.hIcon.ToInt64().ToString("X", CultureInfo.InvariantCulture) + " callback=0x" + ((uint)WM_TRAYICON).ToString("X", CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                _trayIconAdded = false;
                Log("tray NIM_ADD error " + ex.Message);
            }
        }

        private void RemoveTrayIcon()
        {
            if (!_trayIconAdded) return;
            try
            {
                Native.NOTIFYICONDATA d = NewTrayData();
                Native.Shell_NotifyIcon(Native.NIM_DELETE, ref d);
            }
            catch { }
            _trayIconAdded = false;
        }

        private void SetTrayTooltip(string text)
        {
            _trayTooltip = string.IsNullOrEmpty(text) ? "Win Stage Manager" : text;
            if (!_trayIconAdded) return;
            try
            {
                Native.NOTIFYICONDATA d = NewTrayData();
                d.uFlags = Native.NIF_TIP;
                d.szTip = _trayTooltip;
                Native.Shell_NotifyIcon(Native.NIM_MODIFY, ref d);
            }
            catch { }
        }

        private void ShowTrayBalloon(string title, string text)
        {
            if (!_trayIconAdded) return;
            try
            {
                Native.NOTIFYICONDATA d = NewTrayData();
                d.uFlags = Native.NIF_INFO;
                d.szInfoTitle = title;
                d.szInfo = text;
                d.dwInfoFlags = Native.NIIF_INFO;
                bool ok = Native.Shell_NotifyIcon(Native.NIM_MODIFY, ref d);
                Log("tray balloon ok=" + ok + " err=" + Marshal.GetLastWin32Error());
            }
            catch (Exception ex)
            {
                Log("tray balloon error " + ex.Message);
            }
        }

        private static Icon LoadEmbeddedPngIcon(string resourceName)
        {
            try
            {
                System.Reflection.Assembly asm = typeof(StageForm).Assembly;
                using (Stream s = asm.GetManifestResourceStream(resourceName))
                {
                    if (s == null) return null;
                    using (Bitmap bmp = new Bitmap(s))
                    {
                        IntPtr hIcon = bmp.GetHicon();
                        try
                        {
                            using (Icon temp = Icon.FromHandle(hIcon))
                            {
                                return (Icon)temp.Clone();
                            }
                        }
                        finally
                        {
                            Native.DestroyIcon(hIcon);
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private void SyncMenu()
        {
            // Menu now has a single static Exit item; nothing to synchronize.
        }

        private void LoadSettings()
        {
            try
            {
                if (!File.Exists(_settingsPath)) return;
                foreach (string raw in File.ReadAllLines(_settingsPath))
                {
                    string line = raw.Trim();
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();
                    if (key.Equals("AutoTidy", StringComparison.OrdinalIgnoreCase))
                    {
                        bool parsed;
                        if (bool.TryParse(val, out parsed)) _autoTidy = parsed;
                    }
                    else if (key.Equals("RecentUsageMinutes", StringComparison.OrdinalIgnoreCase))
                    {
                        int parsed;
                        if (int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) && parsed >= 1 && parsed <= 1440)
                        {
                            _recentUsageMinutes = parsed;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("settings load error " + ex.Message);
            }
        }

        private void SaveSettings()
        {
            if (_noSettings) return;
            try
            {
                string dir = Path.GetDirectoryName(_settingsPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(_settingsPath, "[WinStageManager]\r\nAutoTidy=" + (_autoTidy ? "true" : "false")
                    + "\r\nRecentUsageMinutes=" + _recentUsageMinutes.ToString(CultureInfo.InvariantCulture) + "\r\n", new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                Log("settings save error " + ex.Message);
            }
        }

        private bool IsStartupEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null) return false;
                    object v = key.GetValue(RunValueName);
                    return v != null && !string.IsNullOrEmpty(v.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        private void ToggleStartup()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
                {
                    if (key == null) return;
                    if (IsStartupEnabled())
                    {
                        key.DeleteValue(RunValueName, false);
                        Log("startup disabled");
                    }
                    else
                    {
                        key.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"", RegistryValueKind.String);
                        Log("startup enabled");
                    }
                }
            }
            catch (Exception ex)
            {
                Log("startup toggle error " + ex.Message);
            }
            SyncMenu();
        }

        private void Log(string s)
        {
            if (_log == null) return;
            try
            {
                _log.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + s);
            }
            catch
            {
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializePanel();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!_testVisible)
            {
                AddTrayIcon();
            }
            RefreshList(true);
        }

        private void TimerTick()
        {
            if (!_visible || _closing) return;
            UpdateOverlayState();
            TryProgressActivation();
            RefreshList(false);
        }

        private void InitializePanel()
        {
            if (_closing) return;
            _visible = true;
            _collapsed = false;
            ClearButtonRegion();
            Opacity = PanelOpacity;
            // Brief startup grace so the first frame is visible; afterwards collapse/expand is
            // driven only by the right-edge hover zone.
            _forceExpandedUntil = DateTime.UtcNow.AddSeconds(1.5);
            Log("initialize panel");
            Show();
            AttachAppBar();
            AddTrayIcon();
            _observedForeground = IntPtr.Zero;
            _firstIndex = 0;
            _sortOnNextRefresh = true;
            _timer.Start();
            RefreshList(true);
        }

        private void AttachAppBar()
        {
            if (!_useAppBar)
            {
                _overlayMode = true;
                FallbackDock();
                return;
            }
            if (!_appBarRegistered)
            {
                Native.APPBARDATA abd = new Native.APPBARDATA();
                abd.cbSize = (uint)Marshal.SizeOf(typeof(Native.APPBARDATA));
                abd.hWnd = Handle;
                abd.uCallbackMessage = (uint)WM_APPBAR;
                UIntPtr r = Native.SHAppBarMessage(Native.ABM_NEW, ref abd);
                if (r == UIntPtr.Zero)
                {
                    Log("appbar register failed size=" + abd.cbSize + " err=" + Marshal.GetLastWin32Error() + "; using overlay fallback");
                    _overlayMode = true;
                    FallbackDock();
                    return;
                }
                _appBarRegistered = true;
                _overlayMode = false;
                _collapsed = false;
                Log("appbar registered");
            }
            DockAppBar();
        }

        private void DetachAppBar()
        {
            if (!_appBarRegistered) return;
            Native.APPBARDATA abd = new Native.APPBARDATA();
            abd.cbSize = (uint)Marshal.SizeOf(typeof(Native.APPBARDATA));
            abd.hWnd = Handle;
            Native.SHAppBarMessage(Native.ABM_REMOVE, ref abd);
            _appBarRegistered = false;
            Log("appbar removed");
        }

        private void DockAppBar()
        {
            if (!_appBarRegistered || _docking || _closing) return;
            _docking = true;
            try
            {
                Rectangle screen = Screen.PrimaryScreen.Bounds;
                Native.APPBARDATA abd = new Native.APPBARDATA();
                abd.cbSize = (uint)Marshal.SizeOf(typeof(Native.APPBARDATA));
                abd.hWnd = Handle;
                abd.uEdge = Native.ABE_RIGHT;
                abd.rc.Left = screen.Left;
                abd.rc.Top = screen.Top;
                abd.rc.Right = screen.Right;
                abd.rc.Bottom = screen.Bottom;
                Native.SHAppBarMessage(Native.ABM_QUERYPOS, ref abd);
                abd.rc.Left = abd.rc.Right - _width;
                Native.SHAppBarMessage(Native.ABM_SETPOS, ref abd);
                Rectangle final = Rectangle.FromLTRB(abd.rc.Left, abd.rc.Top, abd.rc.Right, abd.rc.Bottom);
                if (final.Width <= 0 || final.Height <= 0)
                {
                    Log("appbar returned empty rect; using overlay fallback");
                    _overlayMode = true;
                    FallbackDock();
                    return;
                }
                _overlayMode = false;
                _collapsed = false;
                Bounds = final;
                Log("appbar docked rect=" + final.X + "," + final.Y + "," + final.Width + "," + final.Height);
            }
            catch (Exception ex)
            {
                Log("dock error " + ex.Message);
            }
            finally
            {
                _docking = false;
            }
        }

        private void FallbackDock()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            _overlayRect = new Rectangle(wa.Right - _width, wa.Top, _width, wa.Bottom - wa.Top);
            _collapsed = false;
            ClearButtonRegion();
            Opacity = PanelOpacity;
            _forceExpandedUntil = DateTime.UtcNow.AddSeconds(2);
            Bounds = _overlayRect;
            Log("fallback overlay rect=" + Bounds.X + "," + Bounds.Y + "," + Bounds.Width + "," + Bounds.Height);
        }

        private void ExpandOverlay()
        {
            if (!_overlayMode || !_collapsed || _closing) return;
            _collapsed = false;
            ClearButtonRegion();
            Opacity = PanelOpacity;
            Bounds = _overlayRect;
            // Re-sort only when the panel is opened again. During one expanded session the
            // layout stays stable and switches swap the current window with the selected slot.
            DateTime nowUtc = DateTime.UtcNow;
            PruneUsageHistory(nowUtc);
            ReorderItemsByRecentUsage();
            Log("overlay expanded sortedByRecentUsage");
            RecalculateLayout();
            UpdateThumbnails();
            Invalidate();
        }

        private void CollapseOverlay()
        {
            if (_collapsed || _closing) return;
            if (_appBarRegistered) DetachAppBar();
            _overlayMode = true;
            _collapsed = true;
            _forceExpandedUntil = DateTime.MinValue;
            _hoverIndex = -1;
            Cursor = Cursors.Default;
            Opacity = 1.0;
            // The visible collapsed state is ONLY a rounded blue button. The hover trigger is
            // a narrow invisible zone on the right edge covering the middle HALF of the work area.
            int quarter = _overlayRect.Height / 4;
            int triggerTop = _overlayRect.Top + quarter;
            int triggerBottom = _overlayRect.Bottom - quarter;
            int triggerLeft = _overlayRect.Right - S(BaseTriggerWidth);
            int bw = _peekWidth;
            int bh = Math.Min(_peekHeight, Math.Max(S(48), _overlayRect.Height / 2 - S(12)));
            int bx = _overlayRect.Right - bw;
            int by = _overlayRect.Top + (_overlayRect.Height - bh) / 2;
            Bounds = new Rectangle(bx, by, bw, bh);
            ApplyButtonRegion();
            Log("overlay collapsed to blue button rect=" + bx + "," + by + "," + bw + "x" + bh + " triggerX=" + triggerLeft + ".." + _overlayRect.Right + " triggerY=" + triggerTop + ".." + triggerBottom);
            UpdateThumbnails();
            Invalidate();
        }

        private bool ForegroundOverlapsStrip()
        {
            IntPtr fg = Native.GetForegroundWindow();
            if (fg == IntPtr.Zero) return false;
            uint pid;
            Native.GetWindowThreadProcessId(fg, out pid);
            if ((int)pid == _selfPid) return false;
            Native.RECT r;
            if (!Native.GetWindowRect(fg, out r)) return false;
            Rectangle active = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
            return active.IntersectsWith(_overlayRect);
        }

        private void UpdateOverlayState()
        {
            if (!_overlayMode || _closing) return;
            DateTime now = DateTime.UtcNow;
            Point p = Cursor.Position;
            if (_collapsed)
            {
                // Invisible right-edge hot zone: middle HALF of the work area, with a narrow
                // BaseTriggerWidth band hugging the screen edge.
                int quarter = _overlayRect.Height / 4;
                int triggerTop = _overlayRect.Top + quarter;
                int triggerBottom = _overlayRect.Bottom - quarter;
                int triggerLeft = _overlayRect.Right - S(BaseTriggerWidth);
                bool inZone = p.X >= triggerLeft && p.X <= _overlayRect.Right && p.Y >= triggerTop && p.Y <= triggerBottom;
                if (now < _forceExpandedUntil || inZone) ExpandOverlay();
                return;
            }
            if (now < _forceExpandedUntil) return;
            if (Bounds.Contains(p)) return;
            if (ForegroundOverlapsStrip()) CollapseOverlay();
        }

        private void ApplyButtonRegion()
        {
            int w = Math.Max(1, ClientSize.Width);
            int h = Math.Max(1, ClientSize.Height);
            using (GraphicsPath path = RoundRect(new Rectangle(0, 0, w, h), Math.Min(w, h) / 2))
            {
                System.Drawing.Region old = Region;
                Region = new System.Drawing.Region(path);
                if (old != null) old.Dispose();
            }
        }

        private void ClearButtonRegion()
        {
            System.Drawing.Region old = Region;
            if (old != null)
            {
                Region = null;
                old.Dispose();
            }
        }

        private void SetAutoTidy(bool on)
        {
            _autoTidy = on;
            SaveSettings();
            Log("autotidy=" + on);
            if (on)
            {
                IntPtr fg = Native.GetForegroundWindow();
                if (IsTrackedForeground(fg))
                {
                    TidyOthers(fg);
                }
            }
        }

        private void TidyNow()
        {
            IntPtr fg = Native.GetForegroundWindow();
            if (_activeHwnd != IntPtr.Zero && Native.IsWindow(_activeHwnd)) TidyOthers(_activeHwnd);
            else if (IsTrackedForeground(fg)) TidyOthers(fg);
        }

        private bool IsTrackedForeground(IntPtr h)
        {
            foreach (WindowItem it in _items)
            {
                if (it.Hwnd == h) return true;
            }
            return false;
        }

        protected override void WndProc(ref Message m)
        {
            if (_taskbarCreatedMessage != 0 && (uint)m.Msg == _taskbarCreatedMessage)
            {
                Log("TaskbarCreated received; re-adding tray icon");
                _trayIconAdded = false;
                AddTrayIcon();
                return;
            }
            if (m.Msg == WM_TRAYICON)
            {
                int ev = m.LParam.ToInt32() & 0xFFFF;
                if (ev == WM_RBUTTONUP || ev == WM_CONTEXTMENU)
                {
                    try
                    {
                        // Make our process foreground so the popup menu closes reliably when
                        // clicking elsewhere and routes clicks to the menu items.
                        Native.SetForegroundWindow(Handle);
                        Log("tray menu open");
                        _menu.Show(Cursor.Position);
                    }
                    catch (Exception ex) { Log("tray menu error " + ex.Message); }
                }
                // Only right-click (Exit) is handled. Left-click and double-click do nothing.
                return;
            }
            if (m.Msg == WM_APPBAR)
            {
                int code = m.WParam.ToInt32();
                if (code == Native.ABN_POSCHANGED)
                {
                    Log("appbar poschanged");
                    if (!_docking)
                    {
                        try { BeginInvoke(new Action(delegate { DockAppBar(); })); }
                        catch { }
                    }
                }
                base.WndProc(ref m);
                return;
            }
            base.WndProc(ref m);
        }

        private static string GetWindowTitle(IntPtr hwnd)
        {
            int len = 0;
            try { len = (int)Native.SendMessage(hwnd, 0x000E /* WM_GETTEXTLENGTH */, IntPtr.Zero, IntPtr.Zero); }
            catch { len = 0; }
            if (len <= 0) len = 512;
            len = Math.Min(Math.Max(len + 1, 64), 2048);
            StringBuilder sb = new StringBuilder(len);
            Native.GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString().Trim();
        }

        private static bool TryGetProcessName(int pid, Dictionary<int, string> cache, out string name)
        {
            if (cache.TryGetValue(pid, out name)) return name != null;
            name = null;
            try
            {
                name = Process.GetProcessById(pid).ProcessName;
            }
            catch
            {
                name = null;
            }
            if (string.IsNullOrEmpty(name))
            {
                // Process.ProcessName can fail across integrity levels on .NET Framework.
                // QueryFullProcessImageName with PROCESS_QUERY_LIMITED_INFORMATION is the
                // same least-privilege route Task Manager uses, and works for normal apps.
                try
                {
                    string path = GetProcessPath(pid);
                    if (!string.IsNullOrEmpty(path)) name = Path.GetFileNameWithoutExtension(path);
                }
                catch
                {
                    name = null;
                }
            }
            cache[pid] = name;
            return name != null;
        }

        private bool IsCloaked(IntPtr hwnd)
        {
            try
            {
                int cloaked = 0;
                int hr = Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, sizeof(int));
                return hr == 0 && cloaked != 0;
            }
            catch
            {
                return false;
            }
        }

        private bool InspectWindow(IntPtr hwnd, Dictionary<int, string> procCache, out FoundWindow info)
        {
            info = null;
            if (hwnd == IntPtr.Zero || hwnd == Handle) return false;
            uint pidU;
            Native.GetWindowThreadProcessId(hwnd, out pidU);
            if (pidU == 0) return false;
            int pid = (int)pidU;
            if (pid == _selfPid) return false;
            if (!Native.IsWindowVisible(hwnd)) return Reject(hwnd, pid, "invisible");
            IntPtr owner = Native.GetWindow(hwnd, Native.GW_OWNER);
            if (owner != IntPtr.Zero) return Reject(hwnd, pid, "owned");
            int ex = Native.GetWindowLong(hwnd, Native.GWL_EXSTYLE);
            if ((ex & Native.WS_EX_TOOLWINDOW) != 0) return Reject(hwnd, pid, "toolwindow ex=0x" + ex.ToString("X"));
            if ((ex & Native.WS_EX_NOACTIVATE) != 0) return Reject(hwnd, pid, "noactivate ex=0x" + ex.ToString("X"));
            if (IsCloaked(hwnd)) return Reject(hwnd, pid, "cloaked");
            string title = GetWindowTitle(hwnd);
            if (title.Length == 0) return Reject(hwnd, pid, "notitle");
            string pname;
            if (!TryGetProcessName(pid, procCache, out pname)) return Reject(hwnd, pid, "noname");
            if (_onlyProcesses.Count > 0 && !_onlyProcesses.Contains(pname)) return Reject(hwnd, pid, "scope " + pname);
            info = new FoundWindow();
            info.Hwnd = hwnd;
            info.Pid = pid;
            info.Title = title;
            info.ProcessName = pname;
            return true;
        }

        private bool Reject(IntPtr hwnd, int pid, string reason)
        {
            if (_log != null && _diagSkipped.Add(hwnd))
            {
                Log("skip hwnd=" + hwnd + " pid=" + pid + " reason=" + reason);
            }
            return false;
        }

        private static Bitmap TryGetWindowIcon(IntPtr hwnd, int pid)
        {
            try
            {
                IntPtr hIcon = IntPtr.Zero;
                hIcon = Native.SendMessage(hwnd, Native.WM_GETICON, new IntPtr(1), IntPtr.Zero);
                if (hIcon == IntPtr.Zero) hIcon = Native.SendMessage(hwnd, Native.WM_GETICON, new IntPtr(2), IntPtr.Zero);
                if (hIcon == IntPtr.Zero) hIcon = Native.SendMessage(hwnd, Native.WM_GETICON, IntPtr.Zero, IntPtr.Zero);
                if (hIcon != IntPtr.Zero)
                {
                    using (Icon ic = Icon.FromHandle(hIcon))
                    {
                        return ic.ToBitmap();
                    }
                }
            }
            catch
            {
            }
            try
            {
                string path = GetProcessPath(pid);
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    using (Icon ic = Icon.ExtractAssociatedIcon(path))
                    {
                        if (ic != null) return ic.ToBitmap();
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        private static string GetProcessPath(int pid)
        {
            IntPtr h = Native.OpenProcess(Native.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
            if (h == IntPtr.Zero) return null;
            try
            {
                StringBuilder sb = new StringBuilder(1024);
                int size = sb.Capacity;
                if (Native.QueryFullProcessImageName(h, 0, sb, ref size)) return sb.ToString();
                return null;
            }
            finally
            {
                Native.CloseHandle(h);
            }
        }

        private bool MoveToFront(IntPtr hwnd)
        {
            int idx = _mru.IndexOf(hwnd);
            if (idx == 0) return false;
            if (idx > 0) _mru.RemoveAt(idx);
            _mru.Insert(0, hwnd);
            return true;
        }

        private void ReorderItemsFromMru()
        {
            List<WindowItem> sorted = new List<WindowItem>(_items.Count);
            for (int i = 0; i < _mru.Count; i++)
            {
                for (int j = 0; j < _items.Count; j++)
                {
                    if (_items[j].Hwnd == _mru[i])
                    {
                        sorted.Add(_items[j]);
                        break;
                    }
                }
            }
            _items.Clear();
            _items.AddRange(sorted);
        }

        private void SwapItemPositions(IntPtr a, IntPtr b)
        {
            if (a == IntPtr.Zero || b == IntPtr.Zero || a == b) return;
            int ia = -1;
            int ib = -1;
            for (int i = 0; i < _items.Count && (ia < 0 || ib < 0); i++)
            {
                if (_items[i].Hwnd == a) ia = i;
                else if (_items[i].Hwnd == b) ib = i;
            }
            if (ia < 0 || ib < 0) return;
            WindowItem temp = _items[ia];
            _items[ia] = _items[ib];
            _items[ib] = temp;
        }

        private void RecordUsage(IntPtr hwnd, DateTime nowUtc)
        {
            if (hwnd == IntPtr.Zero) return;
            List<DateTime> times;
            if (!_usageHistory.TryGetValue(hwnd, out times))
            {
                times = new List<DateTime>();
                _usageHistory[hwnd] = times;
            }
            times.Add(nowUtc);
        }

        private bool PruneUsageHistory(DateTime nowUtc)
        {
            if (_usageHistory.Count == 0) return false;
            DateTime cutoff = nowUtc.AddMinutes(-_recentUsageMinutes);
            List<IntPtr> emptyKeys = null;
            bool removed = false;
            foreach (KeyValuePair<IntPtr, List<DateTime>> pair in _usageHistory)
            {
                List<DateTime> times = pair.Value;
                int drop = 0;
                while (drop < times.Count && times[drop] <= cutoff) drop++;
                if (drop > 0)
                {
                    times.RemoveRange(0, drop);
                    removed = true;
                }
                if (times.Count == 0)
                {
                    if (emptyKeys == null) emptyKeys = new List<IntPtr>();
                    emptyKeys.Add(pair.Key);
                }
            }
            if (emptyKeys != null)
            {
                for (int i = 0; i < emptyKeys.Count; i++) _usageHistory.Remove(emptyKeys[i]);
            }
            return removed;
        }

        private int RecentUsageCount(IntPtr hwnd)
        {
            List<DateTime> times;
            return _usageHistory.TryGetValue(hwnd, out times) ? times.Count : 0;
        }

        private void ReorderItemsByRecentUsage()
        {
            if (_usageHistory.Count == 0)
            {
                ReorderItemsFromMru();
                return;
            }
            Dictionary<IntPtr, int> mruIndex = new Dictionary<IntPtr, int>(_mru.Count);
            for (int i = 0; i < _mru.Count; i++) mruIndex[_mru[i]] = i;
            List<IntPtr> before = new List<IntPtr>(_items.Count);
            for (int i = 0; i < _items.Count; i++) before.Add(_items[i].Hwnd);
            _items.Sort(delegate(WindowItem a, WindowItem b)
            {
                int ca = RecentUsageCount(a.Hwnd);
                int cb = RecentUsageCount(b.Hwnd);
                if (ca != cb) return cb.CompareTo(ca);
                int ia, ib;
                if (!mruIndex.TryGetValue(a.Hwnd, out ia)) ia = int.MaxValue;
                if (!mruIndex.TryGetValue(b.Hwnd, out ib)) ib = int.MaxValue;
                if (ia != ib) return ia.CompareTo(ib);
                return a.Hwnd.ToInt64().CompareTo(b.Hwnd.ToInt64());
            });
            bool changed = false;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Hwnd != before[i])
                {
                    changed = true;
                    break;
                }
            }
            if (changed && _log != null)
            {
                StringBuilder sb = new StringBuilder("usage order window=");
                sb.Append(_recentUsageMinutes).Append("min:");
                for (int i = 0; i < _items.Count; i++)
                {
                    sb.Append(' ').Append(_items[i].ProcessName).Append('(').Append(RecentUsageCount(_items[i].Hwnd)).Append(')');
                }
                Log(sb.ToString());
            }
        }

        private void RefreshList(bool forceLayout)
        {
            if (_refreshing) return;
            _refreshing = true;
            bool dirty = forceLayout;
            bool resetScroll = false;
            DateTime nowUtc = DateTime.UtcNow;
            try
            {
                Dictionary<IntPtr, FoundWindow> found = new Dictionary<IntPtr, FoundWindow>();
                List<IntPtr> enumOrder = new List<IntPtr>();
                Dictionary<int, string> procCache = new Dictionary<int, string>();
                int enumTotal = 0;
                Native.EnumWindows(delegate(IntPtr h, IntPtr l)
                {
                    enumTotal++;
                    FoundWindow info;
                    if (InspectWindow(h, procCache, out info))
                    {
                        found[h] = info;
                        enumOrder.Add(h);
                    }
                    return true;
                }, IntPtr.Zero);
                if (_log != null && found.Count != _lastDiagFound)
                {
                    _lastDiagFound = found.Count;
                    Log("scan total=" + enumTotal + " eligible=" + found.Count);
                }

                Dictionary<IntPtr, WindowItem> map = new Dictionary<IntPtr, WindowItem>();
                for (int i = _items.Count - 1; i >= 0; i--)
                {
                    WindowItem it = _items[i];
                    if (!found.ContainsKey(it.Hwnd))
                    {
                        UnregisterThumb(it);
                        _usageHistory.Remove(it.Hwnd);
                        Log("window removed pid=" + it.Pid + " proc=" + it.ProcessName);
                        it.Dispose();
                        _items.RemoveAt(i);
                        dirty = true;
                    }
                    else
                    {
                        map[it.Hwnd] = it;
                    }
                }

                for (int i = 0; i < enumOrder.Count; i++)
                {
                    IntPtr h = enumOrder[i];
                    FoundWindow info = found[h];
                    WindowItem it;
                    if (map.TryGetValue(h, out it))
                    {
                        if (it.Title != info.Title)
                        {
                            it.Title = info.Title;
                            dirty = true;
                        }
                    }
                    else
                    {
                        it = new WindowItem(h, info.Pid, info.Title, info.ProcessName);
                        it.Icon = TryGetWindowIcon(h, info.Pid);
                        map[h] = it;
                        _items.Add(it);
                        dirty = true;
                        Log("window added pid=" + info.Pid + " proc=" + info.ProcessName);
                    }
                    bool min = Native.IsIconic(h);
                    if (it.Minimized != min)
                    {
                        it.Minimized = min;
                        dirty = true;
                    }
                }

                for (int i = _mru.Count - 1; i >= 0; i--)
                {
                    if (!found.ContainsKey(_mru[i]))
                    {
                        _mru.RemoveAt(i);
                        dirty = true;
                    }
                }

                IntPtr fg = Native.GetForegroundWindow();
                IntPtr previousActive = _activeHwnd;
                bool fgEligible = found.ContainsKey(fg);
                bool fgChanged = fg != _observedForeground;
                if (fgChanged)
                {
                    _observedForeground = fg;
                    if (fgEligible)
                    {
                        resetScroll = true;
                        dirty = true;
                    }
                    else if (_activeHwnd != IntPtr.Zero)
                    {
                        _activeHwnd = IntPtr.Zero;
                        dirty = true;
                    }
                }
                if (fgEligible)
                {
                    // A freshly opened window often owns the foreground before it is eligible
                    // here (its title, visibility or cloaking state is still settling). The raw
                    // foreground transition above has then already been consumed, so staging
                    // and auto-tidy must also run when an eligible foreground is promoted later.
                    bool promoted = _activeHwnd != fg;
                    if (fgChanged || promoted)
                    {
                        MoveToFront(fg);
                        RecordUsage(fg, nowUtc);
                        if (promoted && previousActive != IntPtr.Zero && previousActive != fg)
                        {
                            SwapItemPositions(previousActive, fg);
                        }
                        resetScroll = true;
                        dirty = true;
                        Log("foreground pid=" + ((uint)found[fg].Pid).ToString(CultureInfo.InvariantCulture) + " proc=" + found[fg].ProcessName
                            + (fgChanged ? string.Empty : " (became eligible)"));
                        if (promoted)
                        {
                            _activeHwnd = fg;
                        }
                        if (_autoTidy && _visible) TidyOthers(fg);
                    }
                    else if (!_mru.Contains(fg))
                    {
                        MoveToFront(fg);
                        resetScroll = true;
                        dirty = true;
                    }
                }
                else if (_activeHwnd != IntPtr.Zero && !found.ContainsKey(_activeHwnd))
                {
                    _activeHwnd = IntPtr.Zero;
                    dirty = true;
                }

                if (fgEligible)
                {
                    for (int i = 0; i < _items.Count; i++)
                    {
                        if (_items[i].Hwnd == fg && !_items[i].EverForeground)
                        {
                            _items[i].EverForeground = true;
                            _items[i].ActiveSinceUtc = nowUtc;
                            dirty = true;
                        }
                    }
                }

                for (int i = 0; i < enumOrder.Count; i++)
                {
                    if (!_mru.Contains(enumOrder[i]))
                    {
                        _mru.Add(enumOrder[i]);
                        dirty = true;
                    }
                }

                if (PruneUsageHistory(nowUtc)) dirty = true;
                if (dirty)
                {
                    if (_sortOnNextRefresh)
                    {
                        _sortOnNextRefresh = false;
                        ReorderItemsByRecentUsage();
                    }
                    if (resetScroll) _firstIndex = 0;
                    RecalculateLayout();
                    UpdateThumbnails();
                    Invalidate();
                }
                MaybeCaptureActiveSnapshot();
            }
            catch (Exception ex)
            {
                Log("refresh error " + ex.Message);
            }
            finally
            {
                _refreshing = false;
            }
        }

        private void TidyOthers(IntPtr keep)
        {
            if (keep == IntPtr.Zero || !Native.IsWindow(keep)) return;
            int count = 0;
            int others = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                WindowItem it = _items[i];
                if (it.Hwnd == keep) continue;
                others++;
                if (Native.IsIconic(it.Hwnd)) continue;
                bool ok = Native.ShowWindowAsync(it.Hwnd, Native.SW_MINIMIZE);
                if (!ok)
                {
                    // Non-blocking fallback for windows whose thread is busy or is a different
                    // Win32 subsystem: post the standard minimize system command directly.
                    ok = Native.PostMessage(it.Hwnd, 0x0112 /* WM_SYSCOMMAND */, new IntPtr(0xF020 /* SC_MINIMIZE */), IntPtr.Zero);
                }
                Log("tuck pid=" + it.Pid + " ok=" + ok);
                if (ok) count++;
            }
            Log("tidy minimized=" + count + " others=" + others);
        }

        private void ActivateWindow(IntPtr target)
        {
            if (target == IntPtr.Zero || !Native.IsWindow(target)) return;
            if (_pendingTarget != IntPtr.Zero)
            {
                Log("activate ignored (previous switch still settling)");
                return;
            }
            try
            {
                _pendingTarget = target;
                _pendingTucked = false;
                _pendingRestoreFallbackPosted = false;
                _pendingStartUtc = DateTime.UtcNow;
                _pendingDeadlineUtc = DateTime.UtcNow.AddSeconds(8);
                Log("activate requested pid=" + ((uint)GetPid(target)).ToString(CultureInfo.InvariantCulture));
                // Never block the UI thread with synchronous ShowWindow or Sleep loops:
                // some apps can be slow to restore. ShowWindowAsync asks the target to restore,
                // and TimerTick drives the foreground hand-over in small non-blocking steps.
                if (Native.IsIconic(target))
                {
                    bool ok = Native.ShowWindowAsync(target, Native.SW_RESTORE);
                    if (!ok)
                    {
                        _pendingRestoreFallbackPosted = Native.PostMessage(target, 0x0112 /* WM_SYSCOMMAND */, new IntPtr(0xF120 /* SC_RESTORE */), IntPtr.Zero);
                    }
                    Log("restore requested ok=" + ok + " fallbackPosted=" + _pendingRestoreFallbackPosted);
                }
                else
                {
                    Native.ShowWindowAsync(target, Native.SW_SHOW);
                }
                Native.BringWindowToTop(target);
                Native.SetForegroundWindow(target);
                // Usually a restored window is ready a moment later; process the first step
                // immediately and let subsequent timer ticks finish slow restores.
                TryProgressActivation();
            }
            catch (Exception ex)
            {
                Log("activate error " + ex.Message);
                _pendingTarget = IntPtr.Zero;
            }
        }

        private void TryProgressActivation()
        {
            IntPtr target = _pendingTarget;
            if (target == IntPtr.Zero) return;
            try
            {
                if (!Native.IsWindow(target))
                {
                    _pendingTarget = IntPtr.Zero;
                    return;
                }
                bool iconic = Native.IsIconic(target);
                if (!iconic)
                {
                    if (!_pendingTucked)
                    {
                        // Tuck old stages first. Minimizing the old foreground window lets
                        // Windows naturally hand foreground activation to the restored target.
                        _pendingTucked = true;
                        TidyOthers(target);
                    }
                    IntPtr fgNow = Native.GetForegroundWindow();
                    if (fgNow != target)
                    {
                        Native.BringWindowToTop(target);
                        Native.SetForegroundWindow(target);
                        fgNow = Native.GetForegroundWindow();
                        if (fgNow != target) Native.SwitchToThisWindow(target, true);
                    }
                }
                else if (!_pendingRestoreFallbackPosted && (DateTime.UtcNow - _pendingStartUtc).TotalMilliseconds > 500)
                {
                    // Some slow apps ignore the first async restore request. A posted
                    // SC_RESTORE is handled by their message loop as soon as it is responsive.
                    _pendingRestoreFallbackPosted = Native.PostMessage(target, 0x0112 /* WM_SYSCOMMAND */, new IntPtr(0xF120 /* SC_RESTORE */), IntPtr.Zero);
                    Log("restore fallback posted=" + _pendingRestoreFallbackPosted);
                }
                IntPtr now = Native.GetForegroundWindow();
                if (now == target)
                {
                    Log("activate result fgMatches=True");
                    DateTime nowUtc = DateTime.UtcNow;
                    IntPtr previousActive = _activeHwnd;
                    _pendingTarget = IntPtr.Zero;
                    _activeHwnd = target;
                    _observedForeground = target;
                    if (!_pendingTucked)
                    {
                        _pendingTucked = true;
                        TidyOthers(target);
                    }
                    MoveToFront(target);
                    RecordUsage(target, nowUtc);
                    PruneUsageHistory(nowUtc);
                    if (previousActive != IntPtr.Zero && previousActive != target)
                    {
                        SwapItemPositions(previousActive, target);
                    }
                    _firstIndex = 0;
                    for (int i = 0; i < _items.Count; i++)
                    {
                        if (_items[i].Hwnd == target)
                        {
                            _items[i].EverForeground = true;
                            _items[i].ActiveSinceUtc = nowUtc;
                            _items[i].Minimized = false;
                            break;
                        }
                    }
                    RecalculateLayout();
                    UpdateThumbnails();
                    Invalidate();
                    return;
                }
                if (DateTime.UtcNow >= _pendingDeadlineUtc)
                {
                    Log("activate result fgMatches=False restored=" + !iconic);
                    _pendingTarget = IntPtr.Zero;
                    Invalidate();
                }
            }
            catch (Exception ex)
            {
                Log("activate progress error " + ex.Message);
                _pendingTarget = IntPtr.Zero;
            }
        }

        private static int GetPid(IntPtr hwnd)
        {
            uint pid;
            Native.GetWindowThreadProcessId(hwnd, out pid);
            return (int)pid;
        }

        private void RecalculateLayout()
        {
            if (_collapsed) return;
            int viewH = Math.Max(1, ClientSize.Height - _listTop - _bottomPad);
            int fitting = Math.Max(1, (viewH + _cardGap) / (_cardHeight + _cardGap));
            // Only one page is shown: at most six non-current windows, no scrolling/paging.
            _capacity = Math.Min(MaxVisibleItems, fitting);
            _maxFirstIndex = 0;
            _firstIndex = 0;
            int cardW = ClientSize.Width - _cardMarginX * 2;
            _display.Clear();
            for (int i = 0; i < _items.Count; i++)
            {
                WindowItem it = _items[i];
                it.ShownInStrip = false;
                it.CardRect = Rectangle.Empty;
                it.ThumbRect = Rectangle.Empty;
            }
            for (int i = 0; i < _items.Count && _display.Count < _capacity; i++)
            {
                WindowItem it = _items[i];
                // The window currently on stage is intentionally not listed; the list contains
                // the other recently used windows waiting backstage.
                if (it.Hwnd == _activeHwnd) continue;
                int slot = _display.Count;
                int y = _listTop + slot * (_cardHeight + _cardGap);
                it.CardRect = new Rectangle(_cardMarginX, y, cardW, _cardHeight);
                int tw = cardW - _cardPad * 2;
                it.ThumbRect = new Rectangle(it.CardRect.X + _cardPad, y + _cardPad, tw, _thumbHeight);
                it.ShownInStrip = true;
                _display.Add(it);
            }
        }

        private void UpdateThumbnails()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                WindowItem it = _items[i];
                bool want = _visible && !_closing && !_collapsed && it.ShownInStrip && Native.IsWindow(it.Hwnd)
                    && !it.Minimized && !Native.IsIconic(it.Hwnd);
                if (it.Thumb == IntPtr.Zero && want && !it.ThumbFailed)
                {
                    try
                    {
                        IntPtr thumb;
                        int hr = Native.DwmRegisterThumbnail(Handle, it.Hwnd, out thumb);
                        if (hr == 0 && thumb != IntPtr.Zero)
                        {
                            it.Thumb = thumb;
                            Log("thumb registered pid=" + it.Pid + " proc=" + it.ProcessName);
                        }
                        else
                        {
                            it.ThumbFailed = true;
                            Log("thumb register failed hr=0x" + hr.ToString("X8", CultureInfo.InvariantCulture) + " proc=" + it.ProcessName);
                        }
                    }
                    catch (Exception ex)
                    {
                        it.ThumbFailed = true;
                        Log("thumb register error " + ex.Message);
                    }
                }
                if (it.Thumb != IntPtr.Zero)
                {
                    try
                    {
                        Native.DWM_THUMBNAIL_PROPERTIES p = new Native.DWM_THUMBNAIL_PROPERTIES();
                        p.dwFlags = Native.DWM_TNP_RECTDESTINATION | Native.DWM_TNP_VISIBLE | Native.DWM_TNP_OPACITY | Native.DWM_TNP_SOURCECLIENTAREAONLY;
                        p.rcDestination.Left = it.ThumbRect.Left;
                        p.rcDestination.Top = it.ThumbRect.Top;
                        p.rcDestination.Right = it.ThumbRect.Right;
                        p.rcDestination.Bottom = it.ThumbRect.Bottom;
                        p.opacity = 255;
                        p.fVisible = want;
                        p.fSourceClientAreaOnly = true;
                        int updateHr = Native.DwmUpdateThumbnailProperties(it.Thumb, ref p);
                        it.ThumbShowing = want && updateHr == 0;
                    }
                    catch (Exception ex)
                    {
                        it.ThumbShowing = false;
                        Log("thumb update error " + ex.Message);
                    }
                }
                else
                {
                    it.ThumbShowing = false;
                }
            }
        }

        private void MaybeCaptureActiveSnapshot()
        {
            if (!_visible || _closing || _activeHwnd == IntPtr.Zero) return;
            if (Native.GetForegroundWindow() != _activeHwnd) return;
            WindowItem active = null;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Hwnd == _activeHwnd)
                {
                    active = _items[i];
                    break;
                }
            }
            if (active == null || active.Minimized || Native.IsIconic(active.Hwnd)) return;
            DateTime now = DateTime.UtcNow;
            if (active.ActiveSinceUtc == DateTime.MinValue) active.ActiveSinceUtc = now;
            // Give a just-activated window a moment to paint before taking its still image.
            if ((now - active.ActiveSinceUtc).TotalMilliseconds < 350) return;
            if (active.Snapshot != null && (now - active.LastSnapshotUtc).TotalSeconds < 2.5) return;
            CaptureSnapshot(active, now);
        }

        private void CaptureSnapshot(WindowItem it, DateTime now)
        {
            try
            {
                Native.RECT rr;
                int hr = Native.DwmGetWindowAttributeRect(it.Hwnd, 9 /* DWMWA_EXTENDED_FRAME_BOUNDS */, out rr, Marshal.SizeOf(typeof(Native.RECT)));
                if (hr != 0 || rr.Right <= rr.Left || rr.Bottom <= rr.Top)
                {
                    if (!Native.GetWindowRect(it.Hwnd, out rr)) return;
                }
                Rectangle winRect = Rectangle.FromLTRB(rr.Left, rr.Top, rr.Right, rr.Bottom);
                if (winRect.Width < S(120) || winRect.Height < S(80)) return;
                // When AppBar registration is unavailable the strip temporarily overlays a maximized
                // window. Do not capture our own overlay pixels into that window's cached preview.
                if (_overlayMode && !_collapsed && winRect.IntersectsWith(_overlayRect)) return;
                Rectangle clip = Rectangle.Intersect(winRect, SystemInformation.VirtualScreen);
                if (clip.Width <= 0 || clip.Height <= 0) return;

                int thumbW = _width - _cardMarginX * 2 - _cardPad * 2;
                if (thumbW <= 0) return;
                int sw = Math.Min(480, thumbW * 2);
                int sh = Math.Max(1, (int)Math.Round(_thumbHeight * (double)sw / thumbW));
                Bitmap small = new Bitmap(sw, sh, PixelFormat.Format32bppPArgb);
                try
                {
                    using (Bitmap full = new Bitmap(winRect.Width, winRect.Height, PixelFormat.Format32bppPArgb))
                    {
                        using (Graphics fg = Graphics.FromImage(full))
                        {
                            fg.CopyFromScreen(clip.Left, clip.Top, clip.Left - winRect.Left, clip.Top - winRect.Top, clip.Size, CopyPixelOperation.SourceCopy);
                        }
                        using (Graphics g = Graphics.FromImage(small))
                        {
                            g.CompositingMode = CompositingMode.SourceCopy;
                            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.DrawImage(full, new Rectangle(0, 0, sw, sh), 0, 0, full.Width, full.Height, GraphicsUnit.Pixel);
                        }
                    }
                    Bitmap old = it.Snapshot;
                    it.Snapshot = small;
                    it.LastSnapshotUtc = now;
                    small = null;
                    if (old != null) old.Dispose();
                    if (!it.ThumbShowing) Invalidate(it.CardRect);
                }
                finally
                {
                    if (small != null) small.Dispose();
                }
            }
            catch (Exception ex)
            {
                it.LastSnapshotUtc = now;
                Log("snapshot error " + ex.Message);
            }
        }

        private void UnregisterThumb(WindowItem it)
        {
            if (it.Thumb != IntPtr.Zero)
            {
                try { Native.DwmUnregisterThumbnail(it.Thumb); }
                catch { }
                it.Thumb = IntPtr.Zero;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_fontHeader == null) return;
            if (_collapsed)
            {
                Invalidate();
                return;
            }
            RecalculateLayout();
            UpdateThumbnails();
            Invalidate();
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            if (radius <= 0 || r.Width <= 0 || r.Height <= 0)
            {
                p.AddRectangle(r);
                return p;
            }
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void FillRound(Graphics g, Rectangle r, int radius, Color c)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (GraphicsPath p = RoundRect(r, radius))
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillPath(b, p);
            }
        }

        private void DrawRoundOutline(Graphics g, Rectangle r, int radius, Color c, float width)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (GraphicsPath p = RoundRect(r, radius))
            using (Pen pen = new Pen(c, width))
            {
                g.DrawPath(pen, p);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(_cBg);

            try
            {
                if (_collapsed)
                {
                    DrawPeek(g);
                    return;
                }
                DrawHeader(g);
                if (_display.Count == 0)
                {
                    DrawEmpty(g);
                }
                else
                {
                    for (int i = 0; i < _display.Count; i++)
                    {
                        DrawCard(g, _display[i], i);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("paint error " + ex.Message);
            }
        }

        private void DrawHeader(Graphics g)
        {
            // Accent marker + title + count.
            Rectangle marker = new Rectangle(S(13), (int)((_headerHeight - S(16)) / 2f), S(3), S(16));
            FillRound(g, marker, S(2), _cAccent);
            using (SolidBrush tb = new SolidBrush(_cText))
            {
                g.DrawString("窗口", _fontHeader, tb, S(23), (_headerHeight - _fontHeader.GetHeight(g)) / 2f - S(1));
            }
            int others = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Hwnd != _activeHwnd) others++;
            }
            if (others > 0)
            {
                string cnt = _display.Count.ToString(CultureInfo.InvariantCulture);
                if (others > _display.Count) cnt += "+";
                SizeF sz = g.MeasureString(cnt, _fontSmall);
                using (SolidBrush db = new SolidBrush(_cTextDim))
                {
                    g.DrawString(cnt, _fontSmall, db, S(23) + S(48), (_headerHeight - sz.Height) / 2f + S(2));
                }
            }
            // Hair-line under the header.
            using (Pen sep = new Pen(Color.FromArgb(34, 42, 56), 1f))
            {
                g.DrawLine(sep, S(10), _headerHeight, ClientSize.Width - S(10), _headerHeight);
            }
        }

        private void DrawPeek(Graphics g)
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            // The collapsed window IS the blue button: no dark backing strip or frame.
            using (SolidBrush bg = new SolidBrush(_cAccent))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }
            int inset = Math.Max(1, S(1));
            using (Pen gloss = new Pen(Color.FromArgb(88, 255, 255, 255), Math.Max(1f, S(1.1f))))
            {
                DrawRoundOutline(g, new Rectangle(inset, inset, w - inset * 2 - 1, h - inset * 2 - 1), Math.Max(1, Math.Min(w, h) / 2 - inset), gloss.Color, gloss.Width);
            }
            if (w < S(10)) return;
            using (Pen arrow = new Pen(Color.FromArgb(242, 250, 253, 255), Math.Max(2f, S(2.4f))))
            {
                arrow.StartCap = LineCap.Round;
                arrow.EndCap = LineCap.Round;
                arrow.LineJoin = LineJoin.Round;
                int cx = w / 2 + S(1);
                int cy = h / 2;
                int dx = S(3);
                int dy = S(8);
                g.DrawLines(arrow, new Point[]
                {
                    new Point(cx + dx, cy - dy),
                    new Point(cx - dx, cy),
                    new Point(cx + dx, cy + dy)
                });
            }
        }

        private void DrawEmpty(Graphics g)
        {
            int cy = _headerHeight + Math.Min(S(170), (ClientSize.Height - _headerHeight) / 3);
            int cx = ClientSize.Width / 2;
            // Simple stacked-window glyph.
            Color outline = Color.FromArgb(72, 86, 110);
            using (Pen p = new Pen(outline, S(1.6f)))
            {
                p.LineJoin = LineJoin.Round;
                Rectangle back = new Rectangle(cx - S(20), cy - S(28), S(34), S(24));
                Rectangle front = new Rectangle(cx - S(12), cy - S(14), S(38), S(28));
                using (SolidBrush fill = new SolidBrush(_cBg))
                {
                    using (GraphicsPath pb = RoundRect(back, S(5)))
                    {
                        g.FillPath(fill, pb);
                        g.DrawPath(p, pb);
                    }
                    using (GraphicsPath pf = RoundRect(front, S(5)))
                    {
                        g.FillPath(fill, pf);
                        g.DrawPath(p, pf);
                    }
                }
                using (SolidBrush ab = new SolidBrush(_cAccent))
                {
                    g.FillRectangle(ab, new Rectangle(front.X + S(3), front.Y + S(3), front.Width - S(6), S(3)));
                }
            }
            string t1 = "暂无其他窗口";
            string t2 = "其他窗口会显示在这里";
            SizeF s1 = g.MeasureString(t1, _fontEmpty);
            SizeF s2 = g.MeasureString(t2, _fontSmall);
            using (SolidBrush b1 = new SolidBrush(_cText))
            using (SolidBrush b2 = new SolidBrush(_cTextDim))
            {
                g.DrawString(t1, _fontEmpty, b1, cx - s1.Width / 2f, cy + S(30));
                g.DrawString(t2, _fontSmall, b2, cx - s2.Width / 2f, cy + S(30) + s1.Height + S(2));
            }
        }

        private void DrawCard(Graphics g, WindowItem it, int index)
        {
            Rectangle r = it.CardRect;
            if (r.IsEmpty) return;
            bool active = it.Hwnd == _activeHwnd;
            bool hover = index == _hoverIndex;
            int radius = S(BaseRounded);
            Color bg = active ? _cCardActive : (hover ? _cCardHover : _cCard);
            FillRound(g, r, radius, bg);
            if (active)
            {
                DrawRoundOutline(g, new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1), radius, Color.FromArgb(118, _cAccent), Math.Max(1f, S(1.3f)));
            }
            else if (hover)
            {
                DrawRoundOutline(g, new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1), radius, Color.FromArgb(38, 53, 75, 93), 1f);
            }

            Rectangle tr = it.ThumbRect;
            using (SolidBrush sb = new SolidBrush(_cThumbBack))
            {
                g.FillRectangle(sb, tr);
            }
            bool live = it.ThumbShowing;
            if (!live)
            {
                if (it.Snapshot != null)
                {
                    try
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(it.Snapshot, tr);
                    }
                    catch
                    {
                        DrawThumbPlaceholder(g, it, tr);
                    }
                }
                else
                {
                    DrawThumbPlaceholder(g, it, tr);
                }
            }
            using (Pen edge = new Pen(Color.FromArgb(20, 255, 255, 255), 1f))
            {
                // Decorative corner brackets make the preview feel framed without a heavy border.
                int len = S(8);
                int x0 = tr.Left;
                int y0 = tr.Top;
                int x1 = tr.Right - 1;
                int y1 = tr.Bottom - 1;
                g.DrawLine(edge, x0, y0, x0 + len, y0);
                g.DrawLine(edge, x0, y0, x0, y0 + len);
                g.DrawLine(edge, x1, y1, x1 - len, y1);
                g.DrawLine(edge, x1, y1, x1, y1 - len);
            }

            // Title row: small icon + single-line ellipsized title.
            int titleTop = tr.Bottom + S(2);
            int titleH = r.Bottom - titleTop;
            int iconSize = S(16);
            int iconX = r.X + S(9);
            int iconY = titleTop + (titleH - iconSize) / 2;
            if (it.Icon != null)
            {
                try { g.DrawImage(it.Icon, new Rectangle(iconX, iconY, iconSize, iconSize)); }
                catch { }
            }
            else
            {
                FillRound(g, new Rectangle(iconX, iconY, iconSize, iconSize), S(3), _cAccent);
            }
            Rectangle textRect = new Rectangle(iconX + iconSize + S(6), titleTop, r.Right - (iconX + iconSize + S(6)) - S(8), titleH);
            Color fg = active ? Color.White : Color.FromArgb(214, 222, 236);
            TextRenderer.DrawText(g, it.Title ?? string.Empty, _fontCard, textRect, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        private void DrawThumbPlaceholder(Graphics g, WindowItem it, Rectangle tr)
        {
            if (it.Icon != null)
            {
                int isz = S(40);
                int ix = tr.X + (tr.Width - isz) / 2;
                int iy = tr.Y + (tr.Height - isz) / 2;
                try
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(it.Icon, new Rectangle(ix, iy, isz, isz));
                }
                catch { }
            }
            else
            {
                string initial = "?";
                if (!string.IsNullOrEmpty(it.Title)) initial = it.Title.Substring(0, 1).ToUpperInvariant();
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(104, 128, 162)))
                    {
                        RectangleF rf = new RectangleF(tr.X, tr.Y, tr.Width, tr.Height);
                        g.DrawString(initial, _fontHeader, b, rf, sf);
                    }
                }
            }
        }

        private void DrawScrollbar(Graphics g)
        {
            if (_maxFirstIndex <= 0) return;
            int trackW = S(3);
            int x = ClientSize.Width - S(3) - trackW;
            int trackTop = _listTop + S(2);
            int trackBottom = _listTop + _capacity * (_cardHeight + _cardGap) - _cardGap;
            int trackH = Math.Max(1, trackBottom - trackTop);
            FillRound(g, new Rectangle(x, trackTop, trackW, trackH), trackW, Color.FromArgb(31, 38, 51));
            float visibleFrac = (float)_capacity / (float)Math.Max(_capacity, _items.Count);
            int thumbH = Math.Max(S(26), (int)(trackH * visibleFrac));
            int room = Math.Max(1, trackH - thumbH);
            int thumbY = trackTop + (int)(room * ((float)_firstIndex / (float)_maxFirstIndex));
            FillRound(g, new Rectangle(x, thumbY, trackW, thumbH), trackW, Color.FromArgb(90, 112, 146));
        }

        private int HitIndex(Point p)
        {
            if (p.X < _cardMarginX || p.X > ClientSize.Width - _cardMarginX || p.Y < _listTop) return -1;
            for (int i = 0; i < _display.Count; i++)
            {
                if (_display[i].CardRect.Contains(p)) return i;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hi = HitIndex(e.Location);
            if (hi != _hoverIndex)
            {
                _hoverIndex = hi;
                Cursor = hi >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverIndex >= 0)
            {
                _hoverIndex = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = HitIndex(e.Location);
            if (idx >= 0 && idx < _display.Count)
            {
                IntPtr target = _display[idx].Hwnd;
                ActivateWindow(target);
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            // Single-page list: the wheel has nothing to scroll.
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _closing = true;
            _timer.Stop();
            DetachAppBar();
            for (int i = 0; i < _items.Count; i++)
            {
                UnregisterThumb(_items[i]);
                _items[i].Dispose();
            }
            _items.Clear();
            RemoveTrayIcon();
            if (_trayIcon != null)
            {
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            if (_windowIcon != null)
            {
                _windowIcon.Dispose();
                _windowIcon = null;
            }
            if (_menu != null)
            {
                _menu.Dispose();
                _menu = null;
            }
            Log("exit");
            if (_log != null)
            {
                try { _log.Dispose(); } catch { }
                _log = null;
            }
            base.OnFormClosing(e);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\WinStageManager.SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    // Single instance only; a second launch simply exits.
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e)
                {
                    try
                    {
                        File.AppendAllText(Path.Combine(Path.GetTempPath(), "WinStageManager-error.log"),
                            DateTime.Now.ToString("s", CultureInfo.InvariantCulture) + " " + e.Exception + Environment.NewLine);
                    }
                    catch { }
                };
                Application.Run(new StageForm(args));
            }
        }
    }
}
