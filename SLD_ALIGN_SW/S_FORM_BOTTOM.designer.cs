namespace SLD_ALIGN_SW
{
    partial class S_FORM_BOTTOM
    {
        /// <summary>
        /// Required designer CEnum.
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
            this.panelLogBox = new System.Windows.Forms.Panel();
            this.btnIO = new System.Windows.Forms.Button();
            this.btnLogView = new System.Windows.Forms.Button();
            this.btnReview = new System.Windows.Forms.Button();
            this.btnAlarmWindow = new System.Windows.Forms.Button();
            this.btnVision = new System.Windows.Forms.Button();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panelLogBox
            // 
            this.panelLogBox.Location = new System.Drawing.Point(823, 9);
            this.panelLogBox.Name = "panelLogBox";
            this.panelLogBox.Size = new System.Drawing.Size(458, 70);
            this.panelLogBox.TabIndex = 5;
            this.panelLogBox.Visible = false;
            // 
            // btnIO
            // 
            this.btnIO.AutoSize = true;
            this.btnIO.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnIO.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnIO.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnIO.ForeColor = System.Drawing.Color.White;
            this.btnIO.Location = new System.Drawing.Point(274, 8);
            this.btnIO.Name = "btnIO";
            this.btnIO.Size = new System.Drawing.Size(125, 63);
            this.btnIO.TabIndex = 0;
            this.btnIO.Text = "I/O";
            this.btnIO.UseVisualStyleBackColor = false;
            this.btnIO.Click += new System.EventHandler(this.btnIO_Click);
            // 
            // btnLogView
            // 
            this.btnLogView.AutoSize = true;
            this.btnLogView.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnLogView.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnLogView.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogView.ForeColor = System.Drawing.Color.White;
            this.btnLogView.Location = new System.Drawing.Point(405, 8);
            this.btnLogView.Name = "btnLogView";
            this.btnLogView.Size = new System.Drawing.Size(125, 63);
            this.btnLogView.TabIndex = 0;
            this.btnLogView.Text = "LOG VIEW";
            this.btnLogView.UseVisualStyleBackColor = false;
            this.btnLogView.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // btnReview
            // 
            this.btnReview.AutoSize = true;
            this.btnReview.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnReview.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnReview.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnReview.ForeColor = System.Drawing.Color.White;
            this.btnReview.Location = new System.Drawing.Point(143, 8);
            this.btnReview.Name = "btnReview";
            this.btnReview.Size = new System.Drawing.Size(125, 63);
            this.btnReview.TabIndex = 0;
            this.btnReview.Text = "REVIEW";
            this.btnReview.UseVisualStyleBackColor = false;
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            this.btnReview.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btnReview_KeyDown);
            // 
            // btnAlarmWindow
            // 
            this.btnAlarmWindow.AutoSize = true;
            this.btnAlarmWindow.BackColor = System.Drawing.Color.Transparent;
            this.btnAlarmWindow.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnAlarmWindow.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.btnAlarmWindow.ForeColor = System.Drawing.Color.Black;
            this.btnAlarmWindow.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlarmWindow.Location = new System.Drawing.Point(1399, 11);
            this.btnAlarmWindow.Name = "btnAlarmWindow";
            this.btnAlarmWindow.Size = new System.Drawing.Size(89, 56);
            this.btnAlarmWindow.TabIndex = 6;
            this.btnAlarmWindow.Text = "ALARM";
            this.btnAlarmWindow.UseVisualStyleBackColor = false;
            this.btnAlarmWindow.Click += new System.EventHandler(this.btnAlarmWindow_Click);
            // 
            // btnVision
            // 
            this.btnVision.AutoSize = true;
            this.btnVision.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnVision.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnVision.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnVision.ForeColor = System.Drawing.Color.White;
            this.btnVision.Location = new System.Drawing.Point(12, 8);
            this.btnVision.Name = "btnVision";
            this.btnVision.Size = new System.Drawing.Size(125, 63);
            this.btnVision.TabIndex = 0;
            this.btnVision.Text = "VISION";
            this.btnVision.UseVisualStyleBackColor = false;
            this.btnVision.Click += new System.EventHandler(this.btnVision_Click);
            this.btnVision.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btnVision_KeyDown);
            // 
            // btnRepeat
            // 
            this.btnRepeat.AutoSize = true;
            this.btnRepeat.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnRepeat.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnRepeat.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnRepeat.ForeColor = System.Drawing.Color.White;
            this.btnRepeat.Location = new System.Drawing.Point(536, 8);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(125, 63);
            this.btnRepeat.TabIndex = 7;
            this.btnRepeat.Text = "Repeat";
            this.btnRepeat.UseVisualStyleBackColor = false;
            this.btnRepeat.Click += new System.EventHandler(this.btn_Repeat_Click);
            // 
            // S_FORM_BOTTOM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.ClientSize = new System.Drawing.Size(1503, 80);
            this.ControlBox = false;
            this.Controls.Add(this.btnRepeat);
            this.Controls.Add(this.btnAlarmWindow);
            this.Controls.Add(this.panelLogBox);
            this.Controls.Add(this.btnIO);
            this.Controls.Add(this.btnLogView);
            this.Controls.Add(this.btnVision);
            this.Controls.Add(this.btnReview);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "S_FORM_BOTTOM";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelLogBox;
        private System.Windows.Forms.Button btnAlarmWindow;
        public System.Windows.Forms.Button btnReview;
        public System.Windows.Forms.Button btnLogView;
        public System.Windows.Forms.Button btnIO;
        public System.Windows.Forms.Button btnVision;
        public System.Windows.Forms.Button btnRepeat;
    }
}