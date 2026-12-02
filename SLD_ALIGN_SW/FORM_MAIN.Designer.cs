namespace SLD_ALIGN_SW
{
    partial class FORM_MAIN
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        /*
         * 설명 : Component 초기화
         * 변수 : None
         * 출력 : None
         * */
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelTop = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelExit = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnAbort = new System.Windows.Forms.Button();
            this.panelAbort = new System.Windows.Forms.Panel();
            this.timerInit = new System.Windows.Forms.Timer(this.components);
            this.timerDataUpdate = new System.Windows.Forms.Timer(this.components);
            this.panelExit.SuspendLayout();
            this.panelAbort.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.panelTop.Location = new System.Drawing.Point(2, 1);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1915, 78);
            this.panelTop.TabIndex = 0;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.panelBottom.Location = new System.Drawing.Point(2, 995);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1503, 90);
            this.panelBottom.TabIndex = 1;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.SystemColors.Window;
            this.panelMain.Location = new System.Drawing.Point(2, 82);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1915, 910);
            this.panelMain.TabIndex = 3;
            // 
            // panelExit
            // 
            this.panelExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.panelExit.Controls.Add(this.btnExit);
            this.panelExit.Location = new System.Drawing.Point(1717, 995);
            this.panelExit.Name = "panelExit";
            this.panelExit.Size = new System.Drawing.Size(200, 100);
            this.panelExit.TabIndex = 1;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnExit.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(37, 16);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(119, 44);
            this.btnExit.TabIndex = 0;
            this.btnExit.Text = "button1";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnAbort
            // 
            this.btnAbort.BackColor = System.Drawing.Color.LightCoral;
            this.btnAbort.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAbort.ForeColor = System.Drawing.Color.White;
            this.btnAbort.Location = new System.Drawing.Point(35, 16);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(119, 44);
            this.btnAbort.TabIndex = 0;
            this.btnAbort.Text = " Button2";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btnAbort_Click);
            // 
            // panelAbort
            // 
            this.panelAbort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.panelAbort.Controls.Add(this.btnAbort);
            this.panelAbort.Location = new System.Drawing.Point(1511, 995);
            this.panelAbort.Name = "panelAbort";
            this.panelAbort.Size = new System.Drawing.Size(200, 90);
            this.panelAbort.TabIndex = 1;
            // 
            // timerInit
            // 
            this.timerInit.Interval = 200;
            this.timerInit.Tick += new System.EventHandler(this.timerInit_Tick);
            // 
            // timerDataUpdate
            // 
            this.timerDataUpdate.Interval = 200;
            this.timerDataUpdate.Tick += new System.EventHandler(this.timerDataUpdate_Tick);
            // 
            // FORM_MAIN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelAbort);
            this.Controls.Add(this.panelExit);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FORM_MAIN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPS Aligner";
            this.panelExit.ResumeLayout(false);
            this.panelAbort.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Panel panelTop;
        public System.Windows.Forms.Panel panelBottom;
        public System.Windows.Forms.Panel panelMain;
        public System.Windows.Forms.Panel panelExit;
        public System.Windows.Forms.Button btnExit;
        public System.Windows.Forms.Panel panelAbort;
        public System.Windows.Forms.Button btnAbort;
        public System.Windows.Forms.Timer timerInit;
        public System.Windows.Forms.Timer timerDataUpdate;

    }
}

