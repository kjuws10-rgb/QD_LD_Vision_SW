using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows;
using System.Drawing;
using System.Threading;
using System.Collections;
using HalconDotNet;
using Obj_Thread;
using Obj_Global;
using Obj_SubGUI;
using Obj_Log;
using Obj_Timer;

namespace SLD_ALIGN_SW
{
    public class CMainProcess : CtrlThread
    {
        public MainControl pMain;

        private string mstrLogMsg = "";
        private CTimer cTimer;
        private long mlngTimeStart;
        private double mdblStepTime = 0;

        private double mdblSeqProcessTime;

        private const int AUTO_STEP_COUNT = 1;
        private bool[] mblnAutoSeqStep = new bool[AUTO_STEP_COUNT];
        private int[] mintAutoSeqStep = new int[AUTO_STEP_COUNT];

        // =================================================================================================
        // Auto Light Control
        //
        // IPSVisionSW 방식과 동일한 동기식 Auto Light 처리 구조
        //
        // 1. AUTO READY 상태에서 Request가 없으면 Auto Light 옵션 ON 대상 조명을 OFF 상태로 유지한다.
        // 2. PLC Request 수신 시 Ready OFF Flag를 초기화한다.
        // 3. 실제 Process 시작 전 조명을 강제 OFF 한다.
        // 4. 이후 저장된 조명값 기준으로 다시 ON 한다.
        // 5. Process 완료 후 조명을 OFF 한다.
        // 6. Manual READY 복귀 시 READY OFF Flag가 있으면 조명을 ON 복귀한다.
        //
        // 주의:
        // 이전 Worker Thread 방식은 제거한다.
        // =================================================================================================
        private bool mblnAutoLightOnAlignCamera = false;
        private bool mblnAutoReadyLightOffDone = false;
        private const int AUTO_LIGHT_COMMAND_DELAY = 30;

        public CMainProcess(MainControl mc)
        {
            pMain = mc;
            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
            cTimer = new CTimer();
        }

        public override void Run()
        {
            switch (CVar.ProcessVariable.EQ_STATUS)
            {
                // Manual mode
                case CEnum.eEQSTATUS.MANUAL:
                    switch (CVar.ProcessVariable.EQ_PROCCTRL)
                    {
                        case CEnum.ePROCCTRL.READY:
                            ResetAutoReadyLightOffFlag();
                            break;

                        case CEnum.ePROCCTRL.MANUAL_STAGE_ALN_MOVE:
                            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                            AutoLightManualOn("MANUAL STAGE ALIGN MOVE");
                            ManualStageMove(CEnum.eMANUALMODE.ALIGN_MOVE);
                            break;

                        case CEnum.ePROCCTRL.MANUAL_STAGE_ORIGIN_MOVE:
                            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                            AutoLightManualOn("MANUAL STAGE ORIGIN MOVE");
                            ManualStageMove(CEnum.eMANUALMODE.ORIGIN_MOVE);
                            break;

                        case CEnum.ePROCCTRL.MANUAL_STAGE_XYT_MOVE:
                            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                            AutoLightManualOn("MANUAL STAGE XYT MOVE");
                            ManualStageMove(CEnum.eMANUALMODE.ONLY_XYT_MOVE);
                            break;

                        case CEnum.ePROCCTRL.MANUAL_CALIBRATION:
                            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                            AutoLightManualOn("MANUAL CALIBRATION");
                            break;

                        case CEnum.ePROCCTRL.PLC_ALARM_RESET:
                            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                            break;
                    }
                    break;

                // Auto mode
                case CEnum.eEQSTATUS.AUTO:
                    if (!CheckAlarm())
                        break;

                    switch (CVar.ProcessVariable.EQ_PROCCTRL)
                    {
                        case CEnum.ePROCCTRL.READY:
                            mlngTimeStart = cTimer.GetTimeNow();

                            mblnAutoSeqStep = new bool[AUTO_STEP_COUNT]
                            {
                                ConvertBitToBoolData(pMain.cMelec.GetData(M_ID.RECV_B_STG_ALN_ABLE, CEnum.DATATYPE.INT, 0))
                            };

                            BitArray convert = new BitArray(mblnAutoSeqStep);
                            convert.CopyTo(mintAutoSeqStep, 0);

                            /*
                             * AUTO READY 상태에서 PLC Request가 없을 경우
                             * Auto Light 옵션이 ON이면 조명을 OFF 상태로 유지한다.
                             */
                            if (mintAutoSeqStep[0] <= 0)
                            {
                                if (false == EnsureAutoLightOffBeforeRequest())
                                {
                                    OccurAlarm(CEnum.eALARMNUM.INTERFACE_TIMEOUT);
                                    InterfaceIOClear();
                                }

                                break;
                            }

                            /*
                             * PLC Request 수신
                             * 다음 READY 복귀 시 다시 OFF 유지 루틴이 동작할 수 있도록 Flag 초기화
                             */
                            ResetAutoReadyLightOffFlag();

                            switch (mintAutoSeqStep[0])
                            {
                                case 0:
                                    break;

                                case 1:
                                    /*
                                     * 실제 Process 시작 전에 조명을 한 번 더 강제 OFF 한다.
                                     * 이후 Auto Light ON을 수행한다.
                                     *
                                     * OFF → ON 순서로 정규화하는 이유:
                                     * 1. 이전 수동 조명 상태 제거
                                     * 2. 컨트롤러 내부 상태 불일치 제거
                                     * 3. 이전 공정 비정상 종료 잔류 상태 제거
                                     */
                                    if (false == SetAutoLightOffBeforeProcessStart())
                                    {
                                        OccurAlarm(CEnum.eALARMNUM.INTERFACE_TIMEOUT);
                                        InterfaceIOClear();
                                        break;
                                    }

                                    if (false == SetAutoLightForProcess(true))
                                    {
                                        OccurAlarm(CEnum.eALARMNUM.INTERFACE_TIMEOUT);
                                        SetAutoLightForProcess(false);
                                        InterfaceIOClear();
                                        break;
                                    }

                                    mlngTimeStart = cTimer.GetTimeNow();
                                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.AUTO_FIRST_JUDGE;
                                    break;
                            }
                            break;

                        case CEnum.ePROCCTRL.AUTO_FIRST_JUDGE:
                            CheckOnlyJudge();
                            break;

                        case CEnum.ePROCCTRL.AUTO_NORMAL_ALIGN:
                            AutoAlign();
                            break;

                        case CEnum.ePROCCTRL.PLC_ALARM_RESET:
                            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                            break;
                    }
                    break;
            }
        }

