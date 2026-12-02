namespace Obj_SubGUI
{
    partial class P_FORM_SYSTEM_INIT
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
        private void InitializeComponent()
        {
            this.pbProgramInit = new System.Windows.Forms.ProgressBar();
            this.lbProgramInit = new System.Windows.Forms.Label();
            this.lbStatus = new System.Windows.Forms.Label();
            this.lbError = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pbProgramInit
            // 
            this.pbProgramInit.Location = new System.Drawing.Point(12, 174);
            this.pbProgramInit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pbProgramInit.Name = "pbProgramInit";
            this.pbProgramInit.Size = new System.Drawing.Size(445, 62);
            this.pbProgramInit.TabIndex = 0;
            // 
            // lbProgramInit
            // 
            this.lbProgramInit.AutoSize = true;
            this.lbProgramInit.Font = new System.Drawing.Font("맑은 고딕", 25F, System.Drawing.FontStyle.Bold);
            this.lbProgramInit.ForeColor = System.Drawing.Color.White;
            this.lbProgramInit.Location = new System.Drawing.Point(25, 9);
            this.lbProgramInit.Name = "lbProgramInit";
            this.lbProgramInit.Size = new System.Drawing.Size(421, 46);
            this.lbProgramInit.TabIndex = 1;
            this.lbProgramInit.Text = "PROGRAM INITIALIZING";
            // 
            // lbStatus
            // 
            this.lbStatus.AutoSize = true;
            this.lbStatus.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbStatus.ForeColor = System.Drawing.Color.White;
            this.lbStatus.Location = new System.Drawing.Point(12, 155);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(46, 17);
            this.lbStatus.TabIndex = 1;
            this.lbStatus.Text = "Status";
            // 
            // lbError
            // 
            this.lbError.AutoSize = true;
            this.lbError.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.lbError.ForeColor = System.Drawing.Color.White;
            this.lbError.Location = new System.Drawing.Point(12, 105);
            this.lbError.Name = "lbError";
            this.lbError.Size = new System.Drawing.Size(94, 28);
            this.lbError.TabIndex = 1;
            this.lbError.Text = "No Error";
            // 
            // P_FORM_SYSTEM_INIT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.ClientSize = new System.Drawing.Size(469, 251);
            this.ControlBox = false;
            this.Controls.Add(this.lbStatus);
            this.Controls.Add(this.lbError);
            this.Controls.Add(this.lbProgramInit);
            this.Controls.Add(this.pbProgramInit);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P_FORM_SYSTEM_INIT";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Initialize";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar pbProgramInit;
        private System.Windows.Forms.Label lbProgramInit;
        private System.Windows.Forms.Label lbStatus;
        private System.Windows.Forms.Label lbError;
    }
}

