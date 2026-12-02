namespace SLD_ALIGN_SW
{
    partial class S_FORM_CAMERA_ALIGN_LIGHT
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
            this.lbAlignLightRing = new System.Windows.Forms.Label();
            this.lbAlignLightSpot = new System.Windows.Forms.Label();
            this.lbAlignLightConfig = new System.Windows.Forms.Label();
            this.numAlignLightSpot = new System.Windows.Forms.NumericUpDown();
            this.tbACamSpotCurValue = new System.Windows.Forms.TextBox();
            this.btnACamSpotOn = new System.Windows.Forms.Button();
            this.btnACamSpotOff = new System.Windows.Forms.Button();
            this.btnACamRingOn = new System.Windows.Forms.Button();
            this.btnACamRingOff = new System.Windows.Forms.Button();
            this.numAlignLightRing = new System.Windows.Forms.NumericUpDown();
            this.tbACamRingCurValue = new System.Windows.Forms.TextBox();
            this.btnACamClose = new System.Windows.Forms.Button();
            this.btnACamSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numAlignLightSpot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAlignLightRing)).BeginInit();
            this.SuspendLayout();
            // 
            // lbAlignLightRing
            // 
            this.lbAlignLightRing.BackColor = System.Drawing.Color.DimGray;
            this.lbAlignLightRing.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbAlignLightRing.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAlignLightRing.ForeColor = System.Drawing.Color.White;
            this.lbAlignLightRing.Location = new System.Drawing.Point(12, 107);
            this.lbAlignLightRing.Name = "lbAlignLightRing";
            this.lbAlignLightRing.Size = new System.Drawing.Size(137, 43);
            this.lbAlignLightRing.TabIndex = 465;
            this.lbAlignLightRing.Text = "RING";
            this.lbAlignLightRing.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbAlignLightSpot
            // 
            this.lbAlignLightSpot.BackColor = System.Drawing.Color.DimGray;
            this.lbAlignLightSpot.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbAlignLightSpot.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAlignLightSpot.ForeColor = System.Drawing.Color.White;
            this.lbAlignLightSpot.Location = new System.Drawing.Point(12, 57);
            this.lbAlignLightSpot.Name = "lbAlignLightSpot";
            this.lbAlignLightSpot.Size = new System.Drawing.Size(137, 43);
            this.lbAlignLightSpot.TabIndex = 466;
            this.lbAlignLightSpot.Text = "SPOT";
            this.lbAlignLightSpot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbAlignLightConfig
            // 
            this.lbAlignLightConfig.BackColor = System.Drawing.Color.Black;
            this.lbAlignLightConfig.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbAlignLightConfig.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAlignLightConfig.ForeColor = System.Drawing.Color.White;
            this.lbAlignLightConfig.Location = new System.Drawing.Point(12, 9);
            this.lbAlignLightConfig.Name = "lbAlignLightConfig";
            this.lbAlignLightConfig.Size = new System.Drawing.Size(870, 41);
            this.lbAlignLightConfig.TabIndex = 464;
            this.lbAlignLightConfig.Text = "ALIGN CAMERA LIGHT SETTING";
            this.lbAlignLightConfig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numAlignLightSpot
            // 
            this.numAlignLightSpot.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.numAlignLightSpot.Location = new System.Drawing.Point(156, 57);
            this.numAlignLightSpot.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numAlignLightSpot.Name = "numAlignLightSpot";
            this.numAlignLightSpot.Size = new System.Drawing.Size(246, 43);
            this.numAlignLightSpot.TabIndex = 635;
            this.numAlignLightSpot.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAlignLightSpot.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // tbACamSpotCurValue
            // 
            this.tbACamSpotCurValue.BackColor = System.Drawing.Color.Gainsboro;
            this.tbACamSpotCurValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.tbACamSpotCurValue.Location = new System.Drawing.Point(409, 56);
            this.tbACamSpotCurValue.Name = "tbACamSpotCurValue";
            this.tbACamSpotCurValue.Size = new System.Drawing.Size(169, 43);
            this.tbACamSpotCurValue.TabIndex = 634;
            this.tbACamSpotCurValue.Text = "---";
            this.tbACamSpotCurValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnACamSpotOn
            // 
            this.btnACamSpotOn.AutoSize = true;
            this.btnACamSpotOn.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnACamSpotOn.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnACamSpotOn.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnACamSpotOn.ForeColor = System.Drawing.Color.White;
            this.btnACamSpotOn.Location = new System.Drawing.Point(585, 55);
            this.btnACamSpotOn.Name = "btnACamSpotOn";
            this.btnACamSpotOn.Size = new System.Drawing.Size(86, 45);
            this.btnACamSpotOn.TabIndex = 637;
            this.btnACamSpotOn.Text = "ON";
            this.btnACamSpotOn.UseVisualStyleBackColor = false;
            this.btnACamSpotOn.Click += new System.EventHandler(this.btnACamSpotOn_Click);
            // 
            // btnACamSpotOff
            // 
            this.btnACamSpotOff.AutoSize = true;
            this.btnACamSpotOff.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnACamSpotOff.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnACamSpotOff.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnACamSpotOff.ForeColor = System.Drawing.Color.White;
            this.btnACamSpotOff.Location = new System.Drawing.Point(678, 55);
            this.btnACamSpotOff.Name = "btnACamSpotOff";
            this.btnACamSpotOff.Size = new System.Drawing.Size(86, 45);
            this.btnACamSpotOff.TabIndex = 636;
            this.btnACamSpotOff.Text = "OFF";
            this.btnACamSpotOff.UseVisualStyleBackColor = false;
            this.btnACamSpotOff.Click += new System.EventHandler(this.btnACamSpotOff_Click);
            // 
            // btnACamRingOn
            // 
            this.btnACamRingOn.AutoSize = true;
            this.btnACamRingOn.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnACamRingOn.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnACamRingOn.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnACamRingOn.ForeColor = System.Drawing.Color.White;
            this.btnACamRingOn.Location = new System.Drawing.Point(585, 104);
            this.btnACamRingOn.Name = "btnACamRingOn";
            this.btnACamRingOn.Size = new System.Drawing.Size(86, 45);
            this.btnACamRingOn.TabIndex = 641;
            this.btnACamRingOn.Text = "ON";
            this.btnACamRingOn.UseVisualStyleBackColor = false;
            this.btnACamRingOn.Click += new System.EventHandler(this.btnACamRingOn_Click);
            // 
            // btnACamRingOff
            // 
            this.btnACamRingOff.AutoSize = true;
            this.btnACamRingOff.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnACamRingOff.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnACamRingOff.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnACamRingOff.ForeColor = System.Drawing.Color.White;
            this.btnACamRingOff.Location = new System.Drawing.Point(678, 104);
            this.btnACamRingOff.Name = "btnACamRingOff";
            this.btnACamRingOff.Size = new System.Drawing.Size(86, 45);
            this.btnACamRingOff.TabIndex = 640;
            this.btnACamRingOff.Text = "OFF";
            this.btnACamRingOff.UseVisualStyleBackColor = false;
            this.btnACamRingOff.Click += new System.EventHandler(this.btnACamRingOff_Click);
            // 
            // numAlignLightRing
            // 
            this.numAlignLightRing.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.numAlignLightRing.Location = new System.Drawing.Point(155, 106);
            this.numAlignLightRing.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numAlignLightRing.Name = "numAlignLightRing";
            this.numAlignLightRing.Size = new System.Drawing.Size(246, 43);
            this.numAlignLightRing.TabIndex = 639;
            this.numAlignLightRing.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAlignLightRing.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // tbACamRingCurValue
            // 
            this.tbACamRingCurValue.BackColor = System.Drawing.Color.Gainsboro;
            this.tbACamRingCurValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.tbACamRingCurValue.Location = new System.Drawing.Point(409, 105);
            this.tbACamRingCurValue.Name = "tbACamRingCurValue";
            this.tbACamRingCurValue.Size = new System.Drawing.Size(169, 43);
            this.tbACamRingCurValue.TabIndex = 638;
            this.tbACamRingCurValue.Text = "---";
            this.tbACamRingCurValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnACamClose
            // 
            this.btnACamClose.AutoSize = true;
            this.btnACamClose.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnACamClose.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnACamClose.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnACamClose.ForeColor = System.Drawing.Color.White;
            this.btnACamClose.Location = new System.Drawing.Point(750, 189);
            this.btnACamClose.Name = "btnACamClose";
            this.btnACamClose.Size = new System.Drawing.Size(132, 58);
            this.btnACamClose.TabIndex = 642;
            this.btnACamClose.Text = "CLOSE";
            this.btnACamClose.UseVisualStyleBackColor = false;
            this.btnACamClose.Click += new System.EventHandler(this.btnACamClose_Click);
            // 
            // btnACamSave
            // 
            this.btnACamSave.AutoSize = true;
            this.btnACamSave.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnACamSave.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnACamSave.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnACamSave.ForeColor = System.Drawing.Color.White;
            this.btnACamSave.Location = new System.Drawing.Point(611, 189);
            this.btnACamSave.Name = "btnACamSave";
            this.btnACamSave.Size = new System.Drawing.Size(132, 58);
            this.btnACamSave.TabIndex = 643;
            this.btnACamSave.Text = "SAVE";
            this.btnACamSave.UseVisualStyleBackColor = false;
            this.btnACamSave.Click += new System.EventHandler(this.btnACamSave_Click);
            // 
            // S_FORM_CAMERA_ALIGN_LIGHT
            // 
            this.ClientSize = new System.Drawing.Size(894, 259);
            this.Controls.Add(this.btnACamSave);
            this.Controls.Add(this.btnACamClose);
            this.Controls.Add(this.btnACamRingOn);
            this.Controls.Add(this.btnACamRingOff);
            this.Controls.Add(this.numAlignLightRing);
            this.Controls.Add(this.tbACamRingCurValue);
            this.Controls.Add(this.btnACamSpotOn);
            this.Controls.Add(this.btnACamSpotOff);
            this.Controls.Add(this.numAlignLightSpot);
            this.Controls.Add(this.tbACamSpotCurValue);
            this.Controls.Add(this.lbAlignLightRing);
            this.Controls.Add(this.lbAlignLightSpot);
            this.Controls.Add(this.lbAlignLightConfig);
            this.Name = "S_FORM_CAMERA_ALIGN_LIGHT";
            this.Text = "LIGHT CONTROL";
            ((System.ComponentModel.ISupportInitialize)(this.numAlignLightSpot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAlignLightRing)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lbAlignLightRing;
        private System.Windows.Forms.Label lbAlignLightSpot;
        private System.Windows.Forms.Label lbAlignLightConfig;
        private System.Windows.Forms.NumericUpDown numAlignLightSpot;
        private System.Windows.Forms.TextBox tbACamSpotCurValue;
        private System.Windows.Forms.Button btnACamSpotOn;
        private System.Windows.Forms.Button btnACamSpotOff;
        private System.Windows.Forms.Button btnACamRingOn;
        private System.Windows.Forms.Button btnACamRingOff;
        private System.Windows.Forms.NumericUpDown numAlignLightRing;
        private System.Windows.Forms.TextBox tbACamRingCurValue;
        private System.Windows.Forms.Button btnACamClose;
        private System.Windows.Forms.Button btnACamSave;

        #endregion

        //private System.Windows.Forms.Label label6;
        //private System.Windows.Forms.Label label7;
        //private System.Windows.Forms.Label label5;
        //private System.Windows.Forms.Button btnALightSpotOff;
        //private System.Windows.Forms.Button btnALightSpotOn;
        //private System.Windows.Forms.NumericUpDown numSetALightSpot;
        //private System.Windows.Forms.TextBox tbCurCamLightSpot;
        //private System.Windows.Forms.TextBox tbCurCamLightRing;
        //private System.Windows.Forms.NumericUpDown numSetALightRing;
        //private System.Windows.Forms.Button btnALightRingOff;
        //private System.Windows.Forms.Button btnALightRingOn;
    }
}