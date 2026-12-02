using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using Obj_SubGUI;
using Obj_Global;
using Obj_Log;

namespace SLD_ALIGN_SW
{
    public class MainControl
    {
        private int mintInitIndex = 0;
        private string mstrInitStatus = "", mstrInitError = "";
        private CIni cFileIni;

        // 폼 변수 선언
        public FORM_MAIN fMain;
        public S_FORM_ALIGN fAlign;
        public S_FORM_INTERFACE fInterface;
        public S_FORM_LOGVIEW fLog;
        public S_FORM_BOTTOM fBottom;
        public S_FORM_TOP fTop;
        public S_FORM_VISION fVision;
        public P_FORM_ALIGN_CORE pfAlignCore;
        public P_FORM_LOG_BOX pfLogBox;
        public P_FORM_SYSTEM_INIT pfSystemInit;

        public S_FROM_ALARM sfAlarm;

        // 클래스 변수 선언
        public CMainProcess pProc;
        public CSafety cSafety;
        public CAlignCore cAlignCore;
        public CMelsec cMelec;
        public CAlignProcess cAlignProc;
        public CResult cResult;

        // Align Light
        public CAlignLight[] cAlignLight = new CAlignLight[2];
        public CLightParameterStore cLightParam;

        public CTxt cTxtCalibLog = new CTxt(LOG_TXT.CalibrationLog);
        public CTxt cTxtAlignMonitorLog = new CTxt(LOG_TXT.AlignMonitorLog);

        public int InitIndex { get { return mintInitIndex; } set { mintInitIndex = value; } }

        public MainControl(FORM_MAIN fm)
        {
            fMain = fm;
        }

