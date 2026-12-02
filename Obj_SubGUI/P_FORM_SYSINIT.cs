using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Obj_SubGUI
{
    public partial class P_FORM_SYSTEM_INIT : Form
    {
        public P_FORM_SYSTEM_INIT()
        {
            InitializeComponent();
            this.pbProgramInit.Maximum = 10;
            this.pbProgramInit.Step = 1;
        }

        public void Initialize()
        {
            base.Show();
            this.pbProgramInit.Value = 0;
        }

        public void SetProgress(string s, string e)
        {
            this.lbStatus.Text = s;
            this.lbError.Text = e;
            this.pbProgramInit.PerformStep();
        }
    }
}
