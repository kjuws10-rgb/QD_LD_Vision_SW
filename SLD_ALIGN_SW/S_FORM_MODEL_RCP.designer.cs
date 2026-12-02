namespace PECVD_ALIGN_SW.Camera
{
    partial class S_FORM_MODEL_RCP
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
            this.hModelDisplay = new HalconDotNet.HSmartWindowControl();
            this.lvModelList = new System.Windows.Forms.ListView();
            this.FileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.treeFolder = new System.Windows.Forms.TreeView();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelModel = new System.Windows.Forms.Button();
            this.numModelNo = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.numGlassSize = new System.Windows.Forms.NumericUpDown();
            this.numMaskSize = new System.Windows.Forms.NumericUpDown();
            this.rbtnGlass = new System.Windows.Forms.RadioButton();
            this.rbtnMask = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numModelNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGlassSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaskSize)).BeginInit();
            this.SuspendLayout();
            // 
            // hModelDisplay
            // 
            this.hModelDisplay.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.hModelDisplay.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.hModelDisplay.HDoubleClickToFitContent = true;
            this.hModelDisplay.HDrawingObjectsModifier = HalconDotNet.HSmartWindowControl.DrawingObjectsModifier.None;
            this.hModelDisplay.HImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hModelDisplay.HKeepAspectRatio = true;
            this.hModelDisplay.HMoveContent = true;
            this.hModelDisplay.HZoomContent = HalconDotNet.HSmartWindowControl.ZoomContent.WheelForwardZoomsIn;
            this.hModelDisplay.Location = new System.Drawing.Point(9, 9);
            this.hModelDisplay.Margin = new System.Windows.Forms.Padding(0);
            this.hModelDisplay.Name = "hModelDisplay";
            this.hModelDisplay.Size = new System.Drawing.Size(500, 500);
            this.hModelDisplay.TabIndex = 0;
            this.hModelDisplay.WindowSize = new System.Drawing.Size(500, 500);
            // 
            // lvModelList
            // 
            this.lvModelList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FileName,
            this.columnHeader2,
            this.columnHeader5});
            this.lvModelList.Font = new System.Drawing.Font("Calibri", 10F);
            this.lvModelList.FullRowSelect = true;
            this.lvModelList.GridLines = true;
            this.lvModelList.Location = new System.Drawing.Point(650, 214);
            this.lvModelList.Name = "lvModelList";
            this.lvModelList.Size = new System.Drawing.Size(397, 295);
            this.lvModelList.TabIndex = 449;
            this.lvModelList.UseCompatibleStateImageBehavior = false;
            this.lvModelList.View = System.Windows.Forms.View.Details;
            this.lvModelList.SelectedIndexChanged += new System.EventHandler(this.lvModelList_SelectedIndexChanged);
            // 
            // FileName
            // 
            this.FileName.Text = "FileName";
            this.FileName.Width = 156;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Folder";
            this.columnHeader2.Width = 136;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Date";
            this.columnHeader5.Width = 100;
            // 
            // treeFolder
            // 
            this.treeFolder.Font = new System.Drawing.Font("Calibri", 10F);
            this.treeFolder.Location = new System.Drawing.Point(512, 214);
            this.treeFolder.Name = "treeFolder";
            this.treeFolder.Size = new System.Drawing.Size(132, 295);
            this.treeFolder.TabIndex = 448;
            this.treeFolder.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeFolder_AfterSelect);
            // 
            // btnClose
            // 
            this.btnClose.AutoSize = true;
            this.btnClose.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnClose.Font = new System.Drawing.Font("Calibri", 12F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(866, 515);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(181, 45);
            this.btnClose.TabIndex = 450;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnDelModel
            // 
            this.btnDelModel.AutoSize = true;
            this.btnDelModel.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnDelModel.Font = new System.Drawing.Font("Calibri", 12F);
            this.btnDelModel.ForeColor = System.Drawing.Color.White;
            this.btnDelModel.Location = new System.Drawing.Point(952, 163);
            this.btnDelModel.Name = "btnDelModel";
            this.btnDelModel.Size = new System.Drawing.Size(95, 45);
            this.btnDelModel.TabIndex = 450;
            this.btnDelModel.Text = "Delete";
            this.btnDelModel.UseVisualStyleBackColor = false;
            // 
            // numModelNo
            // 
            this.numModelNo.Font = new System.Drawing.Font("Calibri", 12F);
            this.numModelNo.Location = new System.Drawing.Point(523, 44);
            this.numModelNo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numModelNo.Name = "numModelNo";
            this.numModelNo.Size = new System.Drawing.Size(64, 27);
            this.numModelNo.TabIndex = 451;
            this.numModelNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numModelNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(519, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 19);
            this.label1.TabIndex = 452;
            this.label1.Text = "Model No.";
            // 
            // numGlassSize
            // 
            this.numGlassSize.Font = new System.Drawing.Font("Calibri", 12F);
            this.numGlassSize.Location = new System.Drawing.Point(591, 154);
            this.numGlassSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numGlassSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numGlassSize.Name = "numGlassSize";
            this.numGlassSize.Size = new System.Drawing.Size(69, 27);
            this.numGlassSize.TabIndex = 598;
            this.numGlassSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numGlassSize.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numMaskSize
            // 
            this.numMaskSize.Font = new System.Drawing.Font("Calibri", 12F);
            this.numMaskSize.Location = new System.Drawing.Point(591, 102);
            this.numMaskSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMaskSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numMaskSize.Name = "numMaskSize";
            this.numMaskSize.Size = new System.Drawing.Size(69, 27);
            this.numMaskSize.TabIndex = 599;
            this.numMaskSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numMaskSize.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // rbtnGlass
            // 
            this.rbtnGlass.AutoSize = true;
            this.rbtnGlass.Font = new System.Drawing.Font("Calibri", 12F);
            this.rbtnGlass.Location = new System.Drawing.Point(523, 154);
            this.rbtnGlass.Name = "rbtnGlass";
            this.rbtnGlass.Size = new System.Drawing.Size(57, 23);
            this.rbtnGlass.TabIndex = 596;
            this.rbtnGlass.Text = "Subs";
            this.rbtnGlass.UseVisualStyleBackColor = true;
            // 
            // rbtnMask
            // 
            this.rbtnMask.AutoSize = true;
            this.rbtnMask.Checked = true;
            this.rbtnMask.Font = new System.Drawing.Font("Calibri", 12F);
            this.rbtnMask.Location = new System.Drawing.Point(523, 102);
            this.rbtnMask.Name = "rbtnMask";
            this.rbtnMask.Size = new System.Drawing.Size(62, 23);
            this.rbtnMask.TabIndex = 597;
            this.rbtnMask.TabStop = true;
            this.rbtnMask.Text = "Mask";
            this.rbtnMask.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(519, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 19);
            this.label2.TabIndex = 452;
            this.label2.Text = "Mask Model Size";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Font = new System.Drawing.Font("Calibri", 12F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(519, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 19);
            this.label3.TabIndex = 452;
            this.label3.Text = "Glass Model Size";
            // 
            // S_FORM_MODEL_RCP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1059, 567);
            this.ControlBox = false;
            this.Controls.Add(this.numGlassSize);
            this.Controls.Add(this.numMaskSize);
            this.Controls.Add(this.rbtnGlass);
            this.Controls.Add(this.rbtnMask);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numModelNo);
            this.Controls.Add(this.btnDelModel);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lvModelList);
            this.Controls.Add(this.treeFolder);
            this.Controls.Add(this.hModelDisplay);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "S_FORM_MODEL_RCP";
            this.Text = "MODEL RECIPE SET";
            ((System.ComponentModel.ISupportInitialize)(this.numModelNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGlassSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaskSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private HalconDotNet.HSmartWindowControl hModelDisplay;
        private System.Windows.Forms.ListView lvModelList;
        private System.Windows.Forms.ColumnHeader FileName;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.TreeView treeFolder;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDelModel;
        private System.Windows.Forms.NumericUpDown numModelNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numGlassSize;
        private System.Windows.Forms.NumericUpDown numMaskSize;
        public System.Windows.Forms.RadioButton rbtnGlass;
        public System.Windows.Forms.RadioButton rbtnMask;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}