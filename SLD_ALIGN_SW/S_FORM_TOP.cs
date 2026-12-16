using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO.Ports;
using Obj_Global;
using Obj_SubGUI;
using Obj_Log;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_TOP : Form
    {
        public MainControl pMain;

        private CIni cFileIni;
        private int mintTwinckleCount = 0;
        private int mintAliveCount = 0;
        private string strStatusName = "";

        public S_FORM_TOP(MainControl mc)
        {
            InitializeComponent();
            pMain = mc;
            cFileIni = new CIni("Camera Param Set");
            CVar.PathVariable.CAMERA_INI = Application.StartupPath + "\\Camera\\Camera.ini";
        }

        public void Initialize()
        {
            this.cbRunMode.BackColor = Color.Gainsboro;
            ClickEventHandlerInit();
            if (cbRunMode.Checked)
            {
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO, "1");
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_MANUAL, "0");
            }
            else
            {
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO, "0");
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_MANUAL, "1");
            }
        }

        public void ClickEventHandlerInit()
        {
            this.btnMinimum.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            this.cbRunMode.Click += new EventHandler(pMain.pfLogBox.OnClicked);
        }

        private void cbRunMode_CheckedChanged(object sender, EventArgs e)
        {
            if (cbRunMode.Checked)
            {
                if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALARM, CEnum.DATATYPE.INT, 0).ToString() == "1")
                {
                    pMain.pProc.OccurAlarm(CEnum.eALARMNUM.PLC_ALARM);
                    return;
                }

                if (CSafety.AlarmDetect)
                {
                    return;
                }

                Invoke((MethodInvoker)delegate ()
                {
                    CVar.ProcessVariable.EQ_STATUS = CEnum.eEQSTATUS.AUTO;

                    cbRunMode.BackColor = Color.Cyan;
                    cbRunMode.Text = "AUTO";

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO, "1");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_MANUAL, "0");

                    pMain.fAlign.tabControl.Enabled = false;

                    pMain.fBottom.btnVision.Enabled = true;
                    pMain.fBottom.btnReview.Enabled = true;
                    pMain.fBottom.btnIO.Enabled = true;
                    pMain.fBottom.btnLogView.Enabled = true;

                    pMain.fAlign.Camera[CVar.CAM1].cmnCameraTool.Enabled = false;
                    pMain.fAlign.Camera[CVar.CAM2].cmnCameraTool.Enabled = false;
                    pMain.fAlign.Camera[CVar.CAM3].cmnCameraTool.Enabled = false;
                    pMain.fAlign.Camera[CVar.CAM4].cmnCameraTool.Enabled = false;

                    pMain.fAlign.tabControl.SelectedIndex = 0;
                    pMain.fMain.SelectWorkMenu(CEnum.eMENU.VISION);

                    if (pMain.pProc != null)
                        pMain.pProc.ApplyAutoLightCurrentMode("RUN MODE CHANGE TO AUTO");
                });
            }
            else
            {
                Invoke((MethodInvoker)delegate ()
                {
                    CVar.ProcessVariable.EQ_STATUS = CEnum.eEQSTATUS.MANUAL;

                    cbRunMode.BackColor = Color.Gainsboro;
                    cbRunMode.Text = "MANUAL";

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_MANUAL, "1");

                    pMain.fAlign.tabControl.Enabled = true;

                    pMain.fBottom.btnVision.Enabled = true;
                    pMain.fBottom.btnReview.Enabled = true;
                    pMain.fBottom.btnIO.Enabled = true;
                    pMain.fBottom.btnLogView.Enabled = true;

                    pMain.fAlign.Camera[CVar.CAM1].cmnCameraTool.Enabled = true;
                    pMain.fAlign.Camera[CVar.CAM2].cmnCameraTool.Enabled = true;
                    pMain.fAlign.Camera[CVar.CAM3].cmnCameraTool.Enabled = true;
                    pMain.fAlign.Camera[CVar.CAM4].cmnCameraTool.Enabled = true;

                    pMain.fAlign.tabControl.SelectedIndex = 0;
                    pMain.fMain.SelectWorkMenu(CEnum.eMENU.VISION);

                    if (pMain.pProc != null)
                        pMain.pProc.ApplyAutoLightCurrentMode("RUN MODE CHANGE TO MANUAL");
                });
            }
        }
        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {
            //Alive ON/OFF 점멸 동작
            mintAliveCount++;
            if (mintAliveCount == 11)
            {
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALIVE, "1");
            }
            if (mintAliveCount == 21)
            {
                mintAliveCount = 0;
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALIVE, "0");
            }

            //현재 시간
            lbDataTime.Text = DateTime.Now.ToString("yyyy/MM/dd  HH:mm:ss");

            try
            {
                // Alarm
                if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALARM, CEnum.DATATYPE.INT, 0).ToString() == "1" || CSafety.AlarmDetect)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbAlarm.BackColor = Color.OrangeRed;
                        lbAlarm.Text = "ALARM";
                    });
                }
                else
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbAlarm.BackColor = Color.LimeGreen;
                        lbAlarm.Text = "NO ALARM";
                    });
                }

                if (pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALIVE_RO, CEnum.DATATYPE.INT, 0).ToString() == "1")
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbVisionAlive.BackColor = Color.LimeGreen;
                    });
                }
                else
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbVisionAlive.BackColor = Color.White;
                    });
                }

                if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALIVE, CEnum.DATATYPE.INT, 0).ToString() == "1")
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbPlcAlive.BackColor = Color.LimeGreen;
                    });
                }
                else
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        lbPlcAlive.BackColor = Color.White;
                    });
                }

                CheckProcessStatus(mintTwinckleCount);

                if (mintTwinckleCount < 10)
                    mintTwinckleCount++;
                else
                    mintTwinckleCount = 0;





            }
            catch
            {

            }
        }

        private void CheckProcessStatus(int count)
        {
            if (count <= 10 && count > 5)
                lalProcStatus.ForeColor = Color.LimeGreen;
            else
                lalProcStatus.ForeColor = Color.Black;

            switch (CVar.ProcessVariable.EQ_PROCCTRL)
            { 
                case CEnum.ePROCCTRL.READY                  : strStatusName = "READY"; break;
                case CEnum.ePROCCTRL.AUTO_FIRST_JUDGE       : strStatusName = "AUTO-ALIGN"; break;
                case CEnum.ePROCCTRL.AUTO_NORMAL_ALIGN      : strStatusName = "AUTO-ALIGN"; break;
                case CEnum.ePROCCTRL.MANUAL_CALIBRATION     : strStatusName = "CALIBRATION"; break;
            }
            lalProcStatus.Text = strStatusName;
        }

        private void btnMinimum_Click(object sender, EventArgs e)
        {
            pMain.fMain.WindowState = FormWindowState.Minimized;
        }

        public bool CheckProcessMode(object sender, bool mode)
        {
            bool bReturn = false;
            if (mode)  // True면 Manual Mode 일때 알람 발생
            {
                Type type = sender.GetType();
                switch (type.Name)
                {
                    case "Button":
                        Button b = (Button)sender;
                        if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.MANUAL)
                        {
                            bReturn = false;
                            ////fAlarm.pfAlarm.SaveAlarm(b.Name + " Button Event Error", "Your Process Mode is Manual mode or Process Pause", "Please Check your Process status and mode change", ALARM_TYPE.ABORT);
                        }
                        else
                            bReturn = true;
                        break;

                    case "CheckBox":
                        CheckBox cb = (CheckBox)sender;
                        if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.MANUAL)
                        {
                            bReturn = false;
                            ////fAlarm.pfAlarm.SaveAlarm(cb.Name + " CheckBox Event Error", "Your Process Mode is Manual mode or Process Pause", "Please Check your Process status and mode change", ALARM_TYPE.ABORT);
                        }
                        else
                            bReturn = true;
                        break;

                    case "ToolStripMenuItem":
                        ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;
                        if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.MANUAL)
                        {
                            bReturn = false;
                            ////fAlarm.pfAlarm.SaveAlarm(tsmi.Name + " ToolStripMenuItem Event Error", "Your Process Mode is Manual mode or Process Pause", "Please Check your Process status and mode change", ALARM_TYPE.ABORT);
                        }
                        else
                            bReturn = true;
                        break;
                }
            }
            else   // False면 Auto Mode 일때 알람 발생
            {
                Type type = sender.GetType();
                switch (type.Name)
                {
                    case "Button":
                        Button b = (Button)sender;
                        if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.AUTO)
                        {
                            bReturn = false;
                            ////fAlarm.pfAlarm.SaveAlarm(b.Name + " Button Event Error", "Your Process Mode is Auto mode or Process Pause", "Please Check your Process status and mode change", ALARM_TYPE.ABORT);
                        }
                        else
                            bReturn = true;
                        break;

                    case "CheckBox":
                        CheckBox cb = (CheckBox)sender;
                        if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.AUTO)
                        {
                            bReturn = false;
                            ////fAlarm.pfAlarm.SaveAlarm(cb.Name + " CheckBox Event Error", "Your Process Mode is Auto mode or Process Pause", "Please Check your Process status and mode change", ALARM_TYPE.ABORT);
                        }
                        else
                            bReturn = true;
                        break;

                    case "ToolStripMenuItem":
                        ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;
                        if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.AUTO)
                        {
                            bReturn = false;
                            ////fAlarm.pfAlarm.SaveAlarm(tsmi.Name + " ToolStripMenuItem Event Error", "Your Process Mode is Auto mode or Process Pause", "Please Check your Process status and mode change", ALARM_TYPE.ABORT);
                        }
                        else
                            bReturn = true;
                        break;
                }
            }
            return bReturn;
        }

        private void btnPlcAlarmReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "PLC 알람리셋을 진행하시겠습니까?", "PLC 알람리셋", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.PLC_ALARM_RESET;
                Button button = (Button)sender;
                Invoke((MethodInvoker)delegate ()
                {
                    button.Enabled = false;
                });
            }
        }

        private void plcCommToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pMain.fMain.fInitSetting.SimMode || !CheckProcessMode(sender, false))
                return;

            foreach (Process process in Process.GetProcesses())
            {
                if (process.ProcessName.StartsWith("MelServer"))
                {
                    process.Kill();
                }
            }
            Process.Start("MelServer.exe");
        }

        /*
         * 설명 : 조명 컨트롤러 다시 연결 
         * 변수 : Click 이벤트
         * 출력 : None
         */
        private void lightControlCommToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Align 조명 컨트롤러 다시 연결 
        }

        private delegate void CBoxInvoke(CheckBox cb, bool data);
        public void DelCBoxEnableChange(CheckBox cb, bool data)
        {
            CBoxInvoke method = new CBoxInvoke(CBoxChange);
            cb.Invoke(method, new object[] { cb, data });
        }
        private void CBoxChange(CheckBox cb, bool data)
        {
            cb.Enabled = data;
        }

        private delegate void CButtonInvoke(Button btn, bool data);
        public void DelCButtonEnableChange(Button btn, bool data)
        {
            CButtonInvoke method = new CButtonInvoke(CButtonChange);
            btn.Invoke(method, new object[] { btn, data });
        }

        private void CButtonChange(Button btn, bool data)
        {
            btn.Enabled = data;
        }




        

        

    }
}
