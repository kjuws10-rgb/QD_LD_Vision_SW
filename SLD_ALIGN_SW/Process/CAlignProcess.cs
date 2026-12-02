using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Obj_Thread;
using Obj_Global;
using Obj_Log;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public class CAlignProcess : CtrlThread
    {
        private MainControl pMain;

        private string mstrLogMsg = "";                 // Log Data 
        private int mintCompleteWaitCount = 0;          // Complete 되기까지의 WaitCount 변수

        /*
         * 설명 : 생성자
         * 변수 : mc      - [in] main control
         * 출력 : None
         */
        public CAlignProcess(MainControl mc)
        {
            pMain = mc;
            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;
        }

        /*
         * 설명 : Align Thread Run
         * 변수 : None
         * 출력 : None
         */
        public override void Run()
        {
            //Align 제어 명령
            switch (CVar.ProcessVariable.EQ_ALNCTRL)
            { 
                //Ready 
                case CEnum.eALNCTRL.READY:
                    //Align Camera (1~4) Complete Flag 초기화
                    pMain.fAlign.Camera[CVar.CAM1].ACamera.CompleteFlag = false;
                    pMain.fAlign.Camera[CVar.CAM2].ACamera.CompleteFlag = false;
                    pMain.fAlign.Camera[CVar.CAM3].ACamera.CompleteFlag = false;
					pMain.fAlign.Camera[CVar.CAM4].ACamera.CompleteFlag = false;

                    break;

                //Measure 상태일 경우
                case CEnum.eALNCTRL.MEASURE:
                    //Align Camera (1~4) Complete Flag 확인
                    if (pMain.fAlign.Camera[CVar.CAM1].ACamera.CompleteFlag &&
					 	pMain.fAlign.Camera[CVar.CAM2].ACamera.CompleteFlag &&
						pMain.fAlign.Camera[CVar.CAM3].ACamera.CompleteFlag &&
						pMain.fAlign.Camera[CVar.CAM4].ACamera.CompleteFlag)
                    {
                        //Align Process 상태 변경
                        CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.CALCULRATION;

                        pMain.fAlign.Camera[CVar.CAM1].ACamera.CompleteFlag = false;
                        pMain.fAlign.Camera[CVar.CAM2].ACamera.CompleteFlag = false;
						pMain.fAlign.Camera[CVar.CAM3].ACamera.CompleteFlag = false;
						pMain.fAlign.Camera[CVar.CAM4].ACamera.CompleteFlag = false;
                        mintCompleteWaitCount = 0;
                    }
                    else
                    {
                        if (mintCompleteWaitCount > 100)
                        {
                            pMain.fAlign.Camera[CVar.CAM1].ACamera.CompleteFlag = false;
                            pMain.fAlign.Camera[CVar.CAM2].ACamera.CompleteFlag = false;
							pMain.fAlign.Camera[CVar.CAM3].ACamera.CompleteFlag = false;
							pMain.fAlign.Camera[CVar.CAM4].ACamera.CompleteFlag = false;
                            mintCompleteWaitCount = 0;
                            CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.ALARM;
                            break;
                        }
                        mintCompleteWaitCount++;
                    }

                    break;

                //Calculration 상태일 경우
                case CEnum.eALNCTRL.CALCULRATION:
                    //Align 계산
                    AlignErrorCalculation();
                    //LogData 결과 저장
                    pMain.cResult.SaveLogData(CEnum.eCAMMODE.ALIGN);
                    //Align Process 상태 변경
                    CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.READY;

                    break;
            }
        }

        /* 
         * 설명 : Align Error 계산
         * 변수 : ctrl    - [in] Control Mode (Align / Default)
         * 출력 : NULL
        */
        private void AlignErrorCalculation()
        {
            int iMarkOkCount = 0;                           // 찾은 Mark의 개수
            string targetpos = "";                          // 타겟포지션
            string imagepos = "";                           // 좌표값(Image Position)
            string camindex = "";                           // Camera Index
            string goalindex = "";                          // Goal Index
            string strTemp1 = "", strTemp2 = "", strTemp3 = "", strTemp4 = "";      //Temp string

            //Log 설정
            mstrLogMsg = "Align Calcuation";
            pMain.fAlign.DelLogSet(mstrLogMsg, Obj_Log.LOG_TXT.AlignMonitorLog);
            
            // 각 카메라에서 실제 찾아야할 마크 개수를 모두 찾은 경우만 MarkFindFlag가 True로 됨
            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                if (pMain.fAlign.Camera[i].ACamera.MarkFindFlag)
                {
                    iMarkOkCount++;
                }
            }

            // 마크가 하나도 인식안될 경우 NG --> Align 중지 (찾은 Mark가 1개 이상이여야 함)
            if (iMarkOkCount == 0 || iMarkOkCount < 0)
            {
                pMain.fAlign.Judge = CEnum.eJUDGE.NG;
                pMain.fAlign.DelLabelChange(pMain.fAlign.lbJudgeResult, "NG", Color.BurlyWood);
                return;
            }

            // 마크를 찾았을 경우 (찾은 Mark가 1개 이상일 경우)
            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                if (pMain.fAlign.Camera[i].ACamera.MarkFindFlag)
                {
                    // 타겟포지션
                    strTemp1 = String.Format("{0} {1}",
                                                pMain.fAlign.Camera[i].ACamera.MatchResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Col.ToString("f3"),
                                                pMain.fAlign.Camera[i].ACamera.MatchResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Row.ToString("f3")
                                             );
                    targetpos += strTemp1 + " ";

                    strTemp2 = String.Format("{0} {1}",
                                                pMain.fAlign.Camera[i].ACamera.MatchResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Col.ToString("f3"),
                                                pMain.fAlign.Camera[i].ACamera.MatchResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK].Row.ToString("f3")
                                             );
                    imagepos += strTemp2 + " ";

                    // Camera Index
                    strTemp3 = String.Format("{0}", i);
                    camindex += strTemp3 + " ";

                    // Goal Index
                    strTemp4 = String.Format("{0}", 0);
                    goalindex += strTemp4 + " ";
                }
            }
            pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].TargetPos           = targetpos;
            pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].CurrentImageData    = imagepos;
            pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCamIndex       = camindex;
            pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignTargetIndex    = goalindex;

            //Log 설정
            mstrLogMsg = "Target Position : " + targetpos;
            pMain.fAlign.DelLogSet(mstrLogMsg, Obj_Log.LOG_TXT.AlignMonitorLog);

            char sp = ' ';
            string[] strTarget = imagepos.Split(sp);
            bool bErrCheck = false;
            for (int i = 0; i < strTarget.Length - 1; i++)
            {
                if (strTarget[i] == "-9999.9000")
                {
                    bErrCheck = true;
                    break;
                }
            }

            //Image Position 에 Error가 있을 경우 
            if (bErrCheck)
            {
                pMain.fAlign.Judge = CEnum.eJUDGE.NG;
                pMain.fAlign.DelLabelChange(pMain.fAlign.lbJudgeResult, "NG", Color.BurlyWood);

                //데이터 (0 or -9999.9) 설정
                List<double> data = new List<double>();
                data.Add(0.0);
                data.Add(0.0);
                data.Add(0.0);
                data.Add(0.0);
                pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData = data;

                data = new List<double>();
                data.Add(-9999.9);
                data.Add(-9999.9);
                data.Add(-9999.9);
                pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData = data;

                return;
            }

            // Align 계산
            pMain.cAlignCore.Align(iMarkOkCount);

            // 계산된 결과로 스테이지 이동
            try
            {
                // 스테이지 이동량 Log
                mstrLogMsg = "Align Stage Moving Position";
                pMain.fAlign.DelLogSet(mstrLogMsg, Obj_Log.LOG_TXT.AlignMonitorLog);

                List<double> resData = pMain.cAlignCore.IncToAbsMove(pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData);
                mstrLogMsg = String.Format("X1={0}  X2 = {1}  Y1 = {2}  Y2 = {3} [mm]",
                                            resData[0].ToString("f4"),
                                            resData[1].ToString("f4"),
                                            resData[2].ToString("f4"),
                                            resData[3].ToString("f4")
                                            );
                pMain.fAlign.DelLogSet(mstrLogMsg, Obj_Log.LOG_TXT.AlignMonitorLog);

                // x, y, t 에러량 Log
                mstrLogMsg = "X Y T Align Error";
                pMain.fAlign.DelLogSet(mstrLogMsg, Obj_Log.LOG_TXT.AlignMonitorLog);
                mstrLogMsg = String.Format("Err X={0}[um], Err Y={1}[um] Err Th={2}[mdeg]",
                                            (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[0] * 1000).ToString("f4"),
                                            (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[1] * 1000).ToString("f4"),
                                            (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[2] * 180 / Math.PI * 1000).ToString("f4")
                                           );
                pMain.fAlign.DelLogSet(mstrLogMsg, Obj_Log.LOG_TXT.AlignMonitorLog);

                // X, Y, T 각각 개별로 판정 확인
                if (
                    Math.Abs(pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[0]) < pMain.cAlignCore.AlignXYAccuracy / 1000 &&
                    Math.Abs(pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[1]) < pMain.cAlignCore.AlignXYAccuracy / 1000 &&
                    Math.Abs(pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[2] * 180 / Math.PI) < pMain.cAlignCore.AlignThAccuracy / 1000 && 
                    ErrorDataSum(pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData) != 0 &&
                    iMarkOkCount == CVar.ALIGN_CAMERA_COUNT
                    )
                {
                    pMain.fAlign.Judge = CEnum.eJUDGE.OK;
                    pMain.fAlign.DelLabelChange(pMain.fAlign.lbJudgeResult, "OK", Color.SpringGreen);
                }
                else
                {
                    pMain.fAlign.Judge = CEnum.eJUDGE.NG;
                    pMain.fAlign.DelLabelChange(pMain.fAlign.lbJudgeResult, "NG", Color.BurlyWood);
                }
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            catch
            {
                List<double> data = new List<double>();
                data.Add(0.0);
                data.Add(0.0);
                data.Add(0.0);
                data.Add(0.0);
                pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData = data;

                data = new List<double>();
                data.Add(-9999.9);
                data.Add(-9999.9);
                data.Add(-9999.9);
                pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData = data;

                //fAlarm.pfAlarm.SaveAlarm("Align Calculation Error", "Check your align mark", "", ALARM_TYPE.WARNING);

                //Align 결과 NG 
                pMain.fAlign.Judge = CEnum.eJUDGE.NG;
                pMain.fAlign.DelLabelChange(pMain.fAlign.lbJudgeResult, "NG", Color.BurlyWood);
                return;
            }            
        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public double ErrorDataSum(List<double> data)
        {
            double res = data[0] + data[1] + data[2];
            return res;
        }
    }
}
