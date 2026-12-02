using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obj_Global;
using Obj_Log;
using System.Windows.Forms;
using System.IO;


// [AlarmList] 추가
namespace SLD_ALIGN_SW
{
    public partial class S_FROM_ALARM : Form
    {
        public MainControl pMain;
        private object m_objLock = new object();        
        int m_IndexCount;                               //Alarm Col Index

        private List<CStruct.AlarmInfo> mAlamInfo = new List<CStruct.AlarmInfo>();
        private CCsv cAlarmCsv;

        /*
         * 설명 : 생성자
         * 변수 : mc      - [in] MainControl
         * 출력 : None
         */
        public S_FROM_ALARM(MainControl mc)
        {
            InitializeComponent();
            pMain = mc;
            
            //데이터 초기화
            Initialize();
            //Form 화면 초기화
            InitAlarmForm();
            //알람 파일(.csv) 초기화
            InitSaveDataFile();

            //Alarm List Data Read
            if (!ReadAlarmParam())      MessageBox.Show("Alarm List Read Error");
            
        }

        /*
         * 설명 : Alarm Form 생성 시 초기화
         * 변수 : None
         * 출력 : None
         */
        private void Initialize()
        {
            int nMaxAlarmList = 0;
            //Alarm 정보 초기화
            CStruct.AlarmInfo Init = new CStruct.AlarmInfo();
            Init.No = 0;
            Init.AlarmName = "";
            Init.Type = 0;
            Init.Detail = "";
            Init.Solution = "";

            nMaxAlarmList = (int)CEnum.eALARMNUM.MAX_ALARM_LIST;
            for (int i = 0; i < nMaxAlarmList; i++)
                mAlamInfo.Add(Init);

            m_IndexCount = 0;
        }


        /*
         * 설명 : Alarm form 화면 설정
         * 변수 : None
         * 출력 : List Read 성공 유/무(TRUE/FALSE)
         */
        private void InitAlarmForm()
        {
            dgvFAlarmMessage.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvFAlarmMessage.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //발생시간, AlarmNo, AlarmType,AlarmName, Detail, Solution
            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.Resizable = DataGridViewTriState.False;
            col1.Width = 150;
            col1.HeaderText = "TIME";
            dgvFAlarmMessage.Columns.Add(col1);
            
            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.Resizable = DataGridViewTriState.False;
            col2.Width = 80;
            col2.HeaderText = "ALARM_NO";
            dgvFAlarmMessage.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.Resizable = DataGridViewTriState.False;
            col3.Width = 80;
            col3.HeaderText = "TYPE";
            dgvFAlarmMessage.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.Resizable = DataGridViewTriState.False;
            col4.Width = 200;
            col4.HeaderText = "NAME";
            dgvFAlarmMessage.Columns.Add(col4);

            DataGridViewTextBoxColumn col5 = new DataGridViewTextBoxColumn();
            col5.Resizable = DataGridViewTriState.False;
            //col5.Width = 250;
            col5.Width = 500;
            col5.HeaderText = "ALARM MESSAGE";
            dgvFAlarmMessage.Columns.Add(col5);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Resizable = DataGridViewTriState.False;
            col6.Width = 250;
            col6.HeaderText = "SOLUTION";
            dgvFAlarmMessage.Columns.Add(col6);
            col6.Visible = false;


            dgvFAlarmMessage.AllowUserToAddRows             = false;
            dgvFAlarmMessage.AllowUserToDeleteRows          = false;
            dgvFAlarmMessage.AllowUserToResizeRows          = false;
            dgvFAlarmMessage.ColumnHeadersHeightSizeMode    = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFAlarmMessage.SelectionMode                  = DataGridViewSelectionMode.FullRowSelect;
            dgvFAlarmMessage.RowHeadersVisible              = false;
        }

        /*
         * 설명 : Alarm 로그 파일 (.csv) 초기화
         * 변수 : None
         * 출력 : 파일 초기화 성공 유/무(TRUE/FALSE)
         */
        private void InitSaveDataFile()
        {
            //발생시간, AlarmNo, AlarmType,AlarmName, Detail, Solution
            cAlarmCsv = new CCsv(   LOG_CSV.AlarmLog, 
                                    LOG_CSV.AlarmLog.ToString(),
                                    "DateTime" + ',' + 
                                    "AlarmNo" + ',' + 
                                    "Type" + ',' + 
                                    "Name" + ',' + 
                                    "Detail Message" + "," + 
                                    "Solution"
                                );
        }

