using System.Drawing;
using System.Windows.Forms;

namespace WinFormsTestLoading
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelInfo = new Label();
            buttonSettings = new Button();
            buttonHelp = new Button();
            progressBar1 = new ProgressBar();
            labelRefreshStatus = new Label();
            SuspendLayout();
            // 
            // labelInfo
            // 
            labelInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelInfo.Location = new Point(12, 9);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(216, 92);
            labelInfo.TabIndex = 0;
            labelInfo.Text = "Service activating...";
            labelInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonSettings
            // 
            buttonSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonSettings.Location = new Point(12, 272);
            buttonSettings.Name = "buttonSettings";
            buttonSettings.Size = new Size(75, 23);
            buttonSettings.TabIndex = 1;
            buttonSettings.Text = "Settings";
            buttonSettings.UseVisualStyleBackColor = true;
            buttonSettings.Click += buttonSettings_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHelp.Location = new Point(153, 272);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(75, 23);
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "Help";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(12, 190);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(216, 23);
            progressBar1.TabIndex = 3;
            // 
            // labelRefreshStatus
            // 
            labelRefreshStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelRefreshStatus.Location = new Point(12, 119);
            labelRefreshStatus.Name = "labelRefreshStatus";
            labelRefreshStatus.Size = new Size(216, 35);
            labelRefreshStatus.TabIndex = 0;
            labelRefreshStatus.Text = "...";
            labelRefreshStatus.TextAlign = ContentAlignment.TopCenter;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(240, 307);
            Controls.Add(progressBar1);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSettings);
            Controls.Add(labelRefreshStatus);
            Controls.Add(labelInfo);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FormMain";
            StartPosition = FormStartPosition.Manual;
            Text = "FormMain";
            Deactivate += FormMain_Deactivate;
            FormClosing += FormMain_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Label labelInfo;
        private Button buttonSettings;
        private Button buttonHelp;
        private ProgressBar progressBar1;
        private Label labelRefreshStatus;
    }
}
