namespace SLD_ALIGN_SW
{
    partial class S_FORM_LOGVIEW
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
            this.timerDataUpdate = new System.Windows.Forms.Timer(this.components);
            this.panelFLogCam2 = new System.Windows.Forms.Panel();
            this.panelFLogCam1 = new System.Windows.Forms.Panel();
            this.lbFine2 = new System.Windows.Forms.Label();
            this.lbFine1 = new System.Windows.Forms.Label();
            this.lvAlignLogFileList = new System.Windows.Forms.ListView();
            this.FileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DirectoryPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvLogList = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelFLogCam3 = new System.Windows.Forms.Panel();
            this.panelFLogCam4 = new System.Windows.Forms.Panel();
            this.btnLogFolderOpen = new System.Windows.Forms.Button();
            this.lvReviewLogFileList = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lvReviewLogFileList.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerDataUpdate
            // 
            this.timerDataUpdate.Tick += new System.EventHandler(this.timerDataUpdate_Tick);
            // 
            // panelFLogCam2
            // 
            this.panelFLogCam2.Location = new System.Drawing.Point(486, 33);
            this.panelFLogCam2.Name = "panelFLogCam2";
            this.panelFLogCam2.Size = new System.Drawing.Size(468, 370);
            this.panelFLogCam2.TabIndex = 206;
            // 
            // panelFLogCam1
            // 
            this.panelFLogCam1.Location = new System.Drawing.Point(11, 33);
            this.panelFLogCam1.Name = "panelFLogCam1";
            this.panelFLogCam1.Size = new System.Drawing.Size(468, 370);
            this.panelFLogCam1.TabIndex = 207;
            // 
            // lbFine2
            // 
            this.lbFine2.BackColor = System.Drawing.Color.Black;
            this.lbFine2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbFine2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lbFine2.ForeColor = System.Drawing.Color.White;
            this.lbFine2.Location = new System.Drawing.Point(485, 15);
            this.lbFine2.Name = "lbFine2";
            this.lbFine2.Size = new System.Drawing.Size(469, 18);
            this.lbFine2.TabIndex = 204;
            this.lbFine2.Text = "Fine-Camera#2";
            this.lbFine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbFine1
            // 
            this.lbFine1.BackColor = System.Drawing.Color.Black;
            this.lbFine1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbFine1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lbFine1.ForeColor = System.Drawing.Color.White;
            this.lbFine1.Location = new System.Drawing.Point(10, 15);
            this.lbFine1.Name = "lbFine1";
            this.lbFine1.Size = new System.Drawing.Size(469, 18);
            this.lbFine1.TabIndex = 205;
            this.lbFine1.Text = "Fine-Camera#1";
            this.lbFine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lvAlignLogFileList
            // 
            this.lvAlignLogFileList.AutoArrange = false;
            this.lvAlignLogFileList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvAlignLogFileList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FileName,
            this.DirectoryPath,
            this.Date});
            this.lvAlignLogFileList.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lvAlignLogFileList.FullRowSelect = true;
            this.lvAlignLogFileList.GridLines = true;
            this.lvAlignLogFileList.HideSelection = false;
            this.lvAlignLogFileList.Location = new System.Drawing.Point(6, 6);
            this.lvAlignLogFileList.Name = "lvAlignLogFileList";
            this.lvAlignLogFileList.Size = new System.Drawing.Size(526, 431);
            this.lvAlignLogFileList.TabIndex = 450;
            this.lvAlignLogFileList.UseCompatibleStateImageBehavior = false;
            this.lvAlignLogFileList.View = System.Windows.Forms.View.Details;
            this.lvAlignLogFileList.ColumnWidthChanging += new System.Windows.Forms.ColumnWidthChangingEventHandler(this.lvLogFileList_ColumnWidthChanging);
            this.lvAlignLogFileList.SelectedIndexChanged += new System.EventHandler(this.lvLogFileList_SelectedIndexChanged);
            this.lvAlignLogFileList.MouseEnter += new System.EventHandler(this.lvLogFileList_MouseEnter);
            // 
            // FileName
            // 
            this.FileName.Text = "FileName";
            this.FileName.Width = 166;
            // 
            // DirectoryPath
            // 
            this.DirectoryPath.Text = "DirectoryPath";
            this.DirectoryPath.Width = 248;
            // 
            // Date
            // 
            this.Date.Text = "Date";
            this.Date.Width = 131;
            // 
            // lvLogList
            // 
            this.lvLogList.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvLogList.FullRowSelect = true;
            this.lvLogList.GridLines = true;
            this.lvLogList.HideSelection = false;
            this.lvLogList.Location = new System.Drawing.Point(13, 427);
            this.lvLogList.Name = "lvLogList";
            this.lvLogList.Size = new System.Drawing.Size(1339, 471);
            this.lvLogList.TabIndex = 451;
            this.lvLogList.UseCompatibleStateImageBehavior = false;
            this.lvLogList.View = System.Windows.Forms.View.Details;
            this.lvLogList.SelectedIndexChanged += new System.EventHandler(this.lvLogList_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(960, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(469, 18);
            this.label1.TabIndex = 205;
            this.label1.Text = "Fine-Camera#3";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1435, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(469, 18);
            this.label2.TabIndex = 204;
            this.label2.Text = "Fine-Camera#4";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelFLogCam3
            // 
            this.panelFLogCam3.Location = new System.Drawing.Point(961, 33);
            this.panelFLogCam3.Name = "panelFLogCam3";
            this.panelFLogCam3.Size = new System.Drawing.Size(468, 370);
            this.panelFLogCam3.TabIndex = 207;
            // 
            // panelFLogCam4
            // 
            this.panelFLogCam4.Location = new System.Drawing.Point(1436, 33);
            this.panelFLogCam4.Name = "panelFLogCam4";
            this.panelFLogCam4.Size = new System.Drawing.Size(468, 370);
            this.panelFLogCam4.TabIndex = 206;
            // 
            // btnLogFolderOpen
            // 
            this.btnLogFolderOpen.BackColor = System.Drawing.Color.Transparent;
            this.btnLogFolderOpen.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnLogFolderOpen.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.btnLogFolderOpen.ForeColor = System.Drawing.Color.Black;
            this.btnLogFolderOpen.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogFolderOpen.Location = new System.Drawing.Point(1610, 415);
            this.btnLogFolderOpen.Name = "btnLogFolderOpen";
            this.btnLogFolderOpen.Size = new System.Drawing.Size(290, 30);
            this.btnLogFolderOpen.TabIndex = 452;
            this.btnLogFolderOpen.Text = "LOG FOLDER";
            this.btnLogFolderOpen.UseVisualStyleBackColor = false;
            this.btnLogFolderOpen.Click += new System.EventHandler(this.btnLogFolderOpen_Click);
            // 
            // lvReviewLogFileList
            // 
            this.lvReviewLogFileList.Controls.Add(this.tabPage1);
            this.lvReviewLogFileList.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lvReviewLogFileList.Location = new System.Drawing.Point(1358, 427);
            this.lvReviewLogFileList.Name = "lvReviewLogFileList";
            this.lvReviewLogFileList.SelectedIndex = 0;
            this.lvReviewLogFileList.Size = new System.Drawing.Size(546, 471);
            this.lvReviewLogFileList.TabIndex = 453;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lvAlignLogFileList);
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(538, 441);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Align Log";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // S_FORM_LOGVIEW
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1915, 910);
            this.Controls.Add(this.btnLogFolderOpen);
            this.Controls.Add(this.lvReviewLogFileList);
            this.Controls.Add(this.lvLogList);
            this.Controls.Add(this.panelFLogCam4);
            this.Controls.Add(this.panelFLogCam2);
            this.Controls.Add(this.panelFLogCam3);
            this.Controls.Add(this.panelFLogCam1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbFine2);
            this.Controls.Add(this.lbFine1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "S_FORM_LOGVIEW";
            this.Text = "S_FORM_SETTING";
            this.lvReviewLogFileList.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Timer timerDataUpdate;
        private System.Windows.Forms.Label lbFine2;
        private System.Windows.Forms.Label lbFine1;
        private System.Windows.Forms.ListView lvAlignLogFileList;
        private System.Windows.Forms.ColumnHeader FileName;
        private System.Windows.Forms.ColumnHeader Date;
        private System.Windows.Forms.ColumnHeader DirectoryPath;
        private System.Windows.Forms.ListView lvLogList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.Panel panelFLogCam3;
        public System.Windows.Forms.Panel panelFLogCam4;
        public System.Windows.Forms.Panel panelFLogCam2;
        public System.Windows.Forms.Panel panelFLogCam1;
        private System.Windows.Forms.Button btnLogFolderOpen;
        private System.Windows.Forms.TabControl lvReviewLogFileList;
        private System.Windows.Forms.TabPage tabPage1;
    }
}