        public bool Initialize()
        {
            bool bReturn = false;

            switch (mintInitIndex)
            {
                case 0:
                    // 프로그램 로딩 팝업 실행
                    mstrInitStatus = "";
                    mstrInitError = "No Error";
                    pfSystemInit = new P_FORM_SYSTEM_INIT();
                    pfSystemInit.TopLevel = true;
                    pfSystemInit.Show();
                    bReturn = false;
                    break;

                case 1:
                    bReturn = false;
                    mstrInitStatus = "설정파일 셋팅";
                    mstrInitError = "No Error";

                    CVar.PathVariable.ALIGN_PATH = Application.StartupPath + "\\AlignCore\\";
                    cFileIni = new CIni("Vision");

                    if (!Directory.Exists(CVar.PathVariable.ALIGN_PATH))
                    {
                        Directory.CreateDirectory(CVar.PathVariable.ALIGN_PATH);
                    }

                    CVar.PathVariable.ALIGN_INI = Application.StartupPath + "\\AlignCore\\Align.ini";
                    if (cFileIni.CreateIniFile(CVar.PathVariable.ALIGN_INI))
                    {
                        ParamInit("Align");
                    }

                    CVar.PathVariable.CAMERA_PATH = Application.StartupPath + "\\Camera\\";
                    if (!Directory.Exists(CVar.PathVariable.CAMERA_PATH))
                    {
                        Directory.CreateDirectory(CVar.PathVariable.CAMERA_PATH);
                    }

                    CVar.PathVariable.CAMERA_INI = Application.StartupPath + "\\Camera\\Camera.ini";
                    if (cFileIni.CreateIniFile(CVar.PathVariable.CAMERA_INI))
                    {
                        ParamInit("Camera");
                    }

                    // Light 설정파일 생성
                    CVar.LIGHT_PARAM_PATH = Application.StartupPath + "\\Light\\";
                    if (!Directory.Exists(CVar.LIGHT_PARAM_PATH))
                    {
                        Directory.CreateDirectory(CVar.LIGHT_PARAM_PATH);
                    }

                    CVar.LIGHT_PARAM_INI = CVar.LIGHT_PARAM_PATH + "Light.ini";

                    cLightParam = new CLightParameterStore();
                    cLightParam.EnsureDefault();
                    cLightParam.LoadSystemSettingFromIni();

                    break;

                case 2:
                    // 클래스 생성
                    mstrInitStatus = "프로세스 초기화";
                    mstrInitError = "No Error";

                    pProc = new CMainProcess(this);
                    cMelec = new CMelsec(this);
                    cSafety = new CSafety(this);
                    cAlignCore = new CAlignCore(this);
                    cAlignProc = new CAlignProcess(this);
                    cResult = new CResult(this);

                    InitializeAlignLightController();

                    if (cLightParam == null)
                        cLightParam = new CLightParameterStore();

                    cLightParam.LoadSystemSettingFromIni();

                    if (CVar.LIGHT_APPLY_SAVED_PARAM_ON_INIT)
                    {
                        cLightParam.ApplySavedCameraLightToController(this, true);
                    }
                    else
                    {
                        cLightParam.ApplySavedCameraLightToController(this, false);
                    }

                    bReturn = false;
                    break;

                case 3:
                    // 클래스 초기화
                    mstrInitStatus = "프로세스 초기화 완료";
                    mstrInitError = "No Error";
                    cAlignCore.Initialize();
                    bReturn = false;
                    break;

                case 4:
                    // 폼 생성
                    mstrInitStatus = "UI 초기화";
                    mstrInitError = "No Error";

                    // 생성순서 지킬것!!
                    pfLogBox = new P_FORM_LOG_BOX(Color.Black, Color.LimeGreen);
                    pfAlignCore = new P_FORM_ALIGN_CORE(this);

                    fAlign = new S_FORM_ALIGN(this);
                    fInterface = new S_FORM_INTERFACE(this);
                    fTop = new S_FORM_TOP(this);
                    fLog = new S_FORM_LOGVIEW(this);
                    fBottom = new S_FORM_BOTTOM(this);
                    fVision = new S_FORM_VISION(this);

                    sfAlarm = new S_FROM_ALARM(this);

                    this.fAlign.TopLevel = false;
                    this.fAlign.Hide();
                    this.fMain.panelMain.Controls.Add(this.fAlign);

                    this.fInterface.TopLevel = false;
                    this.fInterface.Hide();
                    this.fMain.panelMain.Controls.Add(this.fInterface);

                    this.fLog.TopLevel = false;
                    this.fLog.Hide();
                    this.fMain.panelMain.Controls.Add(this.fLog);

                    this.fBottom.TopLevel = false;
                    this.fBottom.Hide();
                    this.fMain.panelBottom.Controls.Add(this.fBottom);

                    this.fTop.TopLevel = false;
                    this.fTop.Hide();
                    this.fMain.panelTop.Controls.Add(this.fTop);

                    this.fVision.TopMost = true;
                    this.fVision.Hide();
                    this.fVision.FormVisible = false;

                    bReturn = false;
                    break;

                case 5:
                    // 폼 초기화
                    mstrInitStatus = "";
                    mstrInitError = "No Error";

                    fTop.Initialize();

                    // 얼라인 카메라 생성
                    fAlign.Camera[CVar.CAM1] = new S_FORM_CAMERA_ALIGN(this, 1, CEnum.eCAMMODE.ALIGN);
                    fAlign.Camera[CVar.CAM2] = new S_FORM_CAMERA_ALIGN(this, 2, CEnum.eCAMMODE.ALIGN);
                    fAlign.Camera[CVar.CAM3] = new S_FORM_CAMERA_ALIGN(this, 3, CEnum.eCAMMODE.ALIGN);
                    fAlign.Camera[CVar.CAM4] = new S_FORM_CAMERA_ALIGN(this, 4, CEnum.eCAMMODE.ALIGN);

                    // Review 카메라 생성
                    fAlign.Initialize();
                    pfAlignCore.Initialize();

                    // 저장된 조명값을 카메라 객체에 반영
                    if (cLightParam != null)
                    {
                        cLightParam.LoadSavedLightToCameraObject(this);
                    }

                    bReturn = false;
                    break;

                case 6:
                    // 스레드 시작
                    mstrInitStatus = "프로세스 시작";
                    mstrInitError = "No Error";

                    pProc.Start(CVar.PROCESS_THREAD_TIMER, "Main Process Scanning");
                    cAlignProc.Start(CVar.PROCESS_THREAD_TIMER, "Align Scanning");
                    cSafety.Start(CVar.SAFETY_THREAD_TIMER, "Safety Display Scanning");

                    StartAlignLightThread();

                    for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                    {
                        fAlign.Camera[i].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                        fAlign.Camera[i].ACamera.Start(CVar.CAMERA_THREAD_TIMER, "Real Camera" + (i + 1) + "Scanning");
                    }

                    bReturn = false;
                    break;

                case 7:
                    // 타이머 시작
                    mstrInitStatus = "타이머 시작";
                    mstrInitError = "No Error";

                    fAlign.timerDataUpdate.Enabled = true;
                    fInterface.timerDataUpdate.Enabled = false;
                    fLog.timerDataUpdate.Enabled = true;
                    fTop.timerDataUpdate.Enabled = true;

                    bReturn = false;
                    break;

                case 8:
                    // 기타 설정 업데이트
                    mstrInitStatus = "기타 설정 업데이트";
                    mstrInitError = "No Error";

                    // FolderMangement 실행여부 판단
                    int bAbleCheck = 0;
                    foreach (Process process in Process.GetProcesses())
                    {
                        if (process.ProcessName.StartsWith("FolderMangement"))
                        {
                            bAbleCheck++;
                        }
                    }

                    if (bAbleCheck == 0)
                    {
                        Process.Start("FolderMangement.exe");
                    }

                    if (fMain.fInitSetting.SimMode)
                        fTop.lbProgramMode.Text = "Simulation";
                    else
                        fTop.lbProgramMode.Text = "Equipment";

                    mintInitIndex = 100;
                    bReturn = true;
                    break;
            }

            pfSystemInit.SetProgress(mstrInitStatus, mstrInitError);

            return bReturn;
        }

