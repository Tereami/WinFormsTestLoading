using System;
using System.Windows.Forms;

namespace WinFormsTestLoading
{
    public partial class FormMain : Form
    {
        BackgroundService _service;
        private IProgress<BackgroundServiceResult> progress;
        private string nl = System.Environment.NewLine;
        private AppContext _context;

        public FormMain(BackgroundService service, AppContext context)
        {
            InitializeComponent();

            System.Drawing.Rectangle workingArea = Screen.GetWorkingArea(this);
            this.Location = new System.Drawing.Point(
                workingArea.Right - this.Size.Width - 200,
                workingArea.Bottom - this.Size.Height - 200);

            _service = service;
            _context = context;
            progress = new Progress<BackgroundServiceResult>(info =>
            {
                WriteForm(info);
            });

            service.progressReporter += progress.Report;
            WriteForm(service.GetCurrentStatus());
        }

        private void WriteForm(BackgroundServiceResult info)
        {
            labelInfo.Text = $"Progress: {info.Progress}" +
                $"{nl}Speed: {info.SpeedKb} Kb/s" +
                $"{nl}Downloaded: {info.KbytesLoaded} Kb from {info.KbytesTotal} Kb" +
                $"{nl}Time passed: {info.CurrentTime}";
            labelRefreshStatus.Text = $"{nl}Check new version: {info.RefreshStatus}";
            ProgressbarInstantValue(progressBar1, info.Progress);
        }


        private void FormMain_Deactivate(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            _service.progressReporter -= progress.Report;
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            SystemTools.OpenBrowser("https://bim-starter.com/help");
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            this.Deactivate -= FormMain_Deactivate!;
            this.Close();
            _context.Settings();
        }

        private void ProgressbarInstantValue(System.Windows.Forms.ProgressBar pb, int value)
        {
            int valPlus1 = value + 1;

            if (value == pb.Maximum)
            {
                pb.Maximum = valPlus1;
                pb.Value = valPlus1;
                pb.Maximum = value;
                pb.Value = value;
            }
            else
            {
                pb.Value = valPlus1;
                pb.Value = value;
            }
        }

    }
}
