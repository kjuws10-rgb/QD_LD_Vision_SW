using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Obj_SharedMMF;

namespace Obj_SubGUI
{
    public partial class USER_MEL_IO : UserControl
    {
        public enum IO_LIST_COUNT { MAX = 87 }
        public struct Mel_IO_Data
        {
            public int Index;
            public string IoNumber;
            public string IoName;
            public object Value;
        }
        public List<Mel_IO_Data> m_MelIoData = new List<Mel_IO_Data>();

        public USER_MEL_IO()
        {
            InitializeComponent();
            timer_DataUpdate.Enabled = true;
            AddIo();
        }

        public void AddIo()
        {
            for(int iLoop = 0; iLoop < (int)IO_LIST_COUNT.MAX; iLoop++)
            {
                Mel_IO_Data temp = new Mel_IO_Data();
                temp.Index = iLoop;
                m_MelIoData.Add(temp);
            }
        }

        private void timer_DataUpdate_Tick(object sender, EventArgs e)
        {
            //Mel_IO_Data data = new Mel_IO_Data();
            //
            //data.IoName = SharedData.pThis.m_MelSharedWordData.IoName_M37501;
            //data.IoNumber = SharedData.pThis.m_MelSharedWordData.IoNumber_M37501;
            //data.Value = SharedData.pThis.m_MelSharedBitData.BitIO_M37501;
            //m_MelIoData[0] = data;
            //
            //data.IoName = SharedData.pThis.m_MelSharedWordData.IoName_M37502;
            //data.IoNumber = SharedData.pThis.m_MelSharedWordData.IoNumber_M37502;
            //data.Value = SharedData.pThis.m_MelSharedBitData.BitIO_M37502;
            //m_MelIoData[1] = data;

            //data.IoName = SharedData.pThis.m_MelSharedWordData.IoName_M37502;
            //data.IoNumber = SharedData.pThis.m_MelSharedWordData.IoNumber_M37502;
            //data.Value = SharedData.pThis.m_MelSharedBitData.BitIO_M37502;
            //m_MelIoData[1] = data;

            dgvMelIOList.Rows[0].Cells[1].Value = SharedData.pThis.m_MelSharedWordData.IoName_M37501;
            dgvMelIOList.Rows[0].Cells[2].Value = SharedData.pThis.m_MelSharedWordData.IoNumber_M37501;
            dgvMelIOList.Rows[0].Cells[3].Value = SharedData.pThis.m_MelSharedBitData.BitIO_M37501;

        }



    }
}