        private void InitializeAlignLightController()
        {
            try
            {
                int nCreateCount = CVar.LIGHT_CONTROL_COUNT;

                if (nCreateCount <= 0)
                    nCreateCount = 1;

                if (nCreateCount > cAlignLight.Length)
                    nCreateCount = cAlignLight.Length;

                for (int i = 0; i < nCreateCount; i++)
                {
                    if (cAlignLight[i] == null)
                        cAlignLight[i] = new CAlignLight(this, i);
                }
            }
            catch
            {
            }
        }

        private void StartAlignLightThread()
        {
            try
            {
                if (cAlignLight == null) return;

                for (int i = 0; i < cAlignLight.Length; i++)
                {
                    if (cAlignLight[i] != null)
                    {
                        cAlignLight[i].Start(CVar.PROCESS_THREAD_TIMER, "Align Light " + (i + 1).ToString() + " Scanning");
                    }
                }
            }
            catch
            {
            }
        }

        public bool SaveCameraLightParam(int nCamNo, int nSpotValue, int nRingValue)
        {
            try
            {
                if (cLightParam == null)
                    cLightParam = new CLightParameterStore();

                return cLightParam.SaveCameraLight(this, nCamNo, nSpotValue, nRingValue);
            }
            catch
            {
                return false;
            }
        }

        public bool ApplySavedLightParam()
        {
            try
            {
                if (cLightParam == null)
                    cLightParam = new CLightParameterStore();

                cLightParam.LoadSystemSettingFromIni();

                return cLightParam.ApplySavedCameraLightToController(this, true);
            }
            catch
            {
                return false;
            }
        }

