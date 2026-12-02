namespace SLD_ALIGN_SW
{
    partial class S_FORM_CAMERA_LIGHT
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
            this.components = new System.ComponentModel.Container();
            this.tbarCamRingLight = new System.Windows.Forms.TrackBar();
            this.label7 = new System.Windows.Forms.Label();
            this.tbarCamSpotLight = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbSerialLightComm = new System.Windows.Forms.Label();
            this.timerDataUpdate = new System.Windows.Forms.Timer(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cbSpotLightOnOff = new System.Windows.Forms.CheckBox();
            this.cbRingLightOnOff = new System.Windows.Forms.CheckBox();
            this.lbCamSpotCurValue = new System.Windows.Forms.Label();
            this.lbCamRingCurValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tbarCamRingLight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbarCamSpotLight)).BeginInit();
            this.SuspendLayout();
            // 
            // tbarCamRingLight
            // 
            this.tbarCamRingLight.AutoSize = false;
            this.tbarCamRingLight.Location = new System.Drawing.Point(175, 62);
            this.tbarCamRingLight.Maximum = 512;
            this.tbarCamRingLight.Minimum = 5;
            this.tbarCamRingLight.Name = "tbarCamRingLight";
            this.tbarCamRingLight.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tbarCamRingLight.Size = new System.Drawing.Size(45, 242);
            this.tbarCamRingLight.SmallChange = 5;
            this.tbarCamRingLight.TabIndex = 465;
            this.tbarCamRingLight.TickFrequency = 10;
            this.tbarCamRingLight.Value = 10;
            this.tbarCamRingLight.ValueChanged += new System.EventHandler(this.tbarCamRingLight_ValueChanged);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label7.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(172, 37);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 22);
            this.label7.TabIndex = 462;
            this.label7.Text = "Ring Light";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbarCamSpotLight
            // 
            this.tbarCamSpotLight.AutoSize = false;
            this.tbarCamSpotLight.Location = new System.Drawing.Point(18, 62);
            this.tbarCamSpotLight.Maximum = 512;
            this.tbarCamSpotLight.Minimum = 5;
            this.tbarCamSpotLight.Name = "tbarCamSpotLight";
            this.tbarCamSpotLight.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tbarCamSpotLight.Size = new System.Drawing.Size(45, 242);
            this.tbarCamSpotLight.SmallChange = 5;
            this.tbarCamSpotLight.TabIndex = 464;
            this.tbarCamSpotLight.TickFrequency = 10;
            this.tbarCamSpotLight.Value = 10;
            this.tbarCamSpotLight.ValueChanged += new System.EventHandler(this.tbarCamSpotLight_ValueChanged);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(15, 37);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 22);
            this.label5.TabIndex = 463;
            this.label5.Text = "Spot Light";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Black;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label6.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(15, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(294, 18);
            this.label6.TabIndex = 461;
            this.label6.Text = "카메라 조명 및 방향 설정";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.AutoSize = true;
            this.btnClose.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnClose.Font = new System.Drawing.Font("Calibri", 10F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(182, 372);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(132, 45);
            this.btnClose.TabIndex = 468;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(15, 310);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 22);
            this.label1.TabIndex = 462;
            this.label1.Text = "Comm Status";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSerialLightComm
            // 
            this.lbSerialLightComm.BackColor = System.Drawing.Color.White;
            this.lbSerialLightComm.Font = new System.Drawing.Font("Calibri", 8F, System.Drawing.FontStyle.Bold);
            this.lbSerialLightComm.Location = new System.Drawing.Point(15, 337);
            this.lbSerialLightComm.Name = "lbSerialLightComm";
            this.lbSerialLightComm.Size = new System.Drawing.Size(137, 22);
            this.lbSerialLightComm.TabIndex = 469;
            this.lbSerialLightComm.Text = "Online";
            this.lbSerialLightComm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerDataUpdate
            // 
            this.timerDataUpdate.Interval = 200;
            this.timerDataUpdate.Tick += new System.EventHandler(this.timerDataUpdate_Tick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 10F);
            this.label4.Location = new System.Drawing.Point(69, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 17);
            this.label4.TabIndex = 470;
            this.label4.Text = "CurrentValue";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 10F);
            this.label8.Location = new System.Drawing.Point(226, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 17);
            this.label8.TabIndex = 470;
            this.label8.Text = "CurrentValue";
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.DimGray;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label9.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(172, 310);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(137, 22);
            this.label9.TabIndex = 462;
            this.label9.Text = "Light On/Off";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbSpotLightOnOff
            // 
            this.cbSpotLightOnOff.AutoSize = true;
            this.cbSpotLightOnOff.Font = new System.Drawing.Font("Calibri", 8F, System.Drawing.FontStyle.Bold);
            this.cbSpotLightOnOff.Location = new System.Drawing.Point(182, 337);
            this.cbSpotLightOnOff.Name = "cbSpotLightOnOff";
            this.cbSpotLightOnOff.Size = new System.Drawing.Size(47, 17);
            this.cbSpotLightOnOff.TabIndex = 471;
            this.cbSpotLightOnOff.Text = "Spot";
            this.cbSpotLightOnOff.UseVisualStyleBackColor = true;
            this.cbSpotLightOnOff.CheckedChanged += new System.EventHandler(this.cbSpotLightOnOff_CheckedChanged);
            // 
            // cbRingLightOnOff
            // 
            this.cbRingLightOnOff.AutoSize = true;
            this.cbRingLightOnOff.Font = new System.Drawing.Font("Calibri", 8F, System.Drawing.FontStyle.Bold);
            this.cbRingLightOnOff.Location = new System.Drawing.Point(250, 337);
            this.cbRingLightOnOff.Name = "cbRingLightOnOff";
            this.cbRingLightOnOff.Size = new System.Drawing.Size(46, 17);
            this.cbRingLightOnOff.TabIndex = 471;
            this.cbRingLightOnOff.Text = "Ring";
            this.cbRingLightOnOff.UseVisualStyleBackColor = true;
            this.cbRingLightOnOff.CheckedChanged += new System.EventHandler(this.cbRingLightOnOff_CheckedChanged);
            // 
            // lbCamSpotCurValue
            // 
            this.lbCamSpotCurValue.BackColor = System.Drawing.Color.Gainsboro;
            this.lbCamSpotCurValue.Font = new System.Drawing.Font("Calibri", 10F);
            this.lbCamSpotCurValue.Location = new System.Drawing.Point(69, 90);
            this.lbCamSpotCurValue.Name = "lbCamSpotCurValue";
            this.lbCamSpotCurValue.Size = new System.Drawing.Size(81, 24);
            this.lbCamSpotCurValue.TabIndex = 472;
            this.lbCamSpotCurValue.Text = "label10";
            this.lbCamSpotCurValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbCamRingCurValue
            // 
            this.lbCamRingCurValue.BackColor = System.Drawing.Color.Gainsboro;
            this.lbCamRingCurValue.Font = new System.Drawing.Font("Calibri", 10F);
            this.lbCamRingCurValue.Location = new System.Drawing.Point(226, 90);
            this.lbCamRingCurValue.Name = "lbCamRingCurValue";
            this.lbCamRingCurValue.Size = new System.Drawing.Size(81, 24);
            this.lbCamRingCurValue.TabIndex = 472;
            this.lbCamRingCurValue.Text = "label10";
            this.lbCamRingCurValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // S_FORM_CAMERA_LIGHT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(326, 450);
            this.ControlBox = false;
            this.Controls.Add(this.lbCamRingCurValue);
            this.Controls.Add(this.lbCamSpotCurValue);
            this.Controls.Add(this.cbRingLightOnOff);
            this.Controls.Add(this.cbSpotLightOnOff);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbSerialLightComm);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tbarCamRingLight);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbarCamSpotLight);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "S_FORM_CAMERA_LIGHT";
            this.Text = "S_FORM_LIGHT";
            ((System.ComponentModel.ISupportInitialize)(this.tbarCamRingLight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbarCamSpotLight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TrackBar tbarCamRingLight;
        public System.Windows.Forms.TrackBar tbarCamSpotLight;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbSerialLightComm;
        private System.Windows.Forms.Timer timerDataUpdate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox cbSpotLightOnOff;
        private System.Windows.Forms.CheckBox cbRingLightOnOff;
        private System.Windows.Forms.Label lbCamSpotCurValue;
        private System.Windows.Forms.Label lbCamRingCurValue;
    }
}