namespace Obj_SubGUI
{
    partial class P_FORM_INIT_SETTING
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(P_FORM_INIT_SETTING));
            this.btnProgramStart = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdModeSimulation = new System.Windows.Forms.RadioButton();
            this.rdModeAuto = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnProgramStart
            // 
            this.btnProgramStart.BackColor = System.Drawing.Color.White;
            this.btnProgramStart.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProgramStart.Location = new System.Drawing.Point(90, 101);
            this.btnProgramStart.Name = "btnProgramStart";
            this.btnProgramStart.Size = new System.Drawing.Size(115, 40);
            this.btnProgramStart.TabIndex = 2;
            this.btnProgramStart.Text = "START";
            this.btnProgramStart.UseVisualStyleBackColor = false;
            this.btnProgramStart.Click += new System.EventHandler(this.btnProgramStart_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdModeSimulation);
            this.groupBox1.Controls.Add(this.rdModeAuto);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(23, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(253, 66);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Program Mode";
            // 
            // rdModeSimulation
            // 
            this.rdModeSimulation.AutoSize = true;
            this.rdModeSimulation.ForeColor = System.Drawing.Color.White;
            this.rdModeSimulation.Location = new System.Drawing.Point(126, 30);
            this.rdModeSimulation.Name = "rdModeSimulation";
            this.rdModeSimulation.Size = new System.Drawing.Size(101, 19);
            this.rdModeSimulation.TabIndex = 0;
            this.rdModeSimulation.Text = "SIMULATION";
            this.rdModeSimulation.UseVisualStyleBackColor = true;
            // 
            // rdModeAuto
            // 
            this.rdModeAuto.AutoSize = true;
            this.rdModeAuto.Checked = true;
            this.rdModeAuto.ForeColor = System.Drawing.Color.White;
            this.rdModeAuto.Location = new System.Drawing.Point(33, 30);
            this.rdModeAuto.Name = "rdModeAuto";
            this.rdModeAuto.Size = new System.Drawing.Size(58, 19);
            this.rdModeAuto.TabIndex = 0;
            this.rdModeAuto.TabStop = true;
            this.rdModeAuto.Text = "AUTO";
            this.rdModeAuto.UseVisualStyleBackColor = true;
            // 
            // P_FORM_INIT_SETTING
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.ClientSize = new System.Drawing.Size(298, 151);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnProgramStart);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "P_FORM_INIT_SETTING";
            this.Text = "Initial Setting";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnProgramStart;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdModeSimulation;
        private System.Windows.Forms.RadioButton rdModeAuto;
    }
}