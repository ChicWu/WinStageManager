using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinStageManagerTest
{
    internal sealed class DemoForm : Form
    {
        private readonly Label _clock;
        private readonly string _name;
        private int _ticks;

        public DemoForm(string name, string title, Color back, int x, int y)
        {
            _name = name;
            Text = title;
            BackColor = back;
            ForeColor = Color.White;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(x, y);
            ClientSize = new Size(620, 390);
            MinimumSize = new Size(420, 260);
            Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular);

            Label heading = new Label();
            heading.Text = name;
            heading.Font = new Font("Microsoft YaHei UI", 32f, FontStyle.Bold);
            heading.ForeColor = Color.White;
            heading.AutoSize = false;
            heading.TextAlign = ContentAlignment.MiddleCenter;
            heading.Dock = DockStyle.Fill;
            Controls.Add(heading);

            _clock = new Label();
            _clock.AutoSize = false;
            _clock.Dock = DockStyle.Bottom;
            _clock.Height = 70;
            _clock.TextAlign = ContentAlignment.MiddleCenter;
            _clock.Font = new Font("Microsoft YaHei UI", 15f, FontStyle.Regular);
            _clock.ForeColor = Color.FromArgb(235, 240, 250);
            Controls.Add(_clock);
            UpdateClock();

            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 1000;
            t.Tick += delegate
            {
                _ticks++;
                UpdateClock();
            };
            t.Start();
        }

        private void UpdateClock()
        {
            _clock.Text = _name + "  ·  " + DateTime.Now.ToString("HH:mm:ss") + "  ·  tick " + _ticks;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            int count = 3;
            int rotateMs = 0;
            foreach (string arg in Environment.GetCommandLineArgs())
            {
                if (arg.StartsWith("--count=", StringComparison.OrdinalIgnoreCase)) int.TryParse(arg.Substring(8), out count);
                if (arg.StartsWith("--rotate=", StringComparison.OrdinalIgnoreCase)) int.TryParse(arg.Substring(9), out rotateMs);
            }
            if (count < 1) count = 1;
            if (count > 16) count = 16;
            string[] names = { "项目计划", "设计稿", "参考资料", "会议纪要", "数据报表", "聊天记录", "终端输出", "邮件草稿", "音乐播放", "日历日程", "代码审查", "需求文档", "测试报告", "发布清单", "笔记", "监控面板" };
            Color[] palette =
            {
                Color.FromArgb(30, 64, 128), Color.FromArgb(22, 101, 82), Color.FromArgb(124, 53, 38),
                Color.FromArgb(76, 44, 122), Color.FromArgb(17, 94, 121), Color.FromArgb(118, 77, 24),
                Color.FromArgb(116, 35, 72), Color.FromArgb(44, 88, 52), Color.FromArgb(54, 62, 112),
                Color.FromArgb(100, 48, 44), Color.FromArgb(38, 92, 104), Color.FromArgb(96, 88, 38),
                Color.FromArgb(88, 46, 108), Color.FromArgb(41, 78, 70), Color.FromArgb(102, 61, 45),
                Color.FromArgb(49, 63, 99)
            };
            List<DemoForm> forms = new List<DemoForm>();
            for (int i = 0; i < count; i++)
            {
                string letter = ((char)('A' + i)).ToString();
                DemoForm f = new DemoForm("测试窗口 " + letter, "测试窗口 " + letter + " · " + names[i % names.Length], palette[i % palette.Length], 120 + (i % 6) * 42, 100 + (i % 6) * 38);
                forms.Add(f);
                f.Show();
            }
            int active = forms.Count - 1;
            forms[active].Activate();
            if (rotateMs > 0 && forms.Count > 1)
            {
                System.Windows.Forms.Timer rotation = new System.Windows.Forms.Timer();
                rotation.Interval = rotateMs;
                rotation.Tick += delegate
                {
                    active = (active + 1) % forms.Count;
                    DemoForm next = forms[active];
                    next.WindowState = FormWindowState.Normal;
                    next.Show();
                    next.Activate();
                    next.BringToFront();
                };
                rotation.Start();
            }
            Application.Run(forms[0]);
        }
    }
}