        /*
         * 설명 : 설정 된 Alarm List를 Read 한다. 
         * 변수 : None
         * 출력 : List Read 성공 유/무(TRUE/FALSE)
         */
        private bool ReadAlarmParam()
        {
            bool bStatus = false;
            CVar.PathVariable.ALARMLIST_INI = Application.StartupPath + "\\AlarmList.csv";
            StreamReader srAlarmList = new StreamReader(CVar.PathVariable.ALARMLIST_INI, Encoding.Default);
            CStruct.AlarmInfo mdata = new CStruct.AlarmInfo();
            string[] data;
            string line;
            int nAlarmNo = 0;
            try
            {
                // Index이름 읽기
                line = srAlarmList.ReadLine();

                while (!srAlarmList.EndOfStream)
                {
                    // 한 줄씩 읽어온다. 
                    line = srAlarmList.ReadLine();
                    // 쉼표(,)를 기준으로 데이터를 분리한다. 
                    data = line.Split(',');
                    //Alarm 번호 (버퍼 번호 표시) 
                    nAlarmNo = int.Parse(data[0]);

                    //Alarm 정보
                    mdata.No = int.Parse(data[0]);
                    mdata.AlarmName = data[1];
                    if (data[2] == "W") mdata.Type = CEnum.M_AlarmType.WARING;
                    else mdata.Type = CEnum.M_AlarmType.ABOART;
                    mdata.Detail = data[3];
                    mdata.Solution = data[4];

                    mAlamInfo[nAlarmNo] = mdata;
                }

                bStatus = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                bStatus = false;
            }

            return bStatus;
        }

        /*
         * 설명 : Alarm 발생시 Form 및 Alarm파일에 내용 저장
         * 변수 : no      - [in] 발생한 Alarm Number
         * 출력 : None
         */
        public bool AlarmOccurrence(CEnum.eALARMNUM no)
        {
            bool bStatus = false;
            int nAlarmNo = (int) no;
            string strMsg = "";
            try
            {
                //Alarm Form에 리스트 작성 및 파일(.csv) 저장
                if (AddAlarmData(nAlarmNo))
                {
                    bStatus = true;
                }
                else
                {
                    MessageBox.Show("Alarm Save Fail");
                    bStatus = false;
                }
            }
            catch (Exception ex)
            {
                strMsg = String.Format("{0}", ex.ToString());
                MessageBox.Show(strMsg);
                bStatus = false;
            }

            return bStatus;
        }

        /*
         * 설명 : 발생한 Alarm 데이터를 화면에 표현한다.
         * 변수 : nAlarmNo    - [in] 발생한 Alarm Number
         * 출력 : 화면 표현 정상동작 유/무 (TRUE/FALSE)
         */
        private bool AddAlarmData(int nAlarmNo)
        {
            bool bStatus = false;
            string strtime = "";
            string strType = "";
            string strMsg = "";

            lock (m_objLock)
            {
                try
                {
                    DataGridViewRow data = new DataGridViewRow();
                    data.Cells.Add(new DataGridViewTextBoxCell { Value = m_IndexCount });

                    strtime = DateTime.Now.ToString();
                    if (mAlamInfo[nAlarmNo].Type == 0)      strType = "WARING";
                    else                                    strType = "ABOART";                     
                    
                    //발생시간, AlarmNo, AlarmType,AlarmName, Detail, Solution
                    dgvFAlarmMessage.Rows.Add(  strtime,                            // Alarm 발생 시간
                                                mAlamInfo[nAlarmNo].No,             // Alarm Number
                                                strType,                            // Alarm Type (중알람/경알람)
                                                mAlamInfo[nAlarmNo].AlarmName,      // Alarm 이름
                                                mAlamInfo[nAlarmNo].Detail,         // Alarm 설명
                                                mAlamInfo[nAlarmNo].Solution        // Alarm 조치방법
                                                );

                    dgvFAlarmMessage.Sort(dgvFAlarmMessage.Columns[0], ListSortDirection.Descending);

                    //Cell 중에 ABOART 일경우 음영처리 
                    foreach (DataGridViewRow item in dgvFAlarmMessage.Rows)
                    {
                        if (item.Cells[2].Value.ToString() == "ABOART")
                        {
                            item.DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                            item.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                        }
                    }
                    m_IndexCount++;
                    TopMost = true;

                    //파일(.csv) 로 저장
                    if (SaveAlarmData(strtime, mAlamInfo[nAlarmNo].No, strType, mAlamInfo[nAlarmNo].AlarmName, mAlamInfo[nAlarmNo].Detail,mAlamInfo[nAlarmNo].Solution))
                        bStatus = true;
                    else
                        bStatus = false;
                }
                catch(Exception ex)
                {
                    strMsg = String.Format("{0}", ex.ToString());
                    MessageBox.Show(strMsg);
                    bStatus = false;
                }

                }

            return bStatus;
        }

