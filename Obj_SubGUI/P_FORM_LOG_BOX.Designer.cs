namespace Obj_SubGUI
{
    partial class P_FORM_LOG_BOX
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
            this.lbLogBox = new System.Windows.Forms.ListBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lbLogBox
            // 
            this.lbLogBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbLogBox.FormattingEnabled = true;
            this.lbLogBox.HorizontalScrollbar = true;
            this.lbLogBox.ItemHeight = 15;
            this.lbLogBox.Location = new System.Drawing.Point(0, 0);
            this.lbLogBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lbLogBox.Name = "lbLogBox";
            this.lbLogBox.Size = new System.Drawing.Size(460, 74);
            this.lbLogBox.TabIndex = 0;
            // 
            // timer
            // 
            this.timer.Interval = 200;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // P_FORM_LOG_BOX
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(460, 74);
            this.Controls.Add(this.lbLogBox);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "P_FORM_LOG_BOX";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "POP_FORM_LOG_BOX";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lbLogBox;
        private System.Windows.Forms.Timer timer;
    }
}