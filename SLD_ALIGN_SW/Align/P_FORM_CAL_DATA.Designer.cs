namespace SLD_ALIGN_SW
{
    partial class P_FORM_CAL_DATA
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
            this.tbCameraImagePosition = new System.Windows.Forms.TextBox();
            this.tbMotorCommandPosition = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnManualCalibSet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbCameraImagePosition
            // 
            this.tbCameraImagePosition.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.tbCameraImagePosition.Location = new System.Drawing.Point(427, 27);
            this.tbCameraImagePosition.Multiline = true;
            this.tbCameraImagePosition.Name = "tbCameraImagePosition";
            this.tbCameraImagePosition.ReadOnly = true;
            this.tbCameraImagePosition.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbCameraImagePosition.Size = new System.Drawing.Size(580, 550);
            this.tbCameraImagePosition.TabIndex = 207;
            // 
            // tbMotorCommandPosition
            // 
            this.tbMotorCommandPosition.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.tbMotorCommandPosition.Location = new System.Drawing.Point(9, 27);
            this.tbMotorCommandPosition.Multiline = true;
            this.tbMotorCommandPosition.Name = "tbMotorCommandPosition";
            this.tbMotorCommandPosition.ReadOnly = true;
            this.tbMotorCommandPosition.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbMotorCommandPosition.Size = new System.Drawing.Size(413, 550);
            this.tbMotorCommandPosition.TabIndex = 206;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.label1.Location = new System.Drawing.Point(12, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 17);
            this.label1.TabIndex = 208;
            this.label1.Text = "Motor Moving Command Position";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.label2.Location = new System.Drawing.Point(424, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 17);
            this.label2.TabIndex = 208;
            this.label2.Text = "Camera Image Position Data";
            // 
            // btnClose
            // 
            this.btnClose.AutoSize = true;
            this.btnClose.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(826, 583);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(181, 45);
            this.btnClose.TabIndex = 452;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnManualCalibSet
            // 
            this.btnManualCalibSet.AutoSize = true;
            this.btnManualCalibSet.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnManualCalibSet.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnManualCalibSet.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.btnManualCalibSet.ForeColor = System.Drawing.Color.White;
            this.btnManualCalibSet.Location = new System.Drawing.Point(15, 583);
            this.btnManualCalibSet.Name = "btnManualCalibSet";
            this.btnManualCalibSet.Size = new System.Drawing.Size(181, 45);
            this.btnManualCalibSet.TabIndex = 452;
            this.btnManualCalibSet.Text = "Manual Calib Set";
            this.btnManualCalibSet.UseVisualStyleBackColor = false;
            this.btnManualCalibSet.Click += new System.EventHandler(this.btnManualCalibSet_Click);
            // 
            // P_FORM_CAL_DATA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 647);
            this.ControlBox = false;
            this.Controls.Add(this.btnManualCalibSet);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbCameraImagePosition);
            this.Controls.Add(this.tbMotorCommandPosition);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "P_FORM_CAL_DATA";
            this.Text = "Manual Calibration Data Setting";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbCameraImagePosition;
        private System.Windows.Forms.TextBox tbMotorCommandPosition;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnManualCalibSet;
    }
}