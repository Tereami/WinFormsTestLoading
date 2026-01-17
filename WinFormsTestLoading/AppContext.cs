using System;
using System.Windows.Forms;

namespace WinFormsTestLoading
{
    public class AppContext : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private string nl = System.Environment.NewLine;
        private Settings _settings;
        private BackgroundService service;

        public AppContext()
        {
            _settings = new Settings();
            service = new BackgroundService(_settings);
            trayIcon = CreateTrayIcon();
            IProgress<BackgroundServiceResult> _progress =
                new Progress<BackgroundServiceResult>(info =>
                trayIcon.Text = $"Progress: {info.Progress}%{nl}Speed: {info.SpeedKb}Kb/s");

            service.progressReporter += _progress.Report;
            //trayIcon.ShowBalloonTip(2000, "WinFormsTestLoading", "Service started!", ToolTipIcon.Info);
        }

        private NotifyIcon CreateTrayIcon()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Open", null, OpenFormMain_Click);
            menu.Items.Add("Help", null, (sender, args) => SystemTools.OpenBrowser("https://bim-starter.com/help"));
            menu.Items.Add("Settings", null, Settings_Click);
            menu.Items.Add("-");
            menu.Items.Add("Exit", null, Exit_Click);


            NotifyIcon icon = new NotifyIcon()
            {
                Icon = System.Drawing.SystemIcons.Asterisk,
                Text = "WinFormsTestLoading",
                ContextMenuStrip = menu,
                Visible = true,
            };
            icon.DoubleClick += OpenFormMain_Click;
            return icon;
        }

        private void OpenFormMain_Click(object? sender, EventArgs e)
        {
            FormMain form = new FormMain(service, this);
            form.Show();
        }

        private void Settings_Click(object? sender, EventArgs e)
        {
            Settings();
        }

        public void Settings()
        {
            FormSettings form = new FormSettings(_settings);
            if (form.ShowDialog() != DialogResult.OK)
                return;
            _settings = form.CurSettings;
            service.ApplySettings(_settings);
        }

        private void Exit_Click(object? sender, EventArgs e)
        {
            trayIcon.Text = "Закрывается...";
            //await service.StopAsync();
            trayIcon.Visible = false;
            trayIcon.Dispose();
            Application.Exit();
            Environment.Exit(0);
        }
    }
}
