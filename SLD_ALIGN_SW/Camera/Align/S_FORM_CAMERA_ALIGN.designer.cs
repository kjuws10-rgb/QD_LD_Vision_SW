namespace SLD_ALIGN_SW
{
    partial class S_FORM_CAMERA_ALIGN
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
            this.hCamDisplay = new HalconDotNet.HSmartWindowControl();
            this.cmnCameraTool = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.markModelSetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.glassgrayCreateModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.glassgrayROICreateModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.glassgrayDRAWCreateModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.glassshapeCreateModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.glassshapeROICreateModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.glassshapeDRAWCreateModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.camParamSetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lightControlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerDataUpdate = new System.Windows.Forms.Timer(this.components);
            this.plCamResult = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbCamStatus = new System.Windows.Forms.Label();
            this.lbCamMode = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.tbImgIntensity = new System.Windows.Forms.TextBox();
            this.tbAlignMarkScore = new System.Windows.Forms.TextBox();
            this.tbAlignMarkScale = new System.Windows.Forms.TextBox();
            this.tbAlignMarkYPos = new System.Windows.Forms.TextBox();
            this.tbAlignMarkXPos = new System.Windows.Forms.TextBox();
            this.tbTargetYPos = new System.Windows.Forms.TextBox();
            this.tbTargetXPos = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.tbImgProcessTime = new System.Windows.Forms.TextBox();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.tbAlignMarkMatch = new System.Windows.Forms.TextBox();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.cmnCameraTool.SuspendLayout();
            this.plCamResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // hCamDisplay
            // 
            this.hCamDisplay.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hCamDisplay.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hCamDisplay.ContextMenuStrip = this.cmnCameraTool;
            this.hCamDisplay.HDoubleClickToFitContent = true;
            this.hCamDisplay.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hCamDisplay.HImagePart = new System.Drawing.Rectangle(0, 0, 2448, 2048);
            this.hCamDisplay.HKeepAspectRatio = true;
            this.hCamDisplay.HMoveContent = true;
            this.hCamDisplay.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hCamDisplay.Location = new System.Drawing.Point(0, 0);
            this.hCamDisplay.Margin = new System.Windows.Forms.Padding(0);
            this.hCamDisplay.Name = "hCamDisplay";
            this.hCamDisplay.Size = new System.Drawing.Size(521, 436);
            this.hCamDisplay.TabIndex = 0;
            this.hCamDisplay.WindowSize = new System.Drawing.Size(521, 436);
            this.hCamDisplay.Click += new System.EventHandler(this.hCamDisplay_Click);
            // 
            // cmnCameraTool
            // 
            this.cmnCameraTool.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.markModelSetToolStripMenuItem,
            this.camParamSetToolStripMenuItem,
            this.lightControlToolStripMenuItem});
            this.cmnCameraTool.Name = "cmnCameraTool";
            this.cmnCameraTool.Size = new System.Drawing.Size(219, 100);
            // 
            // markModelSetToolStripMenuItem
            // 
            this.markModelSetToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.glassgrayCreateModelToolStripMenuItem,
            this.glassshapeCreateModelToolStripMenuItem});
            this.markModelSetToolStripMenuItem.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.markModelSetToolStripMenuItem.Name = "markModelSetToolStripMenuItem";
            this.markModelSetToolStripMenuItem.Size = new System.Drawing.Size(218, 32);
            this.markModelSetToolStripMenuItem.Text = "Mark Model";
            // 
            // glassgrayCreateModelToolStripMenuItem
            // 
            this.glassgrayCreateModelToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.glassgrayROICreateModelToolStripMenuItem,
            this.glassgrayDRAWCreateModelToolStripMenuItem});
            this.glassgrayCreateModelToolStripMenuItem.Name = "glassgrayCreateModelToolStripMenuItem";
            this.glassgrayCreateModelToolStripMenuItem.Size = new System.Drawing.Size(147, 32);
            this.glassgrayCreateModelToolStripMenuItem.Text = "GRAY";
            // 
            // glassgrayROICreateModelToolStripMenuItem
            // 
            this.glassgrayROICreateModelToolStripMenuItem.Name = "glassgrayROICreateModelToolStripMenuItem";
            this.glassgrayROICreateModelToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.glassgrayROICreateModelToolStripMenuItem.Text = "ROI MODEL";
            this.glassgrayROICreateModelToolStripMenuItem.Click += new System.EventHandler(this.glassgrayROICreateModelToolStripMenuItem_Click);
            // 
            // glassgrayDRAWCreateModelToolStripMenuItem
            // 
            this.glassgrayDRAWCreateModelToolStripMenuItem.Name = "glassgrayDRAWCreateModelToolStripMenuItem";
            this.glassgrayDRAWCreateModelToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.glassgrayDRAWCreateModelToolStripMenuItem.Text = "DRAW MODEL";
            this.glassgrayDRAWCreateModelToolStripMenuItem.Click += new System.EventHandler(this.glassgrayDRAWCreateModelToolStripMenuItem_Click);
            // 
            // glassshapeCreateModelToolStripMenuItem
            // 
            this.glassshapeCreateModelToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.glassshapeROICreateModelToolStripMenuItem,
            this.glassshapeDRAWCreateModelToolStripMenuItem});
            this.glassshapeCreateModelToolStripMenuItem.Name = "glassshapeCreateModelToolStripMenuItem";
            this.glassshapeCreateModelToolStripMenuItem.Size = new System.Drawing.Size(147, 32);
            this.glassshapeCreateModelToolStripMenuItem.Text = "SHAPE";
            // 
            // glassshapeROICreateModelToolStripMenuItem
            // 
            this.glassshapeROICreateModelToolStripMenuItem.Name = "glassshapeROICreateModelToolStripMenuItem";
            this.glassshapeROICreateModelToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.glassshapeROICreateModelToolStripMenuItem.Text = "ROI MODEL";
            this.glassshapeROICreateModelToolStripMenuItem.Click += new System.EventHandler(this.glassshapeROICreateModelToolStripMenuItem_Click);
            // 
            // glassshapeDRAWCreateModelToolStripMenuItem
            // 
            this.glassshapeDRAWCreateModelToolStripMenuItem.Name = "glassshapeDRAWCreateModelToolStripMenuItem";
            this.glassshapeDRAWCreateModelToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.glassshapeDRAWCreateModelToolStripMenuItem.Text = "DRAW MODEL";
            this.glassshapeDRAWCreateModelToolStripMenuItem.Click += new System.EventHandler(this.glassshapeDRAWCreateModelToolStripMenuItem_Click);
            // 
            // camParamSetToolStripMenuItem
            // 
            this.camParamSetToolStripMenuItem.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.camParamSetToolStripMenuItem.Name = "camParamSetToolStripMenuItem";
            this.camParamSetToolStripMenuItem.Size = new System.Drawing.Size(218, 32);
            this.camParamSetToolStripMenuItem.Text = "Camera Param";
            this.camParamSetToolStripMenuItem.Click += new System.EventHandler(this.camParamSetToolStripMenuItem_Click);
            // 
            // lightControlToolStripMenuItem
            // 
            this.lightControlToolStripMenuItem.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.lightControlToolStripMenuItem.Name = "lightControlToolStripMenuItem";
            this.lightControlToolStripMenuItem.Size = new System.Drawing.Size(218, 32);
            this.lightControlToolStripMenuItem.Text = "Light Control";
            this.lightControlToolStripMenuItem.Click += new System.EventHandler(this.lightControlToolStripMenuItem_Click);
            // 
            // timerDataUpdate
            // 
            this.timerDataUpdate.Interval = 200;
            this.timerDataUpdate.Tick += new System.EventHandler(this.timerDataUpdate_Tick);
            // 
            // plCamResult
            // 
            this.plCamResult.BackColor = System.Drawing.Color.Transparent;
            this.plCamResult.Controls.Add(this.textBox12);
            this.plCamResult.Controls.Add(this.label2);
            this.plCamResult.Controls.Add(this.textBox13);
            this.plCamResult.Controls.Add(this.label1);
            this.plCamResult.Controls.Add(this.label6);
            this.plCamResult.Controls.Add(this.label5);
            this.plCamResult.Controls.Add(this.textBox8);
            this.plCamResult.Controls.Add(this.label4);
            this.plCamResult.Controls.Add(this.textBox3);
            this.plCamResult.Controls.Add(this.lbCamStatus);
            this.plCamResult.Controls.Add(this.textBox4);
            this.plCamResult.Controls.Add(this.textBox10);
            this.plCamResult.Controls.Add(this.textBox2);
            this.plCamResult.Controls.Add(this.lbCamMode);
            this.plCamResult.Controls.Add(this.textBox9);
            this.plCamResult.Controls.Add(this.textBox6);
            this.plCamResult.Controls.Add(this.textBox5);
            this.plCamResult.Controls.Add(this.tbImgIntensity);
            this.plCamResult.Controls.Add(this.tbAlignMarkScore);
            this.plCamResult.Controls.Add(this.tbAlignMarkScale);
            this.plCamResult.Controls.Add(this.textBox7);
            this.plCamResult.Controls.Add(this.tbAlignMarkYPos);
            this.plCamResult.Controls.Add(this.tbAlignMarkXPos);
            this.plCamResult.Controls.Add(this.tbTargetYPos);
            this.plCamResult.Controls.Add(this.tbTargetXPos);
            this.plCamResult.Location = new System.Drawing.Point(524, -1);
            this.plCamResult.Name = "plCamResult";
            this.plCamResult.Size = new System.Drawing.Size(140, 436);
            this.plCamResult.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 308);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 29);
            this.label2.TabIndex = 25;
            this.label2.Text = "INFORMATION";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 29);
            this.label1.TabIndex = 24;
            this.label1.Text = "RESULT (MARK)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox8
            // 
            this.textBox8.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox8.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox8.ForeColor = System.Drawing.Color.Black;
            this.textBox8.Location = new System.Drawing.Point(0, 187);
            this.textBox8.Name = "textBox8";
            this.textBox8.ReadOnly = true;
            this.textBox8.Size = new System.Drawing.Size(62, 16);
            this.textBox8.TabIndex = 20;
            this.textBox8.Text = "Score(%)";
            this.textBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox10
            // 
            this.textBox10.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox10.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox10.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox10.ForeColor = System.Drawing.Color.Black;
            this.textBox10.Location = new System.Drawing.Point(0, 169);
            this.textBox10.Name = "textBox10";
            this.textBox10.ReadOnly = true;
            this.textBox10.Size = new System.Drawing.Size(62, 16);
            this.textBox10.TabIndex = 21;
            this.textBox10.Text = "Scale(%)";
            this.textBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox12
            // 
            this.textBox12.BackColor = System.Drawing.Color.White;
            this.textBox12.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox12.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox12.ForeColor = System.Drawing.Color.Black;
            this.textBox12.Location = new System.Drawing.Point(63, 187);
            this.textBox12.Name = "textBox12";
            this.textBox12.ReadOnly = true;
            this.textBox12.Size = new System.Drawing.Size(80, 16);
            this.textBox12.TabIndex = 22;
            this.textBox12.Text = "-";
            this.textBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox13
            // 
            this.textBox13.BackColor = System.Drawing.Color.White;
            this.textBox13.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox13.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox13.ForeColor = System.Drawing.Color.Black;
            this.textBox13.Location = new System.Drawing.Point(63, 169);
            this.textBox13.Name = "textBox13";
            this.textBox13.ReadOnly = true;
            this.textBox13.Size = new System.Drawing.Size(80, 16);
            this.textBox13.TabIndex = 23;
            this.textBox13.Text = "-";
            this.textBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(0, 102);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(143, 29);
            this.label6.TabIndex = 19;
            this.label6.Text = "RESULT (TARGET)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(0, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 20);
            this.label5.TabIndex = 18;
            this.label5.Text = "MODE";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(143, 20);
            this.label4.TabIndex = 17;
            this.label4.Text = "STATUS";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbCamStatus
            // 
            this.lbCamStatus.BackColor = System.Drawing.Color.Gainsboro;
            this.lbCamStatus.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCamStatus.Location = new System.Drawing.Point(0, 22);
            this.lbCamStatus.Name = "lbCamStatus";
            this.lbCamStatus.Size = new System.Drawing.Size(143, 27);
            this.lbCamStatus.TabIndex = 16;
            this.lbCamStatus.Text = "none";
            this.lbCamStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbCamMode
            // 
            this.lbCamMode.BackColor = System.Drawing.Color.Gainsboro;
            this.lbCamMode.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCamMode.Location = new System.Drawing.Point(0, 73);
            this.lbCamMode.Name = "lbCamMode";
            this.lbCamMode.Size = new System.Drawing.Size(143, 27);
            this.lbCamMode.TabIndex = 2;
            this.lbCamMode.Text = "none";
            this.lbCamMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox5
            // 
            this.textBox5.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox5.ForeColor = System.Drawing.Color.Black;
            this.textBox5.Location = new System.Drawing.Point(0, 236);
            this.textBox5.Name = "textBox5";
            this.textBox5.ReadOnly = true;
            this.textBox5.Size = new System.Drawing.Size(62, 16);
            this.textBox5.TabIndex = 10;
            this.textBox5.Text = "X (px)";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox6
            // 
            this.textBox6.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox6.ForeColor = System.Drawing.Color.Black;
            this.textBox6.Location = new System.Drawing.Point(0, 133);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(62, 16);
            this.textBox6.TabIndex = 10;
            this.textBox6.Text = "X (px)";
            this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.ForeColor = System.Drawing.Color.Black;
            this.textBox3.Location = new System.Drawing.Point(0, 339);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(62, 16);
            this.textBox3.TabIndex = 11;
            this.textBox3.Text = "Gray-Lv";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox9
            // 
            this.textBox9.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox9.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox9.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox9.ForeColor = System.Drawing.Color.Black;
            this.textBox9.Location = new System.Drawing.Point(0, 290);
            this.textBox9.Name = "textBox9";
            this.textBox9.ReadOnly = true;
            this.textBox9.Size = new System.Drawing.Size(62, 16);
            this.textBox9.TabIndex = 11;
            this.textBox9.Text = "Score(%)";
            this.textBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.ForeColor = System.Drawing.Color.Black;
            this.textBox2.Location = new System.Drawing.Point(0, 272);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(62, 16);
            this.textBox2.TabIndex = 11;
            this.textBox2.Text = "Scale(%)";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.ForeColor = System.Drawing.Color.Black;
            this.textBox4.Location = new System.Drawing.Point(0, 254);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new System.Drawing.Size(62, 16);
            this.textBox4.TabIndex = 11;
            this.textBox4.Text = "Y (px)";
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox7
            // 
            this.textBox7.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox7.ForeColor = System.Drawing.Color.Black;
            this.textBox7.Location = new System.Drawing.Point(0, 151);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(62, 16);
            this.textBox7.TabIndex = 11;
            this.textBox7.Text = "Y (px)";
            this.textBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbImgIntensity
            // 
            this.tbImgIntensity.BackColor = System.Drawing.Color.White;
            this.tbImgIntensity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbImgIntensity.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbImgIntensity.ForeColor = System.Drawing.Color.Black;
            this.tbImgIntensity.Location = new System.Drawing.Point(63, 339);
            this.tbImgIntensity.Name = "tbImgIntensity";
            this.tbImgIntensity.ReadOnly = true;
            this.tbImgIntensity.Size = new System.Drawing.Size(80, 16);
            this.tbImgIntensity.TabIndex = 12;
            this.tbImgIntensity.Text = "-";
            this.tbImgIntensity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbAlignMarkScore
            // 
            this.tbAlignMarkScore.BackColor = System.Drawing.Color.White;
            this.tbAlignMarkScore.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbAlignMarkScore.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAlignMarkScore.ForeColor = System.Drawing.Color.Black;
            this.tbAlignMarkScore.Location = new System.Drawing.Point(63, 290);
            this.tbAlignMarkScore.Name = "tbAlignMarkScore";
            this.tbAlignMarkScore.ReadOnly = true;
            this.tbAlignMarkScore.Size = new System.Drawing.Size(80, 16);
            this.tbAlignMarkScore.TabIndex = 12;
            this.tbAlignMarkScore.Text = "-";
            this.tbAlignMarkScore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbAlignMarkScale
            // 
            this.tbAlignMarkScale.BackColor = System.Drawing.Color.White;
            this.tbAlignMarkScale.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbAlignMarkScale.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAlignMarkScale.ForeColor = System.Drawing.Color.Black;
            this.tbAlignMarkScale.Location = new System.Drawing.Point(63, 272);
            this.tbAlignMarkScale.Name = "tbAlignMarkScale";
            this.tbAlignMarkScale.ReadOnly = true;
            this.tbAlignMarkScale.Size = new System.Drawing.Size(80, 16);
            this.tbAlignMarkScale.TabIndex = 12;
            this.tbAlignMarkScale.Text = "-";
            this.tbAlignMarkScale.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbAlignMarkYPos
            // 
            this.tbAlignMarkYPos.BackColor = System.Drawing.Color.White;
            this.tbAlignMarkYPos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbAlignMarkYPos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAlignMarkYPos.ForeColor = System.Drawing.Color.Black;
            this.tbAlignMarkYPos.Location = new System.Drawing.Point(63, 254);
            this.tbAlignMarkYPos.Name = "tbAlignMarkYPos";
            this.tbAlignMarkYPos.ReadOnly = true;
            this.tbAlignMarkYPos.Size = new System.Drawing.Size(80, 16);
            this.tbAlignMarkYPos.TabIndex = 12;
            this.tbAlignMarkYPos.Text = "-";
            this.tbAlignMarkYPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbAlignMarkXPos
            // 
            this.tbAlignMarkXPos.BackColor = System.Drawing.Color.White;
            this.tbAlignMarkXPos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbAlignMarkXPos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAlignMarkXPos.ForeColor = System.Drawing.Color.Black;
            this.tbAlignMarkXPos.Location = new System.Drawing.Point(63, 236);
            this.tbAlignMarkXPos.Name = "tbAlignMarkXPos";
            this.tbAlignMarkXPos.ReadOnly = true;
            this.tbAlignMarkXPos.Size = new System.Drawing.Size(80, 16);
            this.tbAlignMarkXPos.TabIndex = 13;
            this.tbAlignMarkXPos.Text = "-";
            this.tbAlignMarkXPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbTargetYPos
            // 
            this.tbTargetYPos.BackColor = System.Drawing.Color.White;
            this.tbTargetYPos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTargetYPos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTargetYPos.ForeColor = System.Drawing.Color.Black;
            this.tbTargetYPos.Location = new System.Drawing.Point(63, 151);
            this.tbTargetYPos.Name = "tbTargetYPos";
            this.tbTargetYPos.ReadOnly = true;
            this.tbTargetYPos.Size = new System.Drawing.Size(80, 16);
            this.tbTargetYPos.TabIndex = 13;
            this.tbTargetYPos.Text = "-";
            this.tbTargetYPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbTargetXPos
            // 
            this.tbTargetXPos.BackColor = System.Drawing.Color.White;
            this.tbTargetXPos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTargetXPos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTargetXPos.ForeColor = System.Drawing.Color.Black;
            this.tbTargetXPos.Location = new System.Drawing.Point(63, 133);
            this.tbTargetXPos.Name = "tbTargetXPos";
            this.tbTargetXPos.ReadOnly = true;
            this.tbTargetXPos.Size = new System.Drawing.Size(80, 16);
            this.tbTargetXPos.TabIndex = 13;
            this.tbTargetXPos.Text = "-";
            this.tbTargetXPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 8F, System.Drawing.FontStyle.Bold);
            this.textBox1.ForeColor = System.Drawing.Color.Gray;
            this.textBox1.Location = new System.Drawing.Point(350, 394);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(57, 15);
            this.textBox1.TabIndex = 14;
            this.textBox1.Text = "Proc-Time";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbImgProcessTime
            // 
            this.tbImgProcessTime.BackColor = System.Drawing.Color.White;
            this.tbImgProcessTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbImgProcessTime.Font = new System.Drawing.Font("맑은 고딕", 8F, System.Drawing.FontStyle.Bold);
            this.tbImgProcessTime.ForeColor = System.Drawing.Color.Black;
            this.tbImgProcessTime.Location = new System.Drawing.Point(408, 394);
            this.tbImgProcessTime.Name = "tbImgProcessTime";
            this.tbImgProcessTime.ReadOnly = true;
            this.tbImgProcessTime.Size = new System.Drawing.Size(80, 15);
            this.tbImgProcessTime.TabIndex = 15;
            this.tbImgProcessTime.Text = "-";
            this.tbImgProcessTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox11
            // 
            this.textBox11.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.textBox11.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox11.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.textBox11.ForeColor = System.Drawing.Color.Gray;
            this.textBox11.Location = new System.Drawing.Point(350, 415);
            this.textBox11.Name = "textBox11";
            this.textBox11.ReadOnly = true;
            this.textBox11.Size = new System.Drawing.Size(57, 18);
            this.textBox11.TabIndex = 11;
            this.textBox11.Text = "Match";
            this.textBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbAlignMarkMatch
            // 
            this.tbAlignMarkMatch.BackColor = System.Drawing.Color.White;
            this.tbAlignMarkMatch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbAlignMarkMatch.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tbAlignMarkMatch.ForeColor = System.Drawing.Color.Black;
            this.tbAlignMarkMatch.Location = new System.Drawing.Point(408, 415);
            this.tbAlignMarkMatch.Name = "tbAlignMarkMatch";
            this.tbAlignMarkMatch.ReadOnly = true;
            this.tbAlignMarkMatch.Size = new System.Drawing.Size(80, 18);
            this.tbAlignMarkMatch.TabIndex = 12;
            this.tbAlignMarkMatch.Text = "-";
            this.tbAlignMarkMatch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // S_FORM_CAMERA_ALIGN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(666, 438);
            this.Controls.Add(this.plCamResult);
            this.Controls.Add(this.hCamDisplay);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.tbImgProcessTime);
            this.Controls.Add(this.tbAlignMarkMatch);
            this.Controls.Add(this.textBox11);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "S_FORM_CAMERA_ALIGN";
            this.Text = "SUB_FORM_HCAMERA";
            this.cmnCameraTool.ResumeLayout(false);
            this.plCamResult.ResumeLayout(false);
            this.plCamResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private HalconDotNet.HSmartWindowControl hCamDisplay;
        private System.Windows.Forms.Timer timerDataUpdate;
        private System.Windows.Forms.Panel plCamResult;
        private System.Windows.Forms.Label lbCamMode;
        private System.Windows.Forms.ToolStripMenuItem markModelSetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lightControlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem camParamSetToolStripMenuItem;
        private System.Windows.Forms.HelpProvider helpProvider1;
        public System.Windows.Forms.TextBox textBox1;
        public System.Windows.Forms.TextBox tbImgProcessTime;
        public System.Windows.Forms.TextBox textBox5;
        public System.Windows.Forms.TextBox textBox6;
        public System.Windows.Forms.TextBox textBox3;
        public System.Windows.Forms.TextBox textBox11;
        public System.Windows.Forms.TextBox textBox9;
        public System.Windows.Forms.TextBox textBox2;
        public System.Windows.Forms.TextBox textBox4;
        public System.Windows.Forms.TextBox textBox7;
        public System.Windows.Forms.TextBox tbImgIntensity;
        public System.Windows.Forms.TextBox tbAlignMarkMatch;
        public System.Windows.Forms.TextBox tbAlignMarkScore;
        public System.Windows.Forms.TextBox tbAlignMarkScale;
        public System.Windows.Forms.TextBox tbAlignMarkYPos;
        public System.Windows.Forms.TextBox tbAlignMarkXPos;
        public System.Windows.Forms.TextBox tbTargetYPos;
        public System.Windows.Forms.TextBox tbTargetXPos;
        private System.Windows.Forms.ToolStripMenuItem glassgrayCreateModelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem glassshapeCreateModelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem glassgrayROICreateModelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem glassgrayDRAWCreateModelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem glassshapeROICreateModelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem glassshapeDRAWCreateModelToolStripMenuItem;
        public System.Windows.Forms.ContextMenuStrip cmnCameraTool;
        private System.Windows.Forms.Label lbCamStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox textBox8;
        public System.Windows.Forms.TextBox textBox10;
        public System.Windows.Forms.TextBox textBox12;
        public System.Windows.Forms.TextBox textBox13;
        private System.Windows.Forms.Label label6;
    }
}