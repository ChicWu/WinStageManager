using System;
using System.Drawing;
using System.Windows.Forms;

namespace NewWindowRaceTest
{
    /// <summary>
    /// Regression helper: opens a normal top-level window whose title is temporarily empty.
    /// While the title is empty the window can already be the system foreground window but is
    /// not yet eligible for Win Stage Manager's stage. Giving it a title a little later makes it
    /// eligible without another foreground transition, which reproduces the new-window race.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            int blankMs = 1200;
            int lifetimeMs = 20000;
            string title = "新开窗口 B · 延迟就绪";
            foreach (string arg in args)
            {
                if (arg.StartsWith("--blank=", StringComparison.OrdinalIgnoreCase)) int.TryParse(arg.Substring(8), out blankMs);
                if (arg.StartsWith("--lifetime=", StringComparison.OrdinalIgnoreCase)) int.TryParse(arg.Substring(11), out lifetimeMs);
                if (arg.StartsWith("--title=", StringComparison.OrdinalIgnoreCase)) title = arg.Substring(8);
            }
            if (blankMs < 0) blankMs = 0;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form form = new Form();
            form.Text = "";
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(420, 220);
            form.ClientSize = new Size(720, 430);
            form.BackColor = Color.FromArgb(34, 112, 96);
            form.ForeColor = Color.White;
            form.Font = new Font("Microsoft YaHei UI", 14f, FontStyle.Regular);

            Label label = new Label();
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Text = "新开窗口正在初始化…";
            form.Controls.Add(label);

            System.Windows.Forms.Timer titleTimer = new System.Windows.Forms.Timer();
            titleTimer.Interval = Math.Max(1, blankMs);
            titleTimer.Tick += delegate
            {
                titleTimer.Stop();
                label.Text = title;
                form.Text = title;
            };
            titleTimer.Start();

            System.Windows.Forms.Timer lifeTimer = new System.Windows.Forms.Timer();
            lifeTimer.Interval = Math.Max(100, lifetimeMs);
            lifeTimer.Tick += delegate
            {
                lifeTimer.Stop();
                form.Close();
            };
            lifeTimer.Start();

            Application.Run(form);
        }
    }
}
