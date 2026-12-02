using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Obj_Global;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public partial class FORM_MAIN : Form
    {
        public P_FORM_INIT_SETTING fInitSetting;
        public MainControl pMain;

        public FORM_MAIN()
        {
            InitializeComponent();
            WindowState = FormWindowState.Minimized;

            // 메인화면 버튼 사이즈 생성
            Point pos = new Point(0, 0);
            Size size = new Size(panelExit.Width, panelExit.Height);
            this.btnExit.Size = size;
            this.btnExit.Location = pos;
            this.panelExit.Controls.Add(btnExit);
            this.btnExit.Text = "PROGRAM EXIT";

            size = new Size(panelAbort.Width, panelAbort.Height);
            this.btnAbort.Size = size;
            this.btnAbort.Location = pos;
            this.panelAbort.Controls.Add(btnAbort);
            this.btnAbort.Text = "PROGRAM ABORT";

            fInitSetting = new P_FORM_INIT_SETTING();

            if (fInitSetting.ShowDialog(this) != DialogResult.OK)
            {
                Application.ExitThread();
                Environment.Exit(0);
            }

            // MainControl 클래스 초기화
            Initialize();
            timerInit.Enabled = true;
        }

        public void Initialize()
        {
            pMain = new MainControl(this);
        }

        public void SelectWorkMenu(CEnum.eMENU menu)
        {
            switch (menu)
            {
                case CEnum.eMENU.VISION:
                    pMain.fAlign.Show();
                    pMain.fInterface.Hide();
                    pMain.fLog.Hide();
                    pMain.fInterface.timerDataUpdate.Enabled = false;
                    break;

                case CEnum.eMENU.REVIEW:
                    pMain.fAlign.Hide();
                    pMain.fInterface.Hide();
                    pMain.fLog.Hide();
                    pMain.fInterface.timerDataUpdate.Enabled = false;

                    break;

                case CEnum.eMENU.IO:
                    pMain.fAlign.Hide();
                    pMain.fInterface.Show();
                    pMain.fLog.Hide();
                    pMain.fInterface.timerDataUpdate.Enabled = true;
                    break;

                case CEnum.eMENU.SETTING:
                    pMain.fAlign.Hide();
                    pMain.fInterface.Hide();
                    pMain.fLog.Show();
                    pMain.fInterface.timerDataUpdate.Enabled = false;
                    break;

                case CEnum.eMENU.MOTION:
                    break;

                case CEnum.eMENU.REPEAT:
                    if (pMain.fVision.FormVisible)
                    {
                        pMain.fVision.FormVisible = !pMain.fVision.FormVisible;
                        pMain.fVision.Hide();
                    }
                    else
                    {
                        pMain.fVision.FormVisible = !pMain.fVision.FormVisible;
                        pMain.fVision.Show();
                    }

                    
                    break;
            }
        }

        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {

        }

        private void timerInit_Tick(object sender, EventArgs e)
        {
            if (!pMain.Initialize())
            {
                pMain.InitIndex++;
            }
            else
            {
                if (pMain.InitIndex < 10)
                {
                    timerInit.Enabled = false;
                }
                else if (pMain.InitIndex == 100)
                {
                    pMain.pfSystemInit.Hide();
                    pMain.pfSystemInit = null;
                    pMain.fTop.Show();
                    pMain.fBottom.Show();
                    pMain.fAlign.Show();
                    timerDataUpdate.Enabled = true;
                    timerInit.Enabled = false;
                    WindowState = FormWindowState.Maximized;

                   
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                pMain.fAlign.Camera[i].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            }
            pMain.fAlign.LiveUpdate(false);

            if (MessageBox.Show(new Form() { TopMost = true }, "프로그램을 종료하시겠습니까?", "프로그램 종료", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                // 스레드 정지
                pMain.Deinitialize();
                
                foreach (Process process in Process.GetProcesses())
                {
                    if (process.ProcessName.StartsWith("MelServer"))
                    {
                        process.Kill();
                        process.Dispose();
                        process.Close();
                    }
                }
                Environment.Exit(0);
            }
        }

        private void btnAbort_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "진행중인 프로세스를 종료하시겠습니까?", "프로세스 종료", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //fAlarm.pfAlarm.SaveAlarm("Process Abort Alarm", CVar.ProcessVariable.EQ_PROCCTRL.ToString() + " Process Abort", "Clear your process", ALARM_TYPE.WARNING);
                pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
                pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
                pMain.fAlign.DelCheckedChange(pMain.fTop.cbRunMode, false, Color.Gainsboro);
                pMain.fTop.DelCButtonEnableChange(pMain.fTop.btnPlcAlarmReset, true);
                pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
                pMain.pProc.PIOReset();
                CSafety.ProcessAbortAlarmDetect = true;
            }
        }

    }
}