        #region Auto Light Control

        private void AutoLightLog(string strMsg)
        {
            try
            {
                if (pMain == null)
                    return;

                if (pMain.fAlign == null)
                    return;

                pMain.fAlign.DelLogSet("[AUTO_LIGHT] " + strMsg, LOG_TXT.AlignMonitorLog);
            }
            catch
            {
            }
        }

        private bool IsAutoLightOptionUse()
        {
            bool bRet = false;

            try
            {
                if (pMain == null)
                    return false;

                if (pMain.fAlign == null)
                    return false;

                bRet = pMain.fAlign.CamAutoLightProcess;
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        private bool IsValidAlignLightController()
        {
            try
            {
                if (pMain == null)
                    return false;

                if (pMain.cAlignLight == null)
                    return false;

                if (pMain.cAlignLight.Length <= 0)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        /*
         * 설명:
         * 현재 설비 모드 기준으로 조명 상태를 즉시 적용한다.
         *
         * S_FORM_ALIGN, S_FORM_TOP 기존 호출 호환용 public 함수.
         */
        public void ApplyAutoLightCurrentMode(string strReason)
        {
            try
            {
                if (String.IsNullOrEmpty(strReason))
                    strReason = "-";

                if (!IsAutoLightOptionUse())
                {
                    if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.MANUAL)
                        AutoLightManualOn(strReason + " / OPTION OFF / MANUAL RESTORE");

                    return;
                }

                if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.MANUAL)
                {
                    AutoLightManualOn(strReason + " / MANUAL");
                    return;
                }

                if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.AUTO)
                {
                    if (CVar.ProcessVariable.EQ_PROCCTRL == CEnum.ePROCCTRL.READY)
                    {
                        EnsureAutoLightOffBeforeRequest();
                    }
                    else
                    {
                        SetAutoLightForProcess(true);
                    }
                }
            }
            catch
            {
            }
        }

        /*
         * 설명:
         * Manual 작업 시 조명 ON 복귀.
         *
         * S_FORM_ALIGN 기존 호출 호환용 public 함수.
         */
        public bool AutoLightManualOn(string strReason)
        {
            try
            {
                AutoLightLog(String.Format("MANUAL LIGHT ON REQUEST / {0}", strReason));
                return SetAutoLightForProcess(true);
            }
            catch
            {
                return false;
            }
        }

        /*
         * 설명:
         * Align Camera 조명 ON/OFF.
         *
         * ON:
         * Light.ini에 저장된 Spot/Ring 값과 저장된 OnOff 상태 기준으로 적용.
         *
         * OFF:
         * Auto 대상 조명을 OFF.
         */
        private bool SetAutoLightAlignCamera(bool bOn)
        {
            bool bRet = false;
            bool bSendToController = true;

            try
            {
                AutoLightLog(String.Format("ALIGN CAMERA LIGHT {0} START", bOn ? "ON" : "OFF"));

                if (!CVar.LIGHT_CONTROL_ENABLE)
                {
                    mblnAutoLightOnAlignCamera = bOn;
                    AutoLightLog(String.Format("LIGHT CONTROL DISABLE. ALIGN CAMERA LIGHT {0} SKIP", bOn ? "ON" : "OFF"));
                    return true;
                }

                if (pMain == null)
                    return false;

                if (false == IsValidAlignLightController())
                {
                    AutoLightLog("ALIGN LIGHT CTRL INVALID");
                    return false;
                }

                if (pMain.cLightParam == null)
                    pMain.cLightParam = new CLightParameterStore();

                bSendToController = true;

                bRet = pMain.cLightParam.ApplySavedCameraLightForAutoProcess(
                    pMain,
                    bOn,
                    bSendToController
                    );

                if (bRet)
                    mblnAutoLightOnAlignCamera = bOn;
            }
            catch (Exception ex)
            {
                bRet = false;
            }

            AutoLightLog(String.Format("ALIGN CAMERA LIGHT {0} RESULT={1}", bOn ? "ON" : "OFF", bRet.ToString()));
            return bRet;
        }

        /*
         * 설명:
         * AUTO READY 상태에서 Request가 없을 때 조명을 OFF 상태로 유지.
         * 옵션이 ON인 경우에만 강제 OFF 한다.
         */
        private bool EnsureAutoLightOffBeforeRequest()
        {
            bool bRet = true;
            bool bUseOption = false;

            try
            {
                bUseOption = IsAutoLightOptionUse();

                if (false == bUseOption)
                {
                    mblnAutoReadyLightOffDone = false;
                    return true;
                }
                
                if (false == mblnAutoReadyLightOffDone)
                {
                    if (false == SetAutoLightAlignCamera(false))
                    {
                        AutoLightLog("AUTO READY - ALIGN LIGHT FORCE OFF FAIL");
                        mblnAutoReadyLightOffDone = bRet;
                    }
                    else
                    {
                        mblnAutoReadyLightOffDone = true;
                    }
                }
            }
            catch (Exception ex)
            {
                bRet = false;
            }

            return bRet;
        }

        /*
         * 설명:
         * Request를 받은 후 실제 Process 시작 전에 조명을 먼저 OFF.
         * 이후 SetAutoLightForProcess(true)에서 다시 ON 한다.
         */
        private bool SetAutoLightOffBeforeProcessStart()
        {
            bool bUseOption = false;

            try
            {
                bUseOption = IsAutoLightOptionUse();

                if (false == bUseOption)
                {
                    AutoLightLog("AUTO LIGHT OPTION OFF. BEFORE PROCESS OFF SKIP");
                    return true;
                }

                AutoLightLog("ALIGN LIGHT FORCE OFF BEFORE PROCESS START");

                if (false == SetAutoLightAlignCamera(false))
                    return false;

                Thread.Sleep(AUTO_LIGHT_COMMAND_DELAY);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /*
         * 설명:
         * Process Auto Light ON/OFF.
         */
        private bool SetAutoLightForProcess(bool bOn)
        {
            bool bUseOption = false;

            try
            {
                bUseOption = IsAutoLightOptionUse();

                if (bOn)
                {
                    if (false == bUseOption)
                    {
                        AutoLightLog("AUTO LIGHT OPTION OFF. PROCESS LIGHT ON SKIP");
                        return true;
                    }

                    return SetAutoLightAlignCamera(true);
                }
                else
                {
                    /*
                     * 기존 문제점:
                     * mblnAutoLightOnAlignCamera == false이면 OFF 명령을 생략할 경우
                     * Manual 조명이나 이전 잔류 조명이 꺼지지 않을 수 있다.
                     *
                     * 개선:
                     * 옵션이 ON이면 내부 Flag와 관계없이 OFF 명령을 수행한다.
                     */
                    if (bUseOption || mblnAutoLightOnAlignCamera)
                        return SetAutoLightAlignCamera(false);

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /*
         * 설명:
         * AUTO READY OFF 완료 Flag 초기화.
         *
         * AUTO READY에서 OFF한 뒤 Manual READY로 복귀하면
         * 저장 조명값 기준으로 ON 복귀한다.
         */
        private void ResetAutoReadyLightOffFlag()
        {
            try
            {
                if (mblnAutoReadyLightOffDone)
                {
                    mblnAutoReadyLightOffDone = false;
                    SetAutoLightAlignCamera(true);
                }
            }
            catch
            {
            }
        }

        #endregion

        private bool ConvertBitToBoolData(object data)
        {
            if (data == null)
                return false;

            switch (data.ToString())
            {
                case "0": return false;
                case "1": return true;
                default: return false;
            }
        }

        private void CheckOnlyJudge()
        {
            if (!CheckAlarm())
                return;

            double[] AlignMarkScoreData = new double[CVar.ALIGN_CAMERA_COUNT];
            double[] TargetMarkScoreData = new double[CVar.ALIGN_CAMERA_COUNT];

            pMain.cAlignCore.CurAlignRetry = 0;

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_ABLE, "10000");

            if (!CheckInterfaceIO(M_ID.SEND_B_VISION_AUTO_ALN_ABLE_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_AUTO_ALN_ABLE_RO.ToString() + " IO Check"))
                return;

            if (!CheckInterfaceIO(M_ID.RECV_B_STG_ALN_START, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.RECV_B_STG_ALN_START.ToString() + " IO Check"))
                return;

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_START, "10000");

            if (!CheckInterfaceIO(M_ID.SEND_B_VISION_AUTO_ALN_START_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_AUTO_ALN_START_RO.ToString() + " IO Check"))
                return;

            for (int iteach = 0; iteach < CVar.ALIGN_CAMERA_COUNT; iteach++)
            {
                pMain.fAlign.Camera[iteach].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.TEACHING;
            }

            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.MEASURE;

            do
            {
                if (!CheckAlarm())
                    return;

                Thread.Sleep(10);

            } while (!(CVar.ProcessVariable.EQ_ALNCTRL == CEnum.eALNCTRL.READY));

            AlignMarkScoreData = new double[CVar.ALIGN_CAMERA_COUNT];
            AlignMarkScoreData[0] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;
            AlignMarkScoreData[1] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;
            AlignMarkScoreData[2] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;
            AlignMarkScoreData[3] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;

            TargetMarkScoreData = new double[CVar.ALIGN_CAMERA_COUNT];
            TargetMarkScoreData[0] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;
            TargetMarkScoreData[1] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;
            TargetMarkScoreData[2] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;
            TargetMarkScoreData[3] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;

            if ((double)pMain.fAlign.numCam1GlassAlignScore.Value > AlignMarkScoreData[0] ||
                (double)pMain.fAlign.numCam2GlassAlignScore.Value > AlignMarkScoreData[1] ||
                (double)pMain.fAlign.numCam3GlassAlignScore.Value > AlignMarkScoreData[2] ||
                (double)pMain.fAlign.numCam4GlassAlignScore.Value > AlignMarkScoreData[3])
            {
                pMain.pProc.OccurAlarm(CEnum.eALARMNUM.MARK_TEACH_ERR);
                return;
            }

            switch (pMain.fAlign.Judge)
            {
                case CEnum.eJUDGE.NG:
                    if (!CheckAlarm())
                        return;

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG, "1");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK, "0");

                    CheckStagePositionSet();

                    Thread.Sleep(CVar.STAGE_MOVE_CMD_DELAY);

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "1");

                    if (!CheckMoveDone())
                        return;

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");

                    mstrLogMsg = String.Format("Stage Move Done");

                    Thread.Sleep(pMain.cAlignCore.AlignMovingDelay);

                    pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                    CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.AUTO_NORMAL_ALIGN;
                    break;

                case CEnum.eJUDGE.OK:
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK, "1");

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE, "10000");

                    if (!CheckInterfaceIO(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE_RO.ToString() + " IO Check"))
                        return;

                    if (!CheckInterfaceIO(M_ID.RECV_B_STG_ALN_COMPLETE, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.RECV_B_STG_ALN_COMPLETE.ToString() + " IO Check"))
                        return;

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_ABLE, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_START, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE, "0");

