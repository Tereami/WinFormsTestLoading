namespace WinFormsTestLoading
{
    partial class FormSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonOk = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            numericUpDownInterval = new System.Windows.Forms.NumericUpDown();
            radioButtonTimerEnabled = new System.Windows.Forms.RadioButton();
            radioButtonTimerDisabled = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)numericUpDownInterval).BeginInit();
            SuspendLayout();
            // 
            // buttonOk
            // 
            buttonOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonOk.Location = new System.Drawing.Point(31, 173);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new System.Drawing.Size(75, 23);
            buttonOk.TabIndex = 0;
            buttonOk.Text = "OK";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonCancel.Location = new System.Drawing.Point(112, 173);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(75, 23);
            buttonCancel.TabIndex = 1;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 9);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(110, 15);
            label1.TabIndex = 2;
            label1.Text = "Timer interval, secs:";
            // 
            // numericUpDownInterval
            // 
            numericUpDownInterval.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            numericUpDownInterval.Location = new System.Drawing.Point(12, 27);
            numericUpDownInterval.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownInterval.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownInterval.Name = "numericUpDownInterval";
            numericUpDownInterval.Size = new System.Drawing.Size(175, 23);
            numericUpDownInterval.TabIndex = 3;
            numericUpDownInterval.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // radioButtonTimerEnabled
            // 
            radioButtonTimerEnabled.AutoSize = true;
            radioButtonTimerEnabled.Location = new System.Drawing.Point(12, 76);
            radioButtonTimerEnabled.Name = "radioButtonTimerEnabled";
            radioButtonTimerEnabled.Size = new System.Drawing.Size(100, 19);
            radioButtonTimerEnabled.TabIndex = 4;
            radioButtonTimerEnabled.TabStop = true;
            radioButtonTimerEnabled.Text = "Timer enabled";
            radioButtonTimerEnabled.UseVisualStyleBackColor = true;
            // 
            // radioButtonTimerDisabled
            // 
            radioButtonTimerDisabled.AutoSize = true;
            radioButtonTimerDisabled.Location = new System.Drawing.Point(12, 101);
            radioButtonTimerDisabled.Name = "radioButtonTimerDisabled";
            radioButtonTimerDisabled.Size = new System.Drawing.Size(102, 19);
            radioButtonTimerDisabled.TabIndex = 5;
            radioButtonTimerDisabled.TabStop = true;
            radioButtonTimerDisabled.Text = "Timer disabled";
            radioButtonTimerDisabled.UseVisualStyleBackColor = true;
            // 
            // FormSettings
            // 
            AcceptButton = buttonOk;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new System.Drawing.Size(199, 208);
            Controls.Add(radioButtonTimerDisabled);
            Controls.Add(radioButtonTimerEnabled);
            Controls.Add(numericUpDownInterval);
            Controls.Add(label1);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Name = "FormSettings";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Text = "Settings";
            ((System.ComponentModel.ISupportInitialize)numericUpDownInterval).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownInterval;
        private System.Windows.Forms.RadioButton radioButtonTimerEnabled;
        private System.Windows.Forms.RadioButton radioButtonTimerDisabled;
    }
}