        public void ParamInit(string type)
        {
            string section = "";

            switch (type)
            {
                case "Align":
                    section = String.Format("COMMON");
                    cFileIni.Set(section, "TotalStageNumber", "3", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "AlignStageNo", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CameraNumber", "4", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "XY-AlignAccuracy", "1", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "Th-AlignAccuracy", "0.005", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "Retry-Align", "10", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalMotionLimitX1", "2", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalMotionLimitX2", "2", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalMotionLimitY1", "2", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalMotionLimitY2", "2", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalOffsetX", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalOffsetY", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "CalOffsetT", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "AutoOffset", "false", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "AlignMovingDelay", "100", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "AlignOffsetFactor", "1", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "OffsetDataX", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "OffsetDataY", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "OffsetDataT", "0", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "StageMoveLimitX1", "3", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "StageMoveLimitX2", "3", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "StageMoveLimitY1", "3", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "StageMoveLimitY2", "3", CVar.PathVariable.ALIGN_INI, false);
                    cFileIni.Set(section, "ManualAlignType", "NONE", CVar.PathVariable.ALIGN_INI, false);

                    for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                    {
                        section = String.Format("CAMERA{0}", i + 1);
                        cFileIni.Set(section, "CalGlassScoreLimit", "90", CVar.PathVariable.ALIGN_INI, false);
                        cFileIni.Set(section, "AlignGlassScoreLimit", "90", CVar.PathVariable.ALIGN_INI, false);
                    }
                    break;

                case "Camera":
                    section = String.Format("COMMON");
                    cFileIni.Set(section, "LiveInterval", "100", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "ImageWidth", "2448", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "ImageHeight", "2048", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "ProcessAfterLive", "true", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "CamCenterLine", "true", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "CamAutoLightProcess", "true", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "SaveOriginImageLog", "true", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "SaveDumpImageLog", "true", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "FilePeriodDay", "30", CVar.PathVariable.CAMERA_INI, false);
                    cFileIni.Set(section, "MarkInspRepeat", "0", CVar.PathVariable.CAMERA_INI, false);

                    for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                    {
                        section = String.Format("CAMERA{0}", i + 1);
                        cFileIni.Set(section, "FgEnable", "true", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "FgCamPort", "Sony", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "ImageRot", "false", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "MirrorRow", "false", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "MirrorCol", "false", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "SaveImageMaxNo", "100000", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "SaveImageNo", "1", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "GlassSetModelName", "\\", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "GlassMatchType", CEnum.eMATCHTYPE.GRAY.ToString(), CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "Exposure", "100", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "Gain", "10", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "Gamma", "0.1", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "FrameRate", "10", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "SpotLight", "0", CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "RingLight", "0", CVar.PathVariable.CAMERA_INI, false);
                    }
                    break;

                default:
                    break;
            }
        }

        public void Deinitialize()
        {
            try
            {
                if (cLightParam != null)
                {
                    cLightParam.SaveAllFromCurrentCache(this);
                }

                if (pProc != null)
                    pProc.Stop();

                if (cAlignProc != null)
                    cAlignProc.Stop();

                if (cMelec != null)
                    cMelec.DeInitialize();

                if (cSafety != null)
                    cSafety.DeInitialize();

                if (fAlign != null && fAlign.Camera != null)
                {
                    for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                    {
                        if (fAlign.Camera[i] == null) continue;

                        fAlign.Camera[i].DeInitialize();
                        fAlign.Camera[i].ACamera.Stop();

                        if (!fMain.fInitSetting.SimMode && fAlign.Camera[i].ACamera.FgEnable)
                            fAlign.Camera[i].ACamera.CloseFG();
                    }
                }

                if (cAlignLight != null)
                {
                    for (int i = 0; i < cAlignLight.Length; i++)
                    {
                        if (cAlignLight[i] != null)
                        {
                            cAlignLight[i].DeInitialize();
                        }
                    }
                }
            }
            catch
            {
            }
        }
    }
}