                    if (false == SetAutoLightForProcess(false))
                    {
                        OccurAlarm(CEnum.eALARMNUM.INTERFACE_TIMEOUT);
                        return;
                    }

                    CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                    break;
            }

            CVar.ProcessVariable.EQ_ALARM_NO = CEnum.eALARMNUM.NO_ALARM;
            mdblStepTime = cTimer.GetTimeNow() - mlngTimeStart;
            pMain.cResult.SaveLogData(CEnum.eCAMMODE.ALIGN);
        }

        private void CheckStagePositionSet()
        {
            List<double> resData = pMain.cAlignCore.IncToAbsMove(pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData);

            if (resData.Count == 0)
            {
                OccurAlarm(CEnum.eALARMNUM.MARK_TEACH_ERR);
                return;
            }

            if (Math.Abs(pMain.cAlignCore.StageMoveLimitX1) < Math.Abs(resData[0]) ||
                Math.Abs(pMain.cAlignCore.StageMoveLimitX2) < Math.Abs(resData[1]) ||
                Math.Abs(pMain.cAlignCore.StageMoveLimitY1) < Math.Abs(resData[2]) ||
                Math.Abs(pMain.cAlignCore.StageMoveLimitY2) < Math.Abs(resData[3]))
            {
                OccurAlarm(CEnum.eALARMNUM.STAGE_MOVE_LIMIT_ERR);
                return;
            }
            else
            {
                List<double> xytErr = pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData;

                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_X, (xytErr[0] * 1000 * 10000).ToString("f4"));
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_Y, (xytErr[1] * 1000 * 10000).ToString("f4"));
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_T, (xytErr[2] * 180 / Math.PI * 1000 * 10000).ToString("f4"));

                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_POS, (resData[0] * 1000).ToString("f4"));
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_POS, (resData[1] * 1000).ToString("f4"));
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_POS, (resData[2] * 1000).ToString("f4"));
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_POS, (resData[3] * 1000).ToString("f4"));
                pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");
            }
        }

        private void ManualStagePositionSet(List<double> data, CEnum.eMANUALMODE mode)
        {
            List<double> resdata = new List<double>();

            switch (mode)
            {
                case CEnum.eMANUALMODE.ALIGN_MOVE:
                    resdata = data;
                    break;

                case CEnum.eMANUALMODE.ONLY_XYT_MOVE:
                    resdata = data;
                    break;

                case CEnum.eMANUALMODE.ORIGIN_MOVE:
                    resdata = data;
                    break;
            }

            if (data.Count == 0)
            {
                OccurAlarm(CEnum.eALARMNUM.MARK_TEACH_ERR);
                return;
            }

            if (Math.Abs(pMain.cAlignCore.StageMoveLimitX1) < Math.Abs(resdata[0]) ||
                Math.Abs(pMain.cAlignCore.StageMoveLimitX2) < Math.Abs(resdata[1]) ||
                Math.Abs(pMain.cAlignCore.StageMoveLimitY1) < Math.Abs(resdata[2]) ||
                Math.Abs(pMain.cAlignCore.StageMoveLimitY2) < Math.Abs(resdata[3]))
            {
                OccurAlarm(CEnum.eALARMNUM.STAGE_MOVE_LIMIT_ERR);
                return;
            }
            else
            {
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_POS, ((resdata[0] + CVar.VirtualOriginX1) * 1000).ToString());
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_POS, ((resdata[1] + CVar.VirtualOriginX2) * 1000).ToString());
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_POS, ((resdata[2] + CVar.VirtualOriginY1) * 1000).ToString());
                pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_POS, ((resdata[3] + CVar.VirtualOriginY2) * 1000).ToString());

                pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");
            }
        }

        private bool CheckAllMotorMoveDone()
        {
            Thread.Sleep(150);

            bool res = false;

            try
            {
                if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_ALL_BUSY, CEnum.DATATYPE.INT, 0).ToString() == "0" &&
                    pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_POS_DONE, CEnum.DATATYPE.INT, 0).ToString() == "1")
                    res = true;
            }
            catch
            {
                return res = false;
            }

            return res;
        }

        private void AutoAlign()
        {
            if (!CheckAlarm())
                return;

            int SetRetryCount;
            int[] AlignMarkScoreData = new int[CVar.ALIGN_CAMERA_COUNT];
            int[] TargetMarkScoreData = new int[CVar.ALIGN_CAMERA_COUNT];

            mlngTimeStart = cTimer.GetTimeNow();

            if (!CheckInterfaceIO(M_ID.RECV_B_STG_ALN_ABLE, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.RECV_B_STG_ALN_ABLE.ToString() + " IO Check"))
                return;

            if (!CheckInterfaceIO(M_ID.RECV_B_STG_ALN_START, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.RECV_B_STG_ALN_START.ToString() + " IO Check"))
                return;

            if (!CheckInterfaceIO(M_ID.SEND_B_VISION_AUTO_ALN_ABLE_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_AUTO_ALN_ABLE_RO.ToString() + " IO Check"))
                return;

            if (!CheckInterfaceIO(M_ID.SEND_B_VISION_AUTO_ALN_START_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_AUTO_ALN_START_RO.ToString() + " IO Check"))
                return;

            for (int iteach = 0; iteach < CVar.ALIGN_CAMERA_COUNT; iteach++)
            {
                pMain.fAlign.Camera[iteach].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.TEACHING;
            }

            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.MEASURE;

            do
            {
                if (!CheckAlarm())
                    return;

                Thread.Sleep(10);

            } while (!(CVar.ProcessVariable.EQ_ALNCTRL == CEnum.eALNCTRL.READY));

            AlignMarkScoreData = new int[CVar.ALIGN_CAMERA_COUNT];
            AlignMarkScoreData[0] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;
            AlignMarkScoreData[1] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;
            AlignMarkScoreData[2] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;
            AlignMarkScoreData[3] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Score;

            TargetMarkScoreData = new int[CVar.ALIGN_CAMERA_COUNT];
            TargetMarkScoreData[0] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;
            TargetMarkScoreData[1] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;
            TargetMarkScoreData[2] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;
            TargetMarkScoreData[3] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Score;

            if ((int)pMain.fAlign.numCam1GlassAlignScore.Value > AlignMarkScoreData[0] ||
                (int)pMain.fAlign.numCam2GlassAlignScore.Value > AlignMarkScoreData[1] ||
                (int)pMain.fAlign.numCam3GlassAlignScore.Value > AlignMarkScoreData[2] ||
                (int)pMain.fAlign.numCam4GlassAlignScore.Value > AlignMarkScoreData[3])
            {
                pMain.pProc.OccurAlarm(CEnum.eALARMNUM.MARK_TEACH_ERR);
                return;
            }

            SetRetryCount = pMain.cAlignCore.SpecAlignRetry;
            pMain.cAlignCore.CurAlignRetry++;

            switch (pMain.fAlign.Judge)
            {
                case CEnum.eJUDGE.NG:
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG, "1");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK, "0");

                    if (SetRetryCount < pMain.cAlignCore.CurAlignRetry)
                    {
                        OccurAlarm(CEnum.eALARMNUM.NORMAL_ALIGN_RETRY_ERR);

                        for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                        {
                            pMain.fAlign.Camera[i].SaveErrorImage();
                        }

                        pMain.cResult.SaveLogData(CEnum.eCAMMODE.ALIGN);
                        return;
                    }
                    else
                    {
                        if (!CheckAlarm())
                            return;

                        CheckStagePositionSet();

                        Thread.Sleep(CVar.STAGE_MOVE_CMD_DELAY);

                        pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "1");

                        if (!CheckMoveDone())
                            return;

                        pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");

                        mstrLogMsg = String.Format("Stage Move Done");

                        Thread.Sleep(pMain.cAlignCore.AlignMovingDelay);

                        pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                        CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                        CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.AUTO_NORMAL_ALIGN;
                    }
                    break;

                case CEnum.eJUDGE.OK:
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK, "1");

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE, "10000");

                    if (!CheckInterfaceIO(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE_RO.ToString() + " IO Check"))
                        return;

                    if (!CheckInterfaceIO(M_ID.RECV_B_STG_ALN_COMPLETE, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.RECV_B_STG_ALN_COMPLETE.ToString() + " IO Check"))
                        return;

                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_ABLE, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_START, "0");
                    pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE, "0");

                    if (false == SetAutoLightForProcess(false))
                    {
                        OccurAlarm(CEnum.eALARMNUM.INTERFACE_TIMEOUT);
                        return;
                    }

                    CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;
                    break;
            }

            CVar.ProcessVariable.EQ_ALARM_NO = CEnum.eALARMNUM.NO_ALARM;
            mdblStepTime = cTimer.GetTimeNow() - mlngTimeStart;
            pMain.cResult.SaveLogData(CEnum.eCAMMODE.ALIGN);
        }

        private void ManualStageMove(CEnum.eMANUALMODE mode)
        {
            AutoLightManualOn("MANUAL STAGE MOVE START");

            if (!CheckAlarm())
                return;

            switch (mode)
            {
                case CEnum.eMANUALMODE.ONLY_XYT_MOVE:
                    double[] xyt = new double[3]
                    {
                        (double)(pMain.fAlign.numPosMoveX.Value / 1000),
                        (double)(pMain.fAlign.numPosMoveY.Value / 1000),
                        (double)(pMain.fAlign.numPosMoveT.Value / 1000)
                    };

                    List<double> xytData = new List<double>();

                    if (xyt[0] == 0 && xyt[1] == 0 && xyt[2] == 0)
                    {
                        xytData.Add(0.0);
                        xytData.Add(0.0);
                        xytData.Add(0.0);
                        xytData.Add(0.0);
                        ManualStagePositionSet(xytData, CEnum.eMANUALMODE.ONLY_XYT_MOVE);
                    }
                    else
                    {
                        xytData = pMain.cAlignCore.GetInverseStageData(xyt);
                        ManualStagePositionSet(xytData, CEnum.eMANUALMODE.ONLY_XYT_MOVE);
                    }
                    break;

                case CEnum.eMANUALMODE.ALIGN_MOVE:
                    CheckStagePositionSet();
                    break;

                case CEnum.eMANUALMODE.ORIGIN_MOVE:
                    List<double> moveData = new List<double>();
                    moveData.Add(0.0);
                    moveData.Add(0.0);
                    moveData.Add(0.0);
                    moveData.Add(0.0);
                    ManualStagePositionSet(moveData, CEnum.eMANUALMODE.ORIGIN_MOVE);
                    break;
            }

            Thread.Sleep(CVar.STAGE_MOVE_CMD_DELAY);

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "1");

            if (!CheckMoveDone())
                return;

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");

            mstrLogMsg = String.Format("Stage Move Done");

            Thread.Sleep(pMain.cAlignCore.AlignMovingDelay);

            pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

            pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);

            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;

            AutoLightManualOn("MANUAL STAGE MOVE COMPLETE");
        }

        private bool CheckInterfaceIO(M_ID id, INTERFACE_TYPE type, string msg1, string msg2)
        {
            if (pMain.fMain.fInitSetting.SimMode)
            {
                return true;
            }

            int mintInterfaceCount = 0;
            bool resdata = false;

            do
            {
                if (type == INTERFACE_TYPE.ON || type == INTERFACE_TYPE.OFF)
                {
                    if (CSafety.AlarmDetect || CVar.ProcessVariable.EQ_ALNCTRL == CEnum.eALNCTRL.ALARM)
                    {
                        SetAutoLightForProcess(false);

                        pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
                        pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
                        pMain.fAlign.DelCheckedChange(pMain.fTop.cbRunMode, false, Color.Gainsboro);
                        pMain.fTop.DelCButtonEnableChange(pMain.fTop.btnPlcAlarmReset, true);
                        pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);

                        CSafety.ProcessAbortAlarmDetect = false;

                        mstrLogMsg = String.Format("Alarm Detection");
                        pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                        CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                        CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;

                        InterfaceIOClear();

                        return false;
                    }
                }

                if (CVar.INTERFACE_TIME_OUT < mintInterfaceCount)
                {
                    OccurAlarm(CEnum.eALARMNUM.INTERFACE_TIMEOUT);
                    return false;
                }

                switch (type)
                {
                    case INTERFACE_TYPE.ON:
                        if (pMain.cMelec.GetData(id, CEnum.DATATYPE.INT, 0).ToString() == "1")
                            resdata = true;
                        break;

                    case INTERFACE_TYPE.OFF:
                        if (pMain.cMelec.GetData(id, CEnum.DATATYPE.INT, 0).ToString() == "0")
                            resdata = true;
                        break;

                    case INTERFACE_TYPE.PASS_ON:
                        if (pMain.cMelec.GetData(id, CEnum.DATATYPE.INT, 0).ToString() == "1")
                            resdata = true;
                        break;

                    case INTERFACE_TYPE.PASS_OFF:
                        if (pMain.cMelec.GetData(id, CEnum.DATATYPE.INT, 0).ToString() == "0")
                            resdata = true;
                        break;
                }

                mintInterfaceCount++;

                Thread.Sleep(100);

            } while (!resdata);

            return true;
        }

        private bool CheckMoveDone()
        {
            if (pMain.fMain.fInitSetting.SimMode)
                return true;

            int mintMoveDoneCount = 0;

            do
            {
                if (CSafety.AlarmDetect || CVar.ProcessVariable.EQ_ALNCTRL == CEnum.eALNCTRL.ALARM)
                {
                    SetAutoLightForProcess(false);

                    pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
                    pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
                    pMain.fAlign.DelCheckedChange(pMain.fTop.cbRunMode, false, Color.Gainsboro);
                    pMain.fTop.DelCButtonEnableChange(pMain.fTop.btnPlcAlarmReset, true);
                    pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);

                    CSafety.ProcessAbortAlarmDetect = false;

                    mstrLogMsg = String.Format("Alarm Detection");
                    pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                    CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;

                    InterfaceIOClear();

                    return false;
                }

                if (CVar.MOVE_TIME_OUT < mintMoveDoneCount)
                {
                    SetAutoLightForProcess(false);

                    pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
                    pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
                    pMain.fAlign.DelCheckedChange(pMain.fTop.cbRunMode, false, Color.Gainsboro);
                    pMain.fTop.DelCButtonEnableChange(pMain.fTop.btnPlcAlarmReset, true);
                    pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);

                    mstrLogMsg = String.Format("Stage Move Timeout");
                    pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.CalibrationLog);

                    CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                    CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;

                    InterfaceIOClear();

                    return false;
                }

                mintMoveDoneCount++;

            } while (!CheckAllMotorMoveDone());

            return true;
        }

        private bool CheckAlarm()
        {
            if (CSafety.AlarmDetect || CVar.ProcessVariable.EQ_ALNCTRL == CEnum.eALNCTRL.ALARM)
            {
                SetAutoLightForProcess(false);

                mstrLogMsg = String.Format("Alarm Detection");
                pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
                pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
                pMain.fAlign.DelCheckedChange(pMain.fTop.cbRunMode, false, Color.Gainsboro);
                pMain.fTop.DelCButtonEnableChange(pMain.fTop.btnPlcAlarmReset, true);
                pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);

                CSafety.ProcessAbortAlarmDetect = false;

                CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
                CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;

                InterfaceIOClear();

                return false;
            }

            return true;
        }

        public void OccurAlarm(CEnum.eALARMNUM no)
        {
            SetAutoLightForProcess(false);

            pMain.fAlign.Judge = CEnum.eJUDGE.NG;
            CVar.ProcessVariable.EQ_ALARM_NO = no;

            mdblStepTime = cTimer.GetTimeNow() - mlngTimeStart;

            if (CVar.ProcessVariable.EQ_PROCCTRL == CEnum.ePROCCTRL.AUTO_REVIEW)
                pMain.cResult.SaveLogData(CEnum.eCAMMODE.REVIEW);
            else
                pMain.cResult.SaveLogData(CEnum.eCAMMODE.ALIGN);

            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALARM_NO, ((int)no).ToString());
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALARM, "1");

            InterfaceIOClear();

            pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);
            pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
            pMain.fAlign.DelCheckedChange(pMain.fTop.cbRunMode, false, Color.Gainsboro);
            pMain.fTop.DelCButtonEnableChange(pMain.fTop.btnPlcAlarmReset, true);
            pMain.fAlign.DelCTabControlEnableChange(pMain.fAlign.tabControl, true);

            CSafety.ProcessAbortAlarmDetect = false;

            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
            CVar.ProcessVariable.EQ_PROCCTRL = CEnum.ePROCCTRL.READY;

            if (!CheckInterfaceIO(M_ID.SEND_B_VISION_ALARM_RO, INTERFACE_TYPE.ON, "Interface Time Out Error", M_ID.SEND_B_VISION_ALARM_RO.ToString() + " IO Check"))
                return;
        }

        private void InterfaceIOClear()
        {
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_ABLE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_START, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG, "1");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_MOVE_COMPLETE_CHK, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_ABLE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_START, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_COMPLETE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_SPEC_OK, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_SPEC_NG, "1");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_MOVE_START, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_SEQ_ALL_COMPLETE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_ORG_MOVE_COMPLETE, "0");

            pMain.cAlignCore.CurAlignRetry = 0;
        }

        public void PIOReset()
        {
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_ABLE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_START, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG, "1");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_MOVE_COMPLETE_CHK, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_ABLE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_START, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_COMPLETE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_SPEC_OK, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_SPEC_NG, "1");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_MOVE_START, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_REVIEW_SEQ_ALL_COMPLETE, "0");
            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_ORG_MOVE_COMPLETE, "0");

            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALARM, "0");
            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALARM_NO, "0");

            pMain.cAlignCore.CurAlignRetry = 0;

            if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.AUTO &&
                CVar.ProcessVariable.EQ_PROCCTRL == CEnum.ePROCCTRL.READY)
            {
                EnsureAutoLightOffBeforeRequest();
            }
            else if (CVar.ProcessVariable.EQ_STATUS == CEnum.eEQSTATUS.MANUAL)
            {
                ResetAutoReadyLightOffFlag();
            }
            else
            {
                ApplyAutoLightCurrentMode("PIO RESET");
            }
        }

        public double SeqProcessTime { get { return mdblSeqProcessTime; } set { mdblSeqProcessTime = value; } }
        public long TimeStart { get { return mlngTimeStart; } set { mlngTimeStart = value; } }
    }
}