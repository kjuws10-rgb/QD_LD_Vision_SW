using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using Obj_Global;
using Obj_Log;
using Obj_SubGUI;
using Obj_Timer;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_ALIGN : Form
    {
        public MainControl pMain;
        private CIni cFileIni;
        private CTimer cTimer;
        private S_FORM_CAMERA_ALIGN[] fCamera;
        private bool mblnProcessAfterLive;
        private bool mblnSaveOriginImageLog;
        private bool mblnSaveDumpImageLog;
        private bool mblnCamCenterLine;
        private bool mblnCamAutoLightProcess;
        private bool mbCameraLive;
        private bool mbTabControl;
        private bool mbLastTabControl;

        private int mintMarkInspRepeat;

        private CEnum.eJUDGE meJudge = new CEnum.eJUDGE();

        private delegate void CheckBoxInvoke(CheckBox ckb, bool ch, Color col);
        private delegate void LabelInvoke(Label lb, string text, Color color);
        private delegate void TabControlEnableInvoke(TabControl lb, bool data);
        public delegate void DelLogset(string s, LOG_TXT type);

        public S_FORM_ALIGN(MainControl mc)
        {
            InitializeComponent();

            cFileIni = new CIni("Align");
            cTimer = new CTimer();

            pMain = mc;

            mbTabControl = true;
            mbLastTabControl = true;

            fCamera = new S_FORM_CAMERA_ALIGN[CVar.ALIGN_CAMERA_COUNT];
        }

        public void Initialize()
        {
            fCamera[CVar.CAM1].TopLevel = false;
            panelCam1.Controls.Add(fCamera[CVar.CAM1]);
            fCamera[CVar.CAM1].Show();

            fCamera[CVar.CAM2].TopLevel = false;
            panelCam2.Controls.Add(fCamera[CVar.CAM2]);
            fCamera[CVar.CAM2].Show();

            fCamera[CVar.CAM3].TopLevel = false;
            panelCam3.Controls.Add(fCamera[CVar.CAM3]);
            fCamera[CVar.CAM3].Show();

            fCamera[CVar.CAM4].TopLevel = false;
            panelCam4.Controls.Add(fCamera[CVar.CAM4]);
            fCamera[CVar.CAM4].Show();

            ClickEventHandlerInit();

            ReadCameraCommonOptionFromIni();

            pMain.cAlignCore.ReadParam();
            GetUIUpdate();
        }

        public void ClickEventHandlerInit()
        {
            this.btnManualJudgement.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            this.btnManualStageMove.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            this.btnAlignSnap.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            this.cbAlignLive.CheckedChanged += new EventHandler(pMain.pfLogBox.OnClicked);
            this.cbCameraAutoLightProcess.CheckedChanged += new EventHandler(pMain.pfLogBox.OnClicked);
        }

        private void ReadCameraCommonOptionFromIni()
        {
            try
            {
                string section = "COMMON";

                mblnProcessAfterLive = ReadBool(section, "ProcessAfterLive", true, CVar.PathVariable.CAMERA_INI);
                mblnCamCenterLine = ReadBool(section, "CamCenterLine", true, CVar.PathVariable.CAMERA_INI);
                mblnCamAutoLightProcess = ReadBool(section, "CamAutoLightProcess", false, CVar.PathVariable.CAMERA_INI);
                mblnSaveOriginImageLog = ReadBool(section, "SaveOriginImageLog", true, CVar.PathVariable.CAMERA_INI);
                mblnSaveDumpImageLog = ReadBool(section, "SaveDumpImageLog", true, CVar.PathVariable.CAMERA_INI);

                mintMarkInspRepeat = ReadInt(section, "MarkInspRepeat", 0, CVar.PathVariable.CAMERA_INI);
            }
            catch
            {
                mblnProcessAfterLive = true;
                mblnCamCenterLine = true;
                mblnCamAutoLightProcess = false;
                mblnSaveOriginImageLog = true;
                mblnSaveDumpImageLog = true;
                mintMarkInspRepeat = 0;
            }
        }

        private bool ReadBool(string section, string key, bool bDefault, string strPath)
        {
            bool bRet = bDefault;

            try
            {
                object obj = cFileIni.Get(section, key, strPath);

                if (obj == null || String.IsNullOrEmpty(obj.ToString()))
                {
                    cFileIni.Set(section, key, bDefault.ToString(), strPath, false);
                    return bDefault;
                }

                if (!Boolean.TryParse(obj.ToString(), out bRet))
                {
                    if (obj.ToString() == "1") bRet = true;
                    else if (obj.ToString() == "0") bRet = false;
                    else bRet = bDefault;
                }
            }
            catch
            {
                bRet = bDefault;
            }

            return bRet;
        }

        private int ReadInt(string section, string key, int nDefault, string strPath)
        {
            int nRet = nDefault;

            try
            {
                object obj = cFileIni.Get(section, key, strPath);

                if (obj == null || String.IsNullOrEmpty(obj.ToString()))
                {
                    cFileIni.Set(section, key, nDefault.ToString(), strPath, false);
                    return nDefault;
                }

                if (!Int32.TryParse(obj.ToString(), out nRet))
                    nRet = nDefault;
            }
            catch
            {
                nRet = nDefault;
            }

            return nRet;
        }

        public void DelCheckedChange(CheckBox ckb, bool ch, Color col)
        {
            CheckBoxInvoke method = new CheckBoxInvoke(CheckBoxChecked);
            ckb.Invoke(method, new object[] { ckb, ch, col });
        }

        private void CheckBoxChecked(CheckBox ckb, bool ch, Color col)
        {
            ckb.Checked = ch;
            ckb.BackColor = col;
        }

        public void DelLabelChange(Label lb, string text, Color color)
        {
            LabelInvoke method = new LabelInvoke(LabelChange);
            lb.Invoke(method, new object[] { lb, text, color });
        }

        private void LabelChange(Label lb, string text, Color color)
        {
            lb.Text = text;
            lb.BackColor = color;
        }

        public void DelCTabControlEnableChange(TabControl tc, bool data)
        {
            TabControlEnableInvoke method = new TabControlEnableInvoke(CTabControlChange);
            tc.Invoke(method, new object[] { tc, data });
        }

        private void CTabControlChange(TabControl tc, bool data)
        {
            tc.Enabled = data;
        }

        public void DelLogSet(string s, LOG_TXT type)
        {
            if (this.InvokeRequired)
            {
                DelLogset log = new DelLogset(LogSetMsg);
                Invoke(log, new object[] { s, type });
            }
            else
                LogSetMsg(s, type);
        }

        private void LogSetMsg(string s, LOG_TXT type)
        {
            switch (type)
            {
                case LOG_TXT.AlignMonitorLog:
                    pMain.cTxtAlignMonitorLog.LogSet(LOG_TXT.AlignMonitorLog, s);
                    lbMainUpdateLog.Items.Add(DateTime.Now.ToString("[yyMMdd HH:mm:ss]") + s);
                    lbMainUpdateLog.SelectedIndex = this.lbMainUpdateLog.Items.Count - 1;

                    if (lbMainUpdateLog.Items.Count > 10000)
                        lbMainUpdateLog.Items.Clear();
                    break;

                case LOG_TXT.CalibrationLog:
                    pMain.cTxtCalibLog.LogSet(LOG_TXT.CalibrationLog, s);
                    lbCalibrationUpdateLog.Items.Add(DateTime.Now.ToString("[yyMMdd HH:mm:ss]") + s);
                    lbCalibrationUpdateLog.SelectedIndex = this.lbCalibrationUpdateLog.Items.Count - 1;

                    if (lbCalibrationUpdateLog.Items.Count > 10000)
                        lbCalibrationUpdateLog.Items.Clear();
                    break;
            }
        }

        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {
            try
            {
                if (mbLastTabControl != mbTabControl)
                {
                    tabControl.Enabled = mbTabControl;
                    mbLastTabControl = mbTabControl;
                }

                lbAlignSpecX.Text = pMain.cAlignCore.AlignXYAccuracy.ToString("f1");
                lbAlignSpecY.Text = pMain.cAlignCore.AlignXYAccuracy.ToString("f1");
                lbAlignSpecT.Text = pMain.cAlignCore.AlignThAccuracy.ToString("f4");

                lbRetryAlignSpec.Text = pMain.cAlignCore.SpecAlignRetry.ToString();
                lbRetryAlignCurrent.Text = pMain.cAlignCore.CurAlignRetry.ToString();

                lalStgCurPosX1.Text = ((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X1_POS, CEnum.DATATYPE.DOUBLE, 4)).ToString();
                lalStgCurPosX2.Text = ((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X2_POS, CEnum.DATATYPE.DOUBLE, 4)).ToString();
                lalStgCurPosY1.Text = ((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y1_POS, CEnum.DATATYPE.DOUBLE, 4)).ToString();
                lalStgCurPosY2.Text = ((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y2_POS, CEnum.DATATYPE.DOUBLE, 4)).ToString();

                if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_POS_DONE, CEnum.DATATYPE.INT, 0).ToString() == "0")
                    cbStageMoveDone.Checked = false;

                if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_POS_DONE, CEnum.DATATYPE.INT, 0).ToString() == "1")
                    cbStageMoveDone.Checked = true;
            }
            catch
            {
            }
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabControl tab = (TabControl)sender;

            switch (tab.SelectedIndex)
            {
                case 0:
                case 1:
                case 2:
                    pMain.cAlignCore.ReadParam();
                    GetUIUpdate();
                    break;
            }
        }

        public void GetUIUpdate()
        {
            try
            {
                if (pMain.cAlignCore == null)
                {
                    MessageBox.Show("[ERROR] cAlignCore is NULL");
                    return;
                }

                numCam1CalMarkScore.Text = pMain.cAlignCore.CalGlassScoreLimit[CVar.CAM1].ToString();
                numCam2CalMarkScore.Text = pMain.cAlignCore.CalGlassScoreLimit[CVar.CAM2].ToString();
                numCam3CalMarkScore.Text = pMain.cAlignCore.CalGlassScoreLimit[CVar.CAM3].ToString();
                numCam4CalMarkScore.Text = pMain.cAlignCore.CalGlassScoreLimit[CVar.CAM4].ToString();

                numCam1GlassAlignScore.Text = pMain.cAlignCore.AlignGlassScoreLimit[CVar.CAM1].ToString();
                numCam2GlassAlignScore.Text = pMain.cAlignCore.AlignGlassScoreLimit[CVar.CAM2].ToString();
                numCam3GlassAlignScore.Text = pMain.cAlignCore.AlignGlassScoreLimit[CVar.CAM3].ToString();
                numCam4GlassAlignScore.Text = pMain.cAlignCore.AlignGlassScoreLimit[CVar.CAM4].ToString();

                numX1CalLimit.Text = pMain.cAlignCore.CalMotionLimitX1.ToString();
                numX2CalLimit.Text = pMain.cAlignCore.CalMotionLimitX2.ToString();
                numY1CalLimit.Text = pMain.cAlignCore.CalMotionLimitY1.ToString();
                numY2CalLimit.Text = pMain.cAlignCore.CalMotionLimitY2.ToString();

                numCalOffsetX.Text = pMain.cAlignCore.CalOffsetX.ToString();
                numCalOffsetY.Text = pMain.cAlignCore.CalOffsetY.ToString();
                numCalOffsetT.Text = pMain.cAlignCore.CalOffsetT.ToString();

                numAlignSpecXYLimit.Text = pMain.cAlignCore.AlignXYAccuracy.ToString();
                numAlignSpecThLimit.Text = pMain.cAlignCore.AlignThAccuracy.ToString();
                numAlignSpecRetry.Text = pMain.cAlignCore.SpecAlignRetry.ToString();

                numStageMoveLimitX1.Text = pMain.cAlignCore.StageMoveLimitX1.ToString();
                numStageMoveLimitX2.Text = pMain.cAlignCore.StageMoveLimitX2.ToString();
                numStageMoveLimitY1.Text = pMain.cAlignCore.StageMoveLimitY1.ToString();
                numStageMoveLimitY2.Text = pMain.cAlignCore.StageMoveLimitY2.ToString();

                numAlignMovingDelay.Text = pMain.cAlignCore.AlignMovingDelay.ToString();
                numAlignRepeatCnt.Text = pMain.fAlign.MarkInspRepeatCnt.ToString();

                cbLiveModeAfterProcess.Checked = mblnProcessAfterLive;
                cbCameraCenterLine.Checked = mblnCamCenterLine;
                cbCameraAutoLightProcess.Checked = mblnCamAutoLightProcess;

                cbSaveOriginImageLog.Checked = mblnSaveOriginImageLog;
                cbSaveDumpImageLog.Checked = mblnSaveDumpImageLog;
            }
            catch
            {
                MessageBox.Show("[ERROR] Aligncore GetUIUpdate");
            }
        }

        private void cbAlignLive_CheckedChanged(object sender, EventArgs e)
        {
            LiveUpdate(cbAlignLive.Checked);
        }

        public void LiveUpdate(bool live)
        {
            if (live)
            {
                Invoke((MethodInvoker)delegate ()
                {
                    cbAlignLive.Checked = true;
                    mbCameraLive = true;
                    cbAlignLive.Text = "STOP";

                    pMain.fAlign.Camera[CVar.CAM1].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                    pMain.fAlign.Camera[CVar.CAM2].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                    pMain.fAlign.Camera[CVar.CAM3].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                    pMain.fAlign.Camera[CVar.CAM4].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                });
            }
            else
            {
                Invoke((MethodInvoker)delegate ()
                {
                    cbAlignLive.Checked = false;
                    mbCameraLive = false;
                    cbAlignLive.Text = "LIVE";

                    pMain.fAlign.Camera[CVar.CAM1].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                    pMain.fAlign.Camera[CVar.CAM2].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                    pMain.fAlign.Camera[CVar.CAM3].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                    pMain.fAlign.Camera[CVar.CAM4].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                });
            }
        }

        private void btnAlignSnap_Click(object sender, EventArgs e)
        {
            bool complete = false;
            int iCount = 0;

            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                pMain.fAlign.Camera[i].ACamera.CompleteFlag = false;
            }

            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                pMain.fAlign.Camera[i].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.SNAP;
            }

            do
            {
                complete = pMain.fAlign.Camera[CVar.CAM1].ACamera.CompleteFlag &&
                           pMain.fAlign.Camera[CVar.CAM2].ACamera.CompleteFlag &&
                           pMain.fAlign.Camera[CVar.CAM3].ACamera.CompleteFlag &&
                           pMain.fAlign.Camera[CVar.CAM4].ACamera.CompleteFlag;

                if (iCount > 100)
                    break;
                else
                    iCount++;

                System.Threading.Thread.Sleep(10);

            } while (!complete);
        }

        private void btnManualJudgement_Click(object sender, EventArgs e)
        {
            if (!pMain.fTop.CheckProcessMode(sender, false))
                return;

            if (pMain.pProc != null)
                pMain.pProc.AutoLightManualOn("MANUAL JUDGE");

            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                pMain.fAlign.Camera[i].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.TEACHING;
            }

            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.MEASURE;
        }

        private void btnManualStageMove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "얼라인 스테이지 동작을 진행하시겠습니까?", "스테이지 이동", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (!pMain.fTop.CheckProcessMode(sender, false))
                {
                    return;
                }

                try
                {
                    if (pMain.pProc != null)
                        pMain.pProc.AutoLightManualOn("MANUAL STAGE MOVE");

                    DelCTabControlEnableChange(tabControl, false);
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.MANUAL_STAGE_ALN_MOVE;
                }
                catch
                {
                }
            }
        }

        private void btnSetVirtualPosition_Click(object sender, EventArgs e)
        {
            CVar.VirtualOriginX1 = (double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X1_POS, CEnum.DATATYPE.DOUBLE, 4);
            CVar.VirtualOriginX2 = (double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X2_POS, CEnum.DATATYPE.DOUBLE, 4);
            CVar.VirtualOriginY1 = (double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y1_POS, CEnum.DATATYPE.DOUBLE, 4);
            CVar.VirtualOriginY2 = (double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y2_POS, CEnum.DATATYPE.DOUBLE, 4);
        }

        private void btnManualXYTMove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "얼라인 스테이지 메뉴얼 이동을 진행하시겠습니까?", "스테이지 이동", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (!pMain.fTop.CheckProcessMode(sender, false))
                {
                    return;
                }

                try
                {
                    if (pMain.pProc != null)
                        pMain.pProc.AutoLightManualOn("MANUAL XYT MOVE");

                    DelCTabControlEnableChange(tabControl, false);
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.MANUAL_STAGE_XYT_MOVE;
                }
                catch
                {
                }
            }
        }

        private void btnStageOrigin_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "얼라인 스테이지 원점이동을 진행하시겠습니까?", "스테이지 이동", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (!pMain.fTop.CheckProcessMode(sender, false))
                {
                    return;
                }

                try
                {
                    if (pMain.pProc != null)
                        pMain.pProc.AutoLightManualOn("MANUAL ORIGIN MOVE");

                    DelCTabControlEnableChange(tabControl, false);
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.MANUAL_STAGE_ORIGIN_MOVE;
                }
                catch
                {
                }
            }
        }

        private void OnFlagChanged(object sender, EventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            if (cb.Checked) cb.BackColor = Color.SpringGreen;
            else cb.BackColor = Color.Gainsboro;
        }

        private void lbMainUpdateLog_DoubleClick(object sender, EventArgs e)
        {
            lbMainUpdateLog.Items.Clear();
        }

        private void cbAutoCalibration_CheckedChanged(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "자동 캘리브레이션 동작을 진행하시겠습니까?", "자동 캘리브레이션", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (!pMain.fTop.CheckProcessMode(sender, false)) return;

                if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.AUTO)
                {
                    return;
                }

                if (cbAutoCalibration.Checked)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        if (pMain.pProc != null)
                            pMain.pProc.AutoLightManualOn("MANUAL CALIBRATION");

                        cbAutoCalibration.BackColor = Color.Cyan;
                        tabControl.Enabled = false;
                        pMain.fTop.DelCBoxEnableChange(pMain.fTop.cbRunMode, false);
                        CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.MANUAL_CALIBRATION;
                    });
                }
                else
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        cbAutoCalibration.BackColor = Color.Gainsboro;
                        tabControl.Enabled = true;
                        pMain.fTop.DelCBoxEnableChange(pMain.fTop.cbRunMode, true);
                        CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                    });
                }
            }
        }

        private void btnCalibParamSet_Click(object sender, EventArgs e)
        {
            SetCalUIUpdate();
        }

        public void SetCalUIUpdate()
        {
            string section = "";

            section = String.Format("COMMON");

            cFileIni.Set(section, "CalMotionLimitX1", numX1CalLimit.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "CalMotionLimitX2", numX2CalLimit.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "CalMotionLimitY1", numY1CalLimit.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "CalMotionLimitY2", numY2CalLimit.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);

            cFileIni.Set(section, "CalOffsetX", numCalOffsetX.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "CalOffsetY", numCalOffsetY.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "CalOffsetT", numCalOffsetT.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);

            cFileIni.Set(section, "StageMoveLimitX1", numStageMoveLimitX1.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "StageMoveLimitX2", numStageMoveLimitX2.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "StageMoveLimitY1", numStageMoveLimitY1.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "StageMoveLimitY2", numStageMoveLimitY2.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);

            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                section = String.Format("CAMERA{0}", i + 1);

                switch (i)
                {
                    case 0:
                        cFileIni.Set(section, "CalMarkScoreLimit", numCam1CalMarkScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;

                    case 1:
                        cFileIni.Set(section, "CalMarkScoreLimit", numCam2CalMarkScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;

                    case 2:
                        cFileIni.Set(section, "CalMarkScoreLimit", numCam3CalMarkScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;

                    case 3:
                        cFileIni.Set(section, "CalMarkScoreLimit", numCam4CalMarkScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;
                }
            }

            pMain.cAlignCore.SetUpdateDataAlignParam();
        }

        private void lbCalibrationUpdateLog_DoubleClick(object sender, EventArgs e)
        {
            lbCalibrationUpdateLog.Items.Clear();
        }

        private void btnAlignParamSet_Click(object sender, EventArgs e)
        {
            try
            {
                SetConditionUIUpdate();
                pMain.cAlignCore.ReadParam();
            }
            catch
            {
                MessageBox.Show("[ERROR] cAlignCore.ReadParam");
            }
        }

        private void btnCalDataSet_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(new Form() { TopMost = true }, "캘리브레이션 오프셋 값을 저장하시겠습니까?", "오프셋 설정", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                double[] caloffset = new double[3]
                {
                    (double)numPosMoveX.Value / 1000,
                    (double)numPosMoveY.Value / 1000,
                    (double)numPosMoveT.Value / 1000
                };

                numCalOffsetX.Text = caloffset[0].ToString("f3");
                numCalOffsetY.Text = caloffset[1].ToString("f3");
                numCalOffsetT.Text = caloffset[2].ToString("f3");

                pMain.cAlignCore.CalOffsetX = caloffset[0];
                pMain.cAlignCore.CalOffsetY = caloffset[1];
                pMain.cAlignCore.CalOffsetT = caloffset[2];

                SetCalUIUpdate();
                pMain.cAlignCore.SetUpdateDataAlignParam();
            }
        }

        public void SetConditionUIUpdate()
        {
            string section = "";

            section = String.Format("COMMON");

            cFileIni.Set(section, "XY-AlignAccuracy", numAlignSpecXYLimit.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "Th-AlignAccuracy", numAlignSpecThLimit.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "Retry-Align", Math.Round(numAlignSpecRetry.Value).ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "AlignMovingDelay", numAlignMovingDelay.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);

            pMain.cAlignCore.AlignMovingDelay = Int32.Parse(numAlignMovingDelay.Value.ToString());

            section = String.Format("COMMON");

            cFileIni.Set(section, "MarkInspRepeat", numAlignRepeatCnt.Value.ToString(), CVar.PathVariable.CAMERA_INI, false);
            pMain.fAlign.MarkInspRepeatCnt = Int32.Parse(numAlignRepeatCnt.Value.ToString());

            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                section = String.Format("CAMERA{0}", i + 1);

                switch (i)
                {
                    case 0:
                        cFileIni.Set(section, "AlignGlassScoreLimit", numCam1GlassAlignScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;

                    case 1:
                        cFileIni.Set(section, "AlignGlassScoreLimit", numCam2GlassAlignScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;

                    case 2:
                        cFileIni.Set(section, "AlignGlassScoreLimit", numCam3GlassAlignScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;

                    case 3:
                        cFileIni.Set(section, "AlignGlassScoreLimit", numCam4GlassAlignScore.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
                        break;
                }
            }

            section = String.Format("COMMON");

            cFileIni.Set(section, "StageMoveLimitX1", numStageMoveLimitX1.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "StageMoveLimitX2", numStageMoveLimitX2.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "StageMoveLimitY1", numStageMoveLimitY1.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);
            cFileIni.Set(section, "StageMoveLimitY2", numStageMoveLimitY2.Value.ToString(), CVar.PathVariable.ALIGN_INI, false);

            cFileIni.Set(section, "ProcessAfterLive", cbLiveModeAfterProcess.Checked.ToString(), CVar.PathVariable.CAMERA_INI, false);
            cFileIni.Set(section, "CamCenterLine", cbCameraCenterLine.Checked.ToString(), CVar.PathVariable.CAMERA_INI, false);
            cFileIni.Set(section, "CamAutoLightProcess", cbCameraAutoLightProcess.Checked.ToString(), CVar.PathVariable.CAMERA_INI, false);
            cFileIni.Set(section, "SaveOriginImageLog", cbSaveOriginImageLog.Checked.ToString(), CVar.PathVariable.CAMERA_INI, false);
            cFileIni.Set(section, "SaveDumpImageLog", cbSaveDumpImageLog.Checked.ToString(), CVar.PathVariable.CAMERA_INI, false);

            mblnProcessAfterLive = cbLiveModeAfterProcess.Checked;
            mblnCamCenterLine = cbCameraCenterLine.Checked;
            mblnCamAutoLightProcess = cbCameraAutoLightProcess.Checked;
            mblnSaveOriginImageLog = cbSaveOriginImageLog.Checked;
            mblnSaveDumpImageLog = cbSaveDumpImageLog.Checked;

            if (pMain != null && pMain.pProc != null)
                pMain.pProc.ApplyAutoLightCurrentMode("OPTION SAVE");
        }

        private void numCam1GlassAlignScore_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.AlignGlassScoreLimit[0] = (int)obj.Value;
        }

        private void numCam2GlassAlignScore_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.AlignGlassScoreLimit[1] = (int)obj.Value;
        }

        private void numCam3GlassAlignScore_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.AlignGlassScoreLimit[2] = (int)obj.Value;
        }

        private void numCam4GlassAlignScore_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.AlignGlassScoreLimit[3] = (int)obj.Value;
        }

        private void numAlignSpecLimit_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.AlignXYAccuracy = (double)obj.Value;
        }

        private void numAlignSpecThLimit_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.AlignThAccuracy = (double)obj.Value;
        }

        private void numAlignSpecRetry_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            pMain.cAlignCore.SpecAlignRetry = (int)obj.Value;
        }

        public S_FORM_CAMERA_ALIGN[] Camera { get { return fCamera; } set { fCamera = value; } }
        public bool ProcessAfterLive { get { return mblnProcessAfterLive; } set { mblnProcessAfterLive = value; } }
        public bool CamCenterLine { get { return mblnCamCenterLine; } set { mblnCamCenterLine = value; } }
        public bool CamAutoLightProcess { get { return mblnCamAutoLightProcess; } set { mblnCamAutoLightProcess = value; } }
        public bool SaveOriginImageLog { get { return mblnSaveOriginImageLog; } set { mblnSaveOriginImageLog = value; } }
        public bool SaveDumpImageLog { get { return mblnSaveDumpImageLog; } set { mblnSaveDumpImageLog = value; } }
        public bool bCheckCamLive { get { return mbCameraLive; } set { mbCameraLive = value; } }

        public int MarkInspRepeatCnt { get { return mintMarkInspRepeat; } set { mintMarkInspRepeat = value; } }

        public CEnum.eJUDGE Judge { get { return meJudge; } set { meJudge = value; } }
    }
}