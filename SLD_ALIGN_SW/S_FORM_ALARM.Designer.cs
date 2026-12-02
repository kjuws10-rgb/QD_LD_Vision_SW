namespace SLD_ALIGN_SW
{
    partial class S_FROM_ALARM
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
            this.btnFAlarmClose = new System.Windows.Forms.Button();
            this.btnFAlarmClear = new System.Windows.Forms.Button();
            this.tbFAlarmDetail = new System.Windows.Forms.TextBox();
            this.dgvFAlarmMessage = new System.Windows.Forms.DataGridView();
            this.lbFine1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFAlarmMessage)).BeginInit();
            this.SuspendLayout();
            // 
            // btnFAlarmClose
            // 
            this.btnFAlarmClose.BackColor = System.Drawing.Color.White;
            this.btnFAlarmClose.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnFAlarmClose.Location = new System.Drawing.Point(938, 11);
            this.btnFAlarmClose.Name = "btnFAlarmClose";
            this.btnFAlarmClose.Size = new System.Drawing.Size(107, 53);
            this.btnFAlarmClose.TabIndex = 208;
            this.btnFAlarmClose.Text = "Close";
            this.btnFAlarmClose.UseVisualStyleBackColor = false;
            this.btnFAlarmClose.Click += new System.EventHandler(this.btnFAlarmClose_Click);
            // 
            // btnFAlarmClear
            // 
            this.btnFAlarmClear.BackColor = System.Drawing.Color.White;
            this.btnFAlarmClear.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnFAlarmClear.Location = new System.Drawing.Point(825, 11);
            this.btnFAlarmClear.Name = "btnFAlarmClear";
            this.btnFAlarmClear.Size = new System.Drawing.Size(107, 53);
            this.btnFAlarmClear.TabIndex = 207;
            this.btnFAlarmClear.Text = "Clear";
            this.btnFAlarmClear.UseVisualStyleBackColor = false;
            this.btnFAlarmClear.Click += new System.EventHandler(this.btnFAlarmClear_Click);
            // 
            // tbFAlarmDetail
            // 
            this.tbFAlarmDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tbFAlarmDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbFAlarmDetail.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFAlarmDetail.ForeColor = System.Drawing.Color.Black;
            this.tbFAlarmDetail.Location = new System.Drawing.Point(19, 94);
            this.tbFAlarmDetail.Multiline = true;
            this.tbFAlarmDetail.Name = "tbFAlarmDetail";
            this.tbFAlarmDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbFAlarmDetail.Size = new System.Drawing.Size(1026, 115);
            this.tbFAlarmDetail.TabIndex = 210;
            // 
            // dgvFAlarmMessage
            // 
            this.dgvFAlarmMessage.BackgroundColor = System.Drawing.Color.White;
            this.dgvFAlarmMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFAlarmMessage.Location = new System.Drawing.Point(19, 250);
            this.dgvFAlarmMessage.Name = "dgvFAlarmMessage";
            this.dgvFAlarmMessage.ReadOnly = true;
            this.dgvFAlarmMessage.RowTemplate.Height = 23;
            this.dgvFAlarmMessage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFAlarmMessage.Size = new System.Drawing.Size(1026, 390);
            this.dgvFAlarmMessage.TabIndex = 209;
            this.dgvFAlarmMessage.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFAlarmMessage_CellClick);
            // 
            // lbFine1
            // 
            this.lbFine1.BackColor = System.Drawing.Color.Black;
            this.lbFine1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbFine1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lbFine1.ForeColor = System.Drawing.Color.White;
            this.lbFine1.Location = new System.Drawing.Point(19, 74);
            this.lbFine1.Name = "lbFine1";
            this.lbFine1.Size = new System.Drawing.Size(1026, 17);
            this.lbFine1.TabIndex = 211;
            this.lbFine1.Text = " Alarm Solution";
            this.lbFine1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(19, 231);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1026, 16);
            this.label1.TabIndex = 212;
            this.label1.Text = " Alarm List";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // S_FROM_ALARM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(1066, 660);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbFine1);
            this.Controls.Add(this.tbFAlarmDetail);
            this.Controls.Add(this.dgvFAlarmMessage);
            this.Controls.Add(this.btnFAlarmClose);
            this.Controls.Add(this.btnFAlarmClear);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "S_FROM_ALARM";
            this.Text = "Vision Alarm ";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFAlarmMessage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFAlarmClose;
        private System.Windows.Forms.Button btnFAlarmClear;
        private System.Windows.Forms.TextBox tbFAlarmDetail;
        private System.Windows.Forms.DataGridView dgvFAlarmMessage;
        private System.Windows.Forms.Label lbFine1;
        private System.Windows.Forms.Label label1;
    }
}