using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Obj_Log;

namespace Obj_SubGUI
{
    public partial class P_FORM_INIT_SETTING : Form
    {
        private bool mblnSimMode = false;       // Program Mode 

        /*
         * 설명 : Form 초기화
         * 변수 : None
         * 출력 : None
         */
        public P_FORM_INIT_SETTING()
        {
            InitializeComponent();
#if DEBUG
            // F5 starts with the non-equipment choice. Release keeps the site default.
            rdModeSimulation.Checked = true;
#endif
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
        }

        /*
         * 설명 : (button Evnet) Program Start Button Click 시
         * 변수 : Click Evnet
         * 출력 : None
         */
        private void btnProgramStart_Click(object sender, EventArgs e)
        {
            if (rdModeAuto.Checked && !rdModeSimulation.Checked)        mblnSimMode = false;        //Mode Auto
            else                                                        mblnSimMode = true;         //Mode Simulation

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        public bool SimMode { get { return mblnSimMode; } set { mblnSimMode = value; } }

        
    }
}
