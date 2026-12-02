namespace SLD_ALIGN_SW
{
    partial class S_FORM_CAMERA_ALIGN_PARAM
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
            this.btnClose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbCamMirrorRow = new System.Windows.Forms.CheckBox();
            this.cbCamMirrorCol = new System.Windows.Forms.CheckBox();
            this.btnParmSave = new System.Windows.Forms.Button();
            this.numExposureTime = new System.Windows.Forms.NumericUpDown();
            this.tbCamExposureValue = new System.Windows.Forms.TextBox();
            this.numGain = new System.Windows.Forms.NumericUpDown();
            this.tbCamGainValue = new System.Windows.Forms.TextBox();
            this.numGamma = new System.Windows.Forms.NumericUpDown();
            this.tbCamGammaValue = new System.Windows.Forms.TextBox();
            this.numRate = new System.Windows.Forms.NumericUpDown();
            this.tbCamRateValue = new System.Windows.Forms.TextBox();
            this.cbCamRotate = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numExposureTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGamma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.AutoSize = true;
            this.btnClose.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(414, 500);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(132, 58);
            this.btnClose.TabIndex = 451;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(19, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(527, 22);
            this.label2.TabIndex = 453;
            this.label2.Text = "EXPOSURE (usec)";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(19, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(527, 43);
            this.label1.TabIndex = 452;
            this.label1.Text = "CAMERA PARAMETER SETTING";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(19, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(527, 22);
            this.label3.TabIndex = 453;
            this.label3.Text = "GAMMA";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Visible = false;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(19, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(527, 22);
            this.label4.TabIndex = 453;
            this.label4.Text = "GAIN";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.DimGray;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(19, 202);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(527, 22);
            this.label8.TabIndex = 453;
            this.label8.Text = "FRAME RATE";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label8.Visible = false;
            // 
            // cbCamMirrorRow
            // 
            this.cbCamMirrorRow.AutoSize = true;
            this.cbCamMirrorRow.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbCamMirrorRow.Location = new System.Drawing.Point(19, 405);
            this.cbCamMirrorRow.Name = "cbCamMirrorRow";
            this.cbCamMirrorRow.Size = new System.Drawing.Size(228, 32);
            this.cbCamMirrorRow.TabIndex = 462;
            this.cbCamMirrorRow.Text = "Camera Mirror (ROW)";
            this.cbCamMirrorRow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbCamMirrorRow.UseVisualStyleBackColor = true;
            this.cbCamMirrorRow.CheckedChanged += new System.EventHandler(this.cbCamMirrorRow_CheckedChanged);
            // 
            // cbCamMirrorCol
            // 
            this.cbCamMirrorCol.AutoSize = true;
            this.cbCamMirrorCol.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbCamMirrorCol.Location = new System.Drawing.Point(19, 446);
            this.cbCamMirrorCol.Name = "cbCamMirrorCol";
            this.cbCamMirrorCol.Size = new System.Drawing.Size(220, 32);
            this.cbCamMirrorCol.TabIndex = 463;
            this.cbCamMirrorCol.Text = "Camera Mirror (COL)";
            this.cbCamMirrorCol.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbCamMirrorCol.UseVisualStyleBackColor = true;
            this.cbCamMirrorCol.CheckedChanged += new System.EventHandler(this.cbCamMirrorCol_CheckedChanged);
            // 
            // btnParmSave
            // 
            this.btnParmSave.AutoSize = true;
            this.btnParmSave.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnParmSave.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnParmSave.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnParmSave.ForeColor = System.Drawing.Color.White;
            this.btnParmSave.Location = new System.Drawing.Point(268, 500);
            this.btnParmSave.Name = "btnParmSave";
            this.btnParmSave.Size = new System.Drawing.Size(132, 58);
            this.btnParmSave.TabIndex = 468;
            this.btnParmSave.Text = "Save";
            this.btnParmSave.UseVisualStyleBackColor = false;
            this.btnParmSave.Click += new System.EventHandler(this.btnParmSave_Click);
            // 
            // numExposureTime
            // 
            this.numExposureTime.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.numExposureTime.Location = new System.Drawing.Point(19, 82);
            this.numExposureTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numExposureTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numExposureTime.Name = "numExposureTime";
            this.numExposureTime.Size = new System.Drawing.Size(303, 43);
            this.numExposureTime.TabIndex = 627;
            this.numExposureTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numExposureTime.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numExposureTime.ValueChanged += new System.EventHandler(this.numExposureTime_ValueChanged);
            // 
            // tbCamExposureValue
            // 
            this.tbCamExposureValue.BackColor = System.Drawing.Color.Gainsboro;
            this.tbCamExposureValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.tbCamExposureValue.Location = new System.Drawing.Point(346, 82);
            this.tbCamExposureValue.Name = "tbCamExposureValue";
            this.tbCamExposureValue.Size = new System.Drawing.Size(200, 43);
            this.tbCamExposureValue.TabIndex = 626;
            this.tbCamExposureValue.Text = "---";
            this.tbCamExposureValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // numGain
            // 
            this.numGain.DecimalPlaces = 1;
            this.numGain.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.numGain.Location = new System.Drawing.Point(19, 155);
            this.numGain.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numGain.Name = "numGain";
            this.numGain.Size = new System.Drawing.Size(303, 43);
            this.numGain.TabIndex = 629;
            this.numGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbCamGainValue
            // 
            this.tbCamGainValue.BackColor = System.Drawing.Color.Gainsboro;
            this.tbCamGainValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.tbCamGainValue.Location = new System.Drawing.Point(346, 155);
            this.tbCamGainValue.Name = "tbCamGainValue";
            this.tbCamGainValue.Size = new System.Drawing.Size(200, 43);
            this.tbCamGainValue.TabIndex = 628;
            this.tbCamGainValue.Text = "---";
            this.tbCamGainValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // numGamma
            // 
            this.numGamma.DecimalPlaces = 1;
            this.numGamma.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.numGamma.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numGamma.Location = new System.Drawing.Point(19, 301);
            this.numGamma.Maximum = new decimal(new int[] {
            9,
            0,
            0,
            65536});
            this.numGamma.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numGamma.Name = "numGamma";
            this.numGamma.Size = new System.Drawing.Size(303, 43);
            this.numGamma.TabIndex = 631;
            this.numGamma.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numGamma.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numGamma.Visible = false;
            // 
            // tbCamGammaValue
            // 
            this.tbCamGammaValue.BackColor = System.Drawing.Color.Gainsboro;
            this.tbCamGammaValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.tbCamGammaValue.Location = new System.Drawing.Point(346, 301);
            this.tbCamGammaValue.Name = "tbCamGammaValue";
            this.tbCamGammaValue.Size = new System.Drawing.Size(200, 43);
            this.tbCamGammaValue.TabIndex = 630;
            this.tbCamGammaValue.Text = "---";
            this.tbCamGammaValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbCamGammaValue.Visible = false;
            // 
            // numRate
            // 
            this.numRate.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.numRate.Location = new System.Drawing.Point(19, 228);
            this.numRate.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.numRate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRate.Name = "numRate";
            this.numRate.Size = new System.Drawing.Size(303, 43);
            this.numRate.TabIndex = 633;
            this.numRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numRate.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numRate.Visible = false;
            // 
            // tbCamRateValue
            // 
            this.tbCamRateValue.BackColor = System.Drawing.Color.Gainsboro;
            this.tbCamRateValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.tbCamRateValue.Location = new System.Drawing.Point(346, 228);
            this.tbCamRateValue.Name = "tbCamRateValue";
            this.tbCamRateValue.Size = new System.Drawing.Size(200, 43);
            this.tbCamRateValue.TabIndex = 632;
            this.tbCamRateValue.Text = "---";
            this.tbCamRateValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbCamRateValue.Visible = false;
            // 
            // cbCamRotate
            // 
            this.cbCamRotate.AutoSize = true;
            this.cbCamRotate.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbCamRotate.Location = new System.Drawing.Point(19, 364);
            this.cbCamRotate.Name = "cbCamRotate";
            this.cbCamRotate.Size = new System.Drawing.Size(271, 32);
            this.cbCamRotate.TabIndex = 461;
            this.cbCamRotate.Text = "Camera Rotation (180deg)";
            this.cbCamRotate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbCamRotate.UseVisualStyleBackColor = true;
            this.cbCamRotate.CheckedChanged += new System.EventHandler(this.cbCamRotate_CheckedChanged);
            // 
            // S_FORM_CAMERA_ALIGN_PARAM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(564, 565);
            this.ControlBox = false;
            this.Controls.Add(this.numRate);
            this.Controls.Add(this.tbCamRateValue);
            this.Controls.Add(this.numGamma);
            this.Controls.Add(this.tbCamGammaValue);
            this.Controls.Add(this.numGain);
            this.Controls.Add(this.tbCamGainValue);
            this.Controls.Add(this.numExposureTime);
            this.Controls.Add(this.tbCamExposureValue);
            this.Controls.Add(this.btnParmSave);
            this.Controls.Add(this.cbCamMirrorCol);
            this.Controls.Add(this.cbCamMirrorRow);
            this.Controls.Add(this.cbCamRotate);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "S_FORM_CAMERA_ALIGN_PARAM";
            this.Text = "CAMERA CONTROL";
            ((System.ComponentModel.ISupportInitialize)(this.numExposureTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGamma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.CheckBox cbCamMirrorRow;
        private System.Windows.Forms.CheckBox cbCamMirrorCol;
        private System.Windows.Forms.Button btnParmSave;
        private System.Windows.Forms.NumericUpDown numExposureTime;
        private System.Windows.Forms.TextBox tbCamExposureValue;
        private System.Windows.Forms.NumericUpDown numGain;
        private System.Windows.Forms.TextBox tbCamGainValue;
        private System.Windows.Forms.NumericUpDown numGamma;
        private System.Windows.Forms.TextBox tbCamGammaValue;
        private System.Windows.Forms.NumericUpDown numRate;
        private System.Windows.Forms.TextBox tbCamRateValue;
        private System.Windows.Forms.CheckBox cbCamRotate;
    }
}