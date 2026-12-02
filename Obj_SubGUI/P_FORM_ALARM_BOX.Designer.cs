namespace Obj_SubGUI
{
    partial class fAlarm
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
            this.timerAlarmUpdate = new System.Windows.Forms.Timer(this.components);
            this.dgvAlarmMessage = new System.Windows.Forms.DataGridView();
            this.tbAlarmDetailView = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmMessage)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAlarmMessage
            // 
            this.dgvAlarmMessage.BackgroundColor = System.Drawing.Color.White;
            this.dgvAlarmMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAlarmMessage.Location = new System.Drawing.Point(10, 177);
            this.dgvAlarmMessage.Name = "dgvAlarmMessage";
            this.dgvAlarmMessage.ReadOnly = true;
            this.dgvAlarmMessage.RowTemplate.Height = 23;
            this.dgvAlarmMessage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlarmMessage.Size = new System.Drawing.Size(1028, 390);
            this.dgvAlarmMessage.TabIndex = 202;
            this.dgvAlarmMessage.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAlarmMessage_CellClick);
            this.dgvAlarmMessage.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAlarmMessage_ColumnHeaderMouseClick);
            // 
            // tbAlarmDetailView
            // 
            this.tbAlarmDetailView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.tbAlarmDetailView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbAlarmDetailView.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAlarmDetailView.ForeColor = System.Drawing.Color.Black;
            this.tbAlarmDetailView.Location = new System.Drawing.Point(10, 56);
            this.tbAlarmDetailView.Multiline = true;
            this.tbAlarmDetailView.Name = "tbAlarmDetailView";
            this.tbAlarmDetailView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbAlarmDetailView.Size = new System.Drawing.Size(1026, 115);
            this.tbAlarmDetailView.TabIndex = 204;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(963, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 38);
            this.btnClose.TabIndex = 206;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click_1);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(882, 12);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 39);
            this.btnClear.TabIndex = 205;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click_1);
            // 
            // fAlarm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1048, 579);
            this.ControlBox = false;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.tbAlarmDetailView);
            this.Controls.Add(this.dgvAlarmMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "fAlarm";
            this.Text = "Vision Alarm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmMessage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerAlarmUpdate;
        private System.Windows.Forms.DataGridView dgvAlarmMessage;
        private System.Windows.Forms.TextBox tbAlarmDetailView;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
    }
}