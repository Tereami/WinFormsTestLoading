using System;
using System.Windows.Forms;

namespace WinFormsTestLoading
{
    public partial class FormSettings : Form
    {
        public Settings CurSettings;
        public FormSettings(Settings sets)
        {
            InitializeComponent();

            System.Drawing.Rectangle workingArea = Screen.GetWorkingArea(this);
            this.Location = new System.Drawing.Point(
                workingArea.Right - this.Size.Width - 200,
                workingArea.Bottom - this.Size.Height - 200);

            CurSettings = sets;
            BuildWindow(sets);
        }

        private void BuildWindow(Settings sets)
        {
            numericUpDownInterval.Value = sets.Interval / 1000;
            radioButtonTimerEnabled.Checked = sets.Enabled;
            radioButtonTimerDisabled.Checked = !sets.Enabled;
        }

        private Settings ReadWindow()
        {
            Settings newSets = new Settings
            {
                Interval = ((int)numericUpDownInterval.Value) * 1000,
                Enabled = radioButtonTimerEnabled.Checked,
            };
            return newSets;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            CurSettings = ReadWindow();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
