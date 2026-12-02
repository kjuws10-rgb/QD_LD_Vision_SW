using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Obj_Log;

namespace Obj_SubGUI
{
    public enum ALARM_TYPE { WARNING = 0, ABORT }

    public partial class fAlarm : Form
    {
        private CCsv cCsv = new CCsv(LOG_CSV.AlarmLog, LOG_CSV.AlarmLog.ToString(),
            "Type" + ',' + "DateTime" + ',' + "Funtion" + ',' + "Message" + ',' + "Detail Message");
        //private Queue<object> mData = new Queue<object>();
        private Dictionary<int, string> m_DicDetail = new Dictionary<int, string>();
        private int m_IndexCount = 0;
        private object m_objLock = new object();
        private bool mblnInitChecked = false;
        private bool mblnAlarmIsShown = false;
        public bool AlarmCheckRetry = true;

        public static readonly fAlarm pfAlarm = new fAlarm();

        public fAlarm()
        {
            InitializeComponent();
            Intialize();
        }

        private void Intialize()
        {
            this.Show();
            this.Hide();
            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Index";
            this.dgvAlarmMessage.Columns.Add(col1);
            col1.Visible = false;
            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.Resizable = DataGridViewTriState.False;
            col2.Width = 100;
            col2.HeaderText = "Type";
            this.dgvAlarmMessage.Columns.Add(col2);
            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.Resizable = DataGridViewTriState.False;
            col3.Width = 150;
            col3.HeaderText = "DateTime";
            this.dgvAlarmMessage.Columns.Add(col3);
            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.Resizable = DataGridViewTriState.False;
            col4.Width = 300;
            col4.HeaderText = "Funtion";
            this.dgvAlarmMessage.Columns.Add(col4);
            DataGridViewTextBoxColumn col5 = new DataGridViewTextBoxColumn();
            col5.Resizable = DataGridViewTriState.False;
            col5.Width = 600;
            col5.HeaderText = "Message";
            this.dgvAlarmMessage.Columns.Add(col5);
            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            this.dgvAlarmMessage.Columns.Add(col6);
            col6.Visible = false;

            this.dgvAlarmMessage.AllowUserToAddRows = false;
            this.dgvAlarmMessage.AllowUserToDeleteRows = false;
            this.dgvAlarmMessage.AllowUserToResizeRows = false;
            this.dgvAlarmMessage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlarmMessage.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlarmMessage.RowHeadersVisible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.dgvAlarmMessage.Rows.Clear();
            this.m_DicDetail.Clear();
            m_IndexCount = 0;
            AlarmCheckRetry = true;
        }

        private delegate void DelAlarm(string func, string msg, string detail, ALARM_TYPE type);
        public void SaveAlarm(string func, string msg, string detail, ALARM_TYPE type)
        {
            DelAlarm method = new DelAlarm(AlarmData);
            this.Invoke(method, new object[] { func, msg, detail, type });
        }
        private void AlarmData(string name, string pos, string detail, ALARM_TYPE type)
        {
            lock (m_objLock)
            {
                string time = DateTime.Now.ToString();
                DataGridViewRow data = new DataGridViewRow();
                data.Cells.Add(new DataGridViewTextBoxCell { Value = m_IndexCount });
                //this.cCsv.DataSet(LOG_CSV.AlarmLog, m_IndexCount, false);
                data.Cells.Add(new DataGridViewTextBoxCell { Value = type });
                this.cCsv.DataSet(LOG_CSV.AlarmLog, type, false);
                data.Cells.Add(new DataGridViewTextBoxCell { Value = time });
                this.cCsv.DataSet(LOG_CSV.AlarmLog, time, false);
                data.Cells.Add(new DataGridViewTextBoxCell { Value = name });
                this.cCsv.DataSet(LOG_CSV.AlarmLog, name, false);
                data.Cells.Add(new DataGridViewTextBoxCell { Value = pos });
                this.cCsv.DataSet(LOG_CSV.AlarmLog, pos, false);
                data.Cells.Add(new DataGridViewTextBoxCell { Value = detail });
                this.cCsv.DataSet(LOG_CSV.AlarmLog, detail, true);

                this.m_DicDetail.Add(m_IndexCount, detail);
                this.m_IndexCount++;
                this.dgvAlarmMessage.Rows.Add(data);
                this.dgvAlarmMessage.Sort(dgvAlarmMessage.Columns[2], ListSortDirection.Descending);

                // Detail view 메세지도 Sort
                for (int i = 0; i < this.m_DicDetail.Count; i++)
                    m_DicDetail[i] = dgvAlarmMessage.Rows[i].Cells[5].Value.ToString();
                

                if (type == ALARM_TYPE.ABORT && mblnInitChecked)
                {
                    this.Show();
                    mblnAlarmIsShown = true;
                }
                this.TopMost = true;
            }
        }

        private void dgvAlarmMessage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridView data = (DataGridView)sender;
                tbAlarmDetailView.Text = m_DicDetail[data.SelectedCells[0].RowIndex];
            }
            catch
            {

            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            this.dgvAlarmMessage.Rows.Clear();
            this.m_DicDetail.Clear();
            this.tbAlarmDetailView.Clear();
            m_IndexCount = 0;
            AlarmCheckRetry = true;
            CSafety.ProcessAbortAlarmDetect = false;
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            mblnAlarmIsShown = false;
        }

        private void dgvAlarmMessage_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Detail view 메세지도 Sort
            for (int i = 0; i < this.m_DicDetail.Count; i++)
                m_DicDetail[i] = dgvAlarmMessage.Rows[i].Cells[5].Value.ToString();
        }



        public Dictionary<int, string> Detail { get { return m_DicDetail; } }
        public bool InitChecked { set { mblnInitChecked = value; } }
        public bool AlarmIsShown { get { return mblnAlarmIsShown; } set { mblnAlarmIsShown = value; } }
        
    }
}
