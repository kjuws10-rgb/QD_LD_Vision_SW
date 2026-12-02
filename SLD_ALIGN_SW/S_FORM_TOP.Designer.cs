namespace SLD_ALIGN_SW
{
    partial class S_FORM_TOP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(S_FORM_TOP));
            this.cbRunMode = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnMinimum = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbProgramMode = new System.Windows.Forms.Label();
            this.lbDataTime = new System.Windows.Forms.Label();
            this.timerDataUpdate = new System.Windows.Forms.Timer(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.cmnDeviceTool = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.plcCommToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lightControlCommToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbAlarm = new System.Windows.Forms.Label();
            this.serialLightControl = new System.IO.Ports.SerialPort(this.components);
            this.lalProcStatus = new System.Windows.Forms.Label();
            this.lbPlcAlive = new System.Windows.Forms.Label();
            this.lbVisionAlive = new System.Windows.Forms.Label();
            this.btnPlcAlarmReset = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.cmnDeviceTool.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbRunMode
            // 
            this.cbRunMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.cbRunMode.BackColor = System.Drawing.Color.Gainsboro;
            this.cbRunMode.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbRunMode.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.cbRunMode.Location = new System.Drawing.Point(1514, 10);
            this.cbRunMode.Name = "cbRunMode";
            this.cbRunMode.Size = new System.Drawing.Size(156, 59);
            this.cbRunMode.TabIndex = 2;
            this.cbRunMode.Text = "MANUAL";
            this.cbRunMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbRunMode.UseVisualStyleBackColor = false;
            this.cbRunMode.CheckedChanged += new System.EventHandler(this.cbRunMode_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 30F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(267, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(313, 54);
            this.label1.TabIndex = 3;
            this.label1.Text = "8G SLD VISION";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMinimum
            // 
            this.btnMinimum.AutoSize = true;
            this.btnMinimum.BackColor = System.Drawing.Color.Black;
            this.btnMinimum.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMinimum.ForeColor = System.Drawing.Color.White;
            this.btnMinimum.Location = new System.Drawing.Point(1680, 2);
            this.btnMinimum.Name = "btnMinimum";
            this.btnMinimum.Size = new System.Drawing.Size(230, 25);
            this.btnMinimum.TabIndex = 201;
            this.btnMinimum.Text = "MINIMUM";
            this.btnMinimum.UseVisualStyleBackColor = false;
            this.btnMinimum.Click += new System.EventHandler(this.btnMinimum_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.panel1.Controls.Add(this.lbProgramMode);
            this.panel1.Controls.Add(this.lbDataTime);
            this.panel1.ForeColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(1680, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 47);
            this.panel1.TabIndex = 200;
            // 
            // lbProgramMode
            // 
            this.lbProgramMode.AutoSize = true;
            this.lbProgramMode.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lbProgramMode.ForeColor = System.Drawing.Color.White;
            this.lbProgramMode.Location = new System.Drawing.Point(166, 29);
            this.lbProgramMode.Name = "lbProgramMode";
            this.lbProgramMode.Size = new System.Drawing.Size(46, 19);
            this.lbProgramMode.TabIndex = 3;
            this.lbProgramMode.Text = "None";
            // 
            // lbDataTime
            // 
            this.lbDataTime.AutoSize = true;
            this.lbDataTime.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lbDataTime.ForeColor = System.Drawing.Color.White;
            this.lbDataTime.Location = new System.Drawing.Point(8, 4);
            this.lbDataTime.Name = "lbDataTime";
            this.lbDataTime.Size = new System.Drawing.Size(26, 25);
            this.lbDataTime.TabIndex = 3;
            this.lbDataTime.Text = "--";
            // 
            // timerDataUpdate
            // 
            this.timerDataUpdate.Tick += new System.EventHandler(this.timerDataUpdate_Tick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(12, 10);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(249, 59);
            this.button1.TabIndex = 202;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // cmnDeviceTool
            // 
            this.cmnDeviceTool.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.plcCommToolStripMenuItem,
            this.lightControlCommToolStripMenuItem});
            this.cmnDeviceTool.Name = "cmnCameraTool";
            this.cmnDeviceTool.Size = new System.Drawing.Size(344, 68);
            // 
            // plcCommToolStripMenuItem
            // 
            this.plcCommToolStripMenuItem.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plcCommToolStripMenuItem.Name = "plcCommToolStripMenuItem";
            this.plcCommToolStripMenuItem.Size = new System.Drawing.Size(343, 32);
            this.plcCommToolStripMenuItem.Text = "PLC Re-Connection";
            this.plcCommToolStripMenuItem.Click += new System.EventHandler(this.plcCommToolStripMenuItem_Click);
            // 
            // lightControlCommToolStripMenuItem
            // 
            this.lightControlCommToolStripMenuItem.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.lightControlCommToolStripMenuItem.Name = "lightControlCommToolStripMenuItem";
            this.lightControlCommToolStripMenuItem.Size = new System.Drawing.Size(343, 32);
            this.lightControlCommToolStripMenuItem.Text = "LightControl Re-Connection";
            this.lightControlCommToolStripMenuItem.Click += new System.EventHandler(this.lightControlCommToolStripMenuItem_Click);
            // 
            // lbAlarm
            // 
            this.lbAlarm.BackColor = System.Drawing.Color.White;
            this.lbAlarm.Font = new System.Drawing.Font("맑은 고딕", 6F, System.Drawing.FontStyle.Bold);
            this.lbAlarm.Location = new System.Drawing.Point(1198, 10);
            this.lbAlarm.Name = "lbAlarm";
            this.lbAlarm.Size = new System.Drawing.Size(63, 59);
            this.lbAlarm.TabIndex = 204;
            this.lbAlarm.Text = "NO ALARM";
            this.lbAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // serialLightControl
            // 
            this.serialLightControl.BaudRate = 19200;
            // 
            // lalProcStatus
            // 
            this.lalProcStatus.BackColor = System.Drawing.Color.Black;
            this.lalProcStatus.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.lalProcStatus.ForeColor = System.Drawing.Color.LimeGreen;
            this.lalProcStatus.Location = new System.Drawing.Point(586, 10);
            this.lalProcStatus.Name = "lalProcStatus";
            this.lalProcStatus.Size = new System.Drawing.Size(461, 59);
            this.lalProcStatus.TabIndex = 205;
            this.lalProcStatus.Text = "lal";
            this.lalProcStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbPlcAlive
            // 
            this.lbPlcAlive.BackColor = System.Drawing.Color.White;
            this.lbPlcAlive.Font = new System.Drawing.Font("맑은 고딕", 6F, System.Drawing.FontStyle.Bold);
            this.lbPlcAlive.Location = new System.Drawing.Point(1130, 10);
            this.lbPlcAlive.Name = "lbPlcAlive";
            this.lbPlcAlive.Size = new System.Drawing.Size(63, 59);
            this.lbPlcAlive.TabIndex = 207;
            this.lbPlcAlive.Text = "PLC ALIVE";
            this.lbPlcAlive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbVisionAlive
            // 
            this.lbVisionAlive.BackColor = System.Drawing.Color.White;
            this.lbVisionAlive.Font = new System.Drawing.Font("맑은 고딕", 6F, System.Drawing.FontStyle.Bold);
            this.lbVisionAlive.Location = new System.Drawing.Point(1062, 10);
            this.lbVisionAlive.Name = "lbVisionAlive";
            this.lbVisionAlive.Size = new System.Drawing.Size(63, 59);
            this.lbVisionAlive.TabIndex = 208;
            this.lbVisionAlive.Text = "VISION ALIVE";
            this.lbVisionAlive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlcAlarmReset
            // 
            this.btnPlcAlarmReset.BackColor = System.Drawing.Color.Gainsboro;
            this.btnPlcAlarmReset.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnPlcAlarmReset.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnPlcAlarmReset.Location = new System.Drawing.Point(1355, 10);
            this.btnPlcAlarmReset.Name = "btnPlcAlarmReset";
            this.btnPlcAlarmReset.Size = new System.Drawing.Size(156, 59);
            this.btnPlcAlarmReset.TabIndex = 502;
            this.btnPlcAlarmReset.Text = "PLC ALARM RESET";
            this.btnPlcAlarmReset.UseVisualStyleBackColor = false;
            this.btnPlcAlarmReset.Click += new System.EventHandler(this.btnPlcAlarmReset_Click);
            // 
            // S_FORM_TOP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.ClientSize = new System.Drawing.Size(1915, 78);
            this.ContextMenuStrip = this.cmnDeviceTool;
            this.Controls.Add(this.btnPlcAlarmReset);
            this.Controls.Add(this.lbPlcAlive);
            this.Controls.Add(this.lbVisionAlive);
            this.Controls.Add(this.lalProcStatus);
            this.Controls.Add(this.lbAlarm);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnMinimum);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbRunMode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "S_FORM_TOP";
            this.Text = "S_FORM_TOP";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.cmnDeviceTool.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.CheckBox cbRunMode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnMinimum;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label lbProgramMode;
        private System.Windows.Forms.Label lbDataTime;
        public System.Windows.Forms.Timer timerDataUpdate;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ContextMenuStrip cmnDeviceTool;
        private System.Windows.Forms.ToolStripMenuItem plcCommToolStripMenuItem;
        private System.Windows.Forms.Label lbAlarm;
        private System.IO.Ports.SerialPort serialLightControl;
        private System.Windows.Forms.ToolStripMenuItem lightControlCommToolStripMenuItem;
        private System.Windows.Forms.Label lalProcStatus;
        public System.Windows.Forms.Label lbPlcAlive;
        private System.Windows.Forms.Label lbVisionAlive;
        public System.Windows.Forms.Button btnPlcAlarmReset;
    }
}