        /*
         * 설명 : 발생한 Alarm 데이터를 파일(.csv) 에 저장한다.
         * 변수 : Time      - [in] Alarm 발생 시간
         *        nNo       - [in] Alarm Number
         *        Type      - [in] Alarm Type (중알람/경알람)
         *        name      - [in] Alarm 이름
         *        detail    - [in] Alarm 설명
         *        solution  - [in] Alarm 조치방법
         * 출력 : 파일 저장 동작 유/무 (TRUE, FALSE)
         */
        private bool SaveAlarmData(string time, int nNo, string Type, string name, string detail, string solution)
        {
            bool bStatus = false;
            string strMsg = "";

            //csv 파일로 저장
            try
            {
                cAlarmCsv.DataSet(LOG_CSV.AlarmLog, time, false);
                cAlarmCsv.DataSet(LOG_CSV.AlarmLog, nNo, false);
                cAlarmCsv.DataSet(LOG_CSV.AlarmLog, Type, false);
                cAlarmCsv.DataSet(LOG_CSV.AlarmLog, name, false);
                cAlarmCsv.DataSet(LOG_CSV.AlarmLog, detail, false);
                cAlarmCsv.DataSet(LOG_CSV.AlarmLog, solution, true);

                bStatus = true;
            }
            catch (Exception ex)
            {
                strMsg = String.Format("{0}", ex.ToString());
                MessageBox.Show(strMsg);
                bStatus = false;
            }

            return bStatus;
        }

        /*
         * 설명 : Alarm Form에 표현된 Alarm 정보를 Clear 한다.
         * 변수 : Button Event
         * 출력 : None
         */
        private void btnFAlarmClear_Click(object sender, EventArgs e)
        {
            dgvFAlarmMessage.Rows.Clear();
            tbFAlarmDetail.Clear();
            m_IndexCount = 0;
        }

        /*
         * 설명 : Alarm Form 을 종료한다.
         * 변수 : Button Event
         * 출력 : None
         */
        private void btnFAlarmClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        /*
         * 설명 : 해당 Cell을 클릭했을 경우 Alarm List 중 Alarm에 대한 설명 및 조치 방법에 대해 화면에 표현한다.
         * 변수 : Cell Click Event
         * 출력 : None
         */
        private void dgvFAlarmMessage_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string strData = "";
            string strDetail = "";
            string strSolution = "";

            try
            {
                tbFAlarmDetail.Clear();
                strDetail   = dgvFAlarmMessage.Rows[e.RowIndex].Cells[4].Value.ToString();
                strSolution = dgvFAlarmMessage.Rows[e.RowIndex].Cells[5].Value.ToString();
                strData = String.Format("[Alarm 설명]\r\n" +
                                        "  =>{0}" +
                                        "\r\n\r\n" +
                                        "[Alarm 조치방법]\r\n" +
                                        "  =>{1}"
                                        ,strDetail
                                        ,strSolution
                                        );
                tbFAlarmDetail.Text = strData;
            }
            catch
            {
                MessageBox.Show("해당 Ceell에 대한 Alarm 발생하였습니다. 프로그램 확인 바랍니다.");
            }
        }
    }
}
