namespace Obj_SubGUI
{
    partial class USER_MEL_IO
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvMelIOList = new System.Windows.Forms.DataGridView();
            this.MelIOType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MelIONumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MelIOName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MelIOValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timer_DataUpdate = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMelIOList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMelIOList
            // 
            this.dgvMelIOList.AllowUserToAddRows = false;
            this.dgvMelIOList.AllowUserToDeleteRows = false;
            this.dgvMelIOList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMelIOList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MelIOType,
            this.MelIONumber,
            this.MelIOName,
            this.MelIOValue});
            this.dgvMelIOList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMelIOList.Location = new System.Drawing.Point(0, 0);
            this.dgvMelIOList.Name = "dgvMelIOList";
            this.dgvMelIOList.RowHeadersVisible = false;
            this.dgvMelIOList.RowTemplate.Height = 23;
            this.dgvMelIOList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvMelIOList.Size = new System.Drawing.Size(700, 800);
            this.dgvMelIOList.TabIndex = 0;
            // 
            // MelIOType
            // 
            this.MelIOType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MelIOType.Frozen = true;
            this.MelIOType.HeaderText = "Index";
            this.MelIOType.Name = "MelIOType";
            this.MelIOType.ReadOnly = true;
            this.MelIOType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MelIOType.Width = 50;
            // 
            // MelIONumber
            // 
            this.MelIONumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MelIONumber.HeaderText = "IO Number";
            this.MelIONumber.Name = "MelIONumber";
            this.MelIONumber.ReadOnly = true;
            this.MelIONumber.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MelIONumber.Width = 150;
            // 
            // MelIOName
            // 
            this.MelIOName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MelIOName.HeaderText = "IO Name";
            this.MelIOName.Name = "MelIOName";
            this.MelIOName.ReadOnly = true;
            this.MelIOName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MelIOName.Width = 350;
            // 
            // MelIOValue
            // 
            this.MelIOValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.MelIOValue.HeaderText = "IO Value";
            this.MelIOValue.Name = "MelIOValue";
            this.MelIOValue.ReadOnly = true;
            this.MelIOValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.MelIOValue.Width = 150;
            // 
            // timer_DataUpdate
            // 
            this.timer_DataUpdate.Interval = 200;
            this.timer_DataUpdate.Tick += new System.EventHandler(this.timer_DataUpdate_Tick);
            // 
            // USER_MEL_IO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvMelIOList);
            this.Name = "USER_MEL_IO";
            this.Size = new System.Drawing.Size(700, 800);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMelIOList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMelIOList;
        private System.Windows.Forms.Timer timer_DataUpdate;
        private System.Windows.Forms.DataGridViewTextBoxColumn MelIOType;
        private System.Windows.Forms.DataGridViewTextBoxColumn MelIONumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn MelIOName;
        private System.Windows.Forms.DataGridViewTextBoxColumn MelIOValue;

    }
}
