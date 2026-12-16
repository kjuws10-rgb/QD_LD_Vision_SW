using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Obj_Global;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public class CResult
    {
        private string mstrDateTime;
        private const double SAMSUNG_VALUE = 10000;

        public MainControl pMain;

        public CResult(MainControl mc)
        {
            pMain = mc;
        }

        /* 
         * 설명 : Log Data 작성
         * 변수 : mode    - [in] Log 설정 Mode
         * 출력 : NULL
        */
        public void SaveLogData(CEnum.eCAMMODE mode)
        {
            string strDirectoryName;        // 디렉토리 이름
            string strFileName;	            // 로그 파일 이름
            string strSaveData;	            // 쓰기 데이터
            string strIndexTitle;		    // 타이틀

            switch (mode)
            {
                case CEnum.eCAMMODE.ALIGN:
                    mstrDateTime = DateTime.Today.Year.ToString("d4") + DateTime.Today.Month.ToString("d2") + DateTime.Today.Day.ToString("d2");
                    strDirectoryName = CVar.PathVariable.AlignLogRootPath + "DataLog\\";
                    strFileName = strDirectoryName + "[" + mstrDateTime + "]" + "AlignDataResult" + ".csv";

                    // 디렉토리 없을 시 폴더생성
                    if (!Directory.Exists(strDirectoryName))
                    {
                        Directory.CreateDirectory(strDirectoryName);
                    }

                    // LOG파일이 존재하는지 확인 없다면 제목을 붙이다.
                    if (File.Exists(strFileName) != true)
                    {
                        // Log 타이틀 작성
                        strIndexTitle = MakeTitle(CEnum.eCAMMODE.ALIGN);

                        try
                        {
                            StreamWriter swTitle = new StreamWriter(strFileName, true, Encoding.GetEncoding("Windows-1252"));
                            swTitle.WriteLine(strIndexTitle);
                            swTitle.Close();
                            swTitle = null;
                        }
                        catch (Exception eOpenFile)
                        {
                            //fAlarm.pfAlarm.SaveAlarm("Data Result Error", "Log file can not be opened.", eOpenFile.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                            return;
                        }
                    }

                    // 데이터 쓰기
                    strSaveData = MakeLogData(CEnum.eCAMMODE.ALIGN);

                    try
                    {
                        // 데이터 csv파일에 붙여넣기
                        StreamWriter swResult = new StreamWriter(strFileName, true, Encoding.GetEncoding("Windows-1252"));
                        swResult.WriteLine(strSaveData);
                        swResult.Close();
                    }
                    catch
                    {

                    }
                    break;

                case CEnum.eCAMMODE.REVIEW:
                    mstrDateTime = DateTime.Today.Year.ToString("d4") + DateTime.Today.Month.ToString("d2") + DateTime.Today.Day.ToString("d2");
                    strDirectoryName = CVar.PathVariable.LogRootPath + "DataLog\\";
                    strFileName = strDirectoryName + "[" + mstrDateTime + "]" + "ReviewDataResult" + ".csv";

                    // 디렉토리 없을 시 폴더생성
                    if (!Directory.Exists(strDirectoryName))
                    {
                        Directory.CreateDirectory(strDirectoryName);
                    }

                    // LOG파일이 존재하는지 확인 없다면 제목을 붙이다.
                    if (File.Exists(strFileName) != true)
                    {
                        strIndexTitle = MakeTitle(CEnum.eCAMMODE.REVIEW);        // 타이틀 작성
                        try
                        {
                            StreamWriter swTitle = new StreamWriter(strFileName, true, Encoding.GetEncoding("Windows-1252"));
                            swTitle.WriteLine(strIndexTitle);
                            swTitle.Close();
                            swTitle = null;
                        }
                        catch (Exception eOpenFile)
                        {
                            //fAlarm.pfAlarm.SaveAlarm("Data Result Error", "Log file can not be opened.", eOpenFile.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                            return;
                        }
                    }

                    // 데이터 쓰기
                    strSaveData = MakeLogData(CEnum.eCAMMODE.REVIEW);

                    try
                    {
                        // 데이터 csv파일에 붙여넣기
                        StreamWriter swResult = new StreamWriter(strFileName, true, Encoding.GetEncoding("Windows-1252"));
                        swResult.WriteLine(strSaveData);
                        swResult.Close();
                    }
                    catch
                    {

                    }
                    break;
            }

        }

        /* 
         * 설명 : Log Title 설정
         * 변수 : mode    - [in] Log 설정 Mode
         * 출력 : Log Title 변수
        */
        private string MakeTitle(CEnum.eCAMMODE mode)
        {
            System.Text.StringBuilder strBuff = new System.Text.StringBuilder();
            switch (mode)
            {
                case CEnum.eCAMMODE.ALIGN:
                    // 시스템
                    strBuff.Append("DateTime" + ",");                   // 날짜
                    strBuff.Append("SystemMode" + ",");                 // 시스템 모드
                    strBuff.Append("GlassID" + ",");            	    // GLASS ID

                    // 계측 요구 데이터
                    strBuff.Append("AlignMode" + ",");                  // Align모드  : Auto or Manual
                    strBuff.Append("AlignStep" + ",");                  // AlignStep  : 1-->Goal Calibration, 2-->Pre-Align, 3-->Contact-Align
                    strBuff.Append("AlignSpecXY[um]" + ",");            // Align사양 XY
                    strBuff.Append("AlignSpecTh[mdeg]" + ",");          // Align사양 Th
                    strBuff.Append("Judge" + ",");                      // 합격 판정 여부
                    strBuff.Append("FinalErr_X[um]" + ",");             // 최종 오차 Error X
                    strBuff.Append("FinalErr_Y[um]" + ",");             // 최종 오차 Error Y
                    strBuff.Append("FinalErr_T[mDeg]" + ",");           // 최종 오차 Error Theta
                    strBuff.Append("Retry" + ",");	                    // 재시도 횟수
                    strBuff.Append("ProcessTime[ms]" + ",");            // 프로세스 처리 시간(ms)

                    // 스테이지 정보
                    strBuff.Append("Motor" + "X1[um]" + ","); 	        // 모터 X1현재 값(로그)
                    strBuff.Append("Motor" + "X2[um]" + ",");	        // 모터 X2현재 값(로그)
                    strBuff.Append("Motor" + "Y1[um]" + ",");	        // 모터 Y1현재 값(로그)
                    strBuff.Append("Motor" + "Y2[um]" + ",");           // 모터 Y2현재 값(로그)

                    strBuff.Append("Motor" + "X1Move[um]" + ",");	    // 모터 이동 지시량 Δ X1
                    strBuff.Append("Motor" + "X2Move[um]" + ",");	    // 모터 이동 지시량 Δ X2
                    strBuff.Append("Motor" + "Y1Move[um]" + ",");	    // 모터 이동 지시량 Δ Y1
                    strBuff.Append("Motor" + "Y2Move[um]" + ",");       // 모터 이동 지시량 Δ Y2
                    strBuff.Append("AlarmNo" + ",");                    // 알람 번호

                    // 카메라1 
                    strBuff.Append("Cam1MatchType" + ",");	            // 검사 방식 (NCC or SHAPE)
                    strBuff.Append("Cam1GoalRow[pixel]" + ",");	        // 카메라1 Gaol 행
                    strBuff.Append("Cam1GoalCol[pixel]" + ",");    	    // 카메라1 Gaol열
                    strBuff.Append("Cam1GoalRow[um]" + ",");	        // 카메라1 Gaol 행
                    strBuff.Append("Cam1GoalCol[um]" + ",");	        // 카메라1 Gaol열
                    strBuff.Append("Cam1GoalScale" + ",");	            // 카메라1 Gaol 스케일
                    strBuff.Append("Cam1GoalScore" + ",");	            // 카메라1 Gaol 스코어
                    strBuff.Append("Cam1GlassRow[pixel]" + ",");	    // 카메라1 GLASS 행
                    strBuff.Append("Cam1GlassCol[pixel]" + ",");	    // 카메라1 GLASS열
                    strBuff.Append("Cam1GlassRow[um]" + ",");	        // 카메라1 GLASS 행
                    strBuff.Append("Cam1GlassCol[um]" + ",");	        // 카메라1 GLASS열
                    strBuff.Append("Cam1GlassScale" + ",");	            // 카메라1 GLASS 스케일
                    strBuff.Append("Cam1GlassScore" + ",");             // 카메라1 GLASS 스코어
                    strBuff.Append("Cam1SaveImageNo" + ",");	        // 카메라1 이미지 저장 번호
                    strBuff.Append("Cam1TimeMeasure[msec]" + ",");	    // 카메라1 처리시간
                    strBuff.Append("Cam1InTencity" + ",");	            // 카메라1 Intencity

                    // 카메라2
                    strBuff.Append("Cam2MatchType" + ",");	            // 검사 방식 (NCC or SHAPE)
                    strBuff.Append("Cam2GoalRow[pixel]" + ",");	        // 카메라2 Gaol 행
                    strBuff.Append("Cam2GoalCol[pixel]" + ",");    	    // 카메라2 Gaol열
                    strBuff.Append("Cam2GoalRow[um]" + ",");	        // 카메라2 Gaol 행
                    strBuff.Append("Cam2GoalCol[um]" + ",");	        // 카메라2 Gaol열
                    strBuff.Append("Cam2GoalScale" + ",");	            // 카메라2 Gaol 스케일
                    strBuff.Append("Cam2GoalScore" + ",");	            // 카메라2 Gaol 스코어
                    strBuff.Append("Cam2GlassRow[pixel]" + ",");	    // 카메라2 GLASS 행
                    strBuff.Append("Cam2GlassCol[pixel]" + ",");	    // 카메라2 GLASS열
                    strBuff.Append("Cam2GlassRow[um]" + ",");	        // 카메라2 GLASS 행
                    strBuff.Append("Cam2GlassCol[um]" + ",");	        // 카메라2 GLASS열
                    strBuff.Append("Cam2GlassScale" + ",");	            // 카메라2 GLASS 스케일
                    strBuff.Append("Cam2GlassScore" + ",");             // 카메라2 GLASS 스코어
                    strBuff.Append("Cam2SaveImageNo" + ",");	        // 카메라2 이미지 저장 번호
                    strBuff.Append("Cam2TimeMeasure[msec]" + ",");	    // 카메라2 처리시간
                    strBuff.Append("Cam2InTencity" + ",");	            // 카메라2 Intencity

                    // 카메라3
                    strBuff.Append("Cam3MatchType" + ",");	            // 검사 방식 (NCC or SHAPE)
                    strBuff.Append("Cam3GoalRow[pixel]" + ",");	        // 카메라3 Gaol 행
                    strBuff.Append("Cam3GoalCol[pixel]" + ",");    	    // 카메라3 Gaol열
                    strBuff.Append("Cam3GoalRow[um]" + ",");	        // 카메라3 Gaol 행
                    strBuff.Append("Cam3GoalCol[um]" + ",");	        // 카메라3 Gaol열
                    strBuff.Append("Cam3GoalScale" + ",");	            // 카메라3 Gaol 스케일
                    strBuff.Append("Cam3GoalScore" + ",");	            // 카메라3 Gaol 스코어
                    strBuff.Append("Cam3GlassRow[pixel]" + ",");	    // 카메라3 GLASS 행
                    strBuff.Append("Cam3GlassCol[pixel]" + ",");	    // 카메라3 GLASS열
                    strBuff.Append("Cam3GlassRow[um]" + ",");	        // 카메라3 GLASS 행
                    strBuff.Append("Cam3GlassCol[um]" + ",");	        // 카메라3 GLASS열
                    strBuff.Append("Cam3GlassScale" + ",");	            // 카메라3 GLASS 스케일
                    strBuff.Append("Cam3GlassScore" + ",");             // 카메라3 GLASS 스코어
                    strBuff.Append("Cam3SaveImageNo" + ",");	        // 카메라3 이미지 저장 번호
                    strBuff.Append("Cam3TimeMeasure[msec]" + ",");	    // 카메라3 처리시간
                    strBuff.Append("Cam3InTencity" + ",");	            // 카메라3 Intencity

                    // 카메라4
                    strBuff.Append("Cam4MatchType" + ",");	            // 검사 방식 (NCC or SHAPE)
                    strBuff.Append("Cam4GoalRow[pixel]" + ",");	        // 카메라4 Gaol 행
                    strBuff.Append("Cam4GoalCol[pixel]" + ",");    	    // 카메라4 Gaol열
                    strBuff.Append("Cam4GoalRow[um]" + ",");	        // 카메라4 Gaol 행
                    strBuff.Append("Cam4GoalCol[um]" + ",");	        // 카메라4 Gaol열
                    strBuff.Append("Cam4GoalScale" + ",");	            // 카메라4 Gaol 스케일
                    strBuff.Append("Cam4GoalScore" + ",");	            // 카메라4 Gaol 스코어
                    strBuff.Append("Cam4GlassRow[pixel]" + ",");	    // 카메라4 GLASS 행
                    strBuff.Append("Cam4GlassCol[pixel]" + ",");	    // 카메라4 GLASS열
                    strBuff.Append("Cam4GlassRow[um]" + ",");	        // 카메라4 GLASS 행
                    strBuff.Append("Cam4GlassCol[um]" + ",");	        // 카메라4 GLASS열
                    strBuff.Append("Cam4GlassScale" + ",");	            // 카메라4 GLASS 스케일
                    strBuff.Append("Cam4GlassScore" + ",");             // 카메라4 GLASS 스코어
                    strBuff.Append("Cam4SaveImageNo" + ",");	        // 카메라4 이미지 저장 번호
                    strBuff.Append("Cam4TimeMeasure[msec]" + ",");	    // 카메라4 처리시간
                    strBuff.Append("Cam4InTencity" + ",");	            // 카메라4 Intencity

                    break;

                case CEnum.eCAMMODE.REVIEW:
                    // 시스템
                    strBuff.Append("DateTime" + ",");	                // 날짜
                    strBuff.Append("SystemMode" + ",");                 // 시스템 모드

                    // Review 타입
                    strBuff.Append("ReviewType" + ",");                 // 0: Auto Review

                    break;
            }
            return strBuff.ToString();
        }

        /* 
         * 설명 : Log Data 설정
         * 변수 : mode    - [in] Log 설정 Mode
         * 출력 : Log Title 변수
        */
        private string MakeLogData(CEnum.eCAMMODE mode)
        {
            System.Text.StringBuilder strBuff = new System.Text.StringBuilder();	// 문자의 고속 결합 StringBuilder
            string strDateTime;
            string strTemp;
            switch (mode)
            {
                case CEnum.eCAMMODE.ALIGN:
                    try
                    {
                        // 날짜
                        strDateTime = DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString() + "/" + DateTime.Now.Day.ToString() + " " + DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString() + ":" + DateTime.Now.Second.ToString() + ":" + DateTime.Now.Millisecond.ToString() ;
                        strBuff.Append("[" + strDateTime + "]" + ",");

                        // 시스템 모드
                        strBuff.Append(pMain.fTop.lbProgramMode.Text + ",");

                        // Glass ID
                        strBuff.Append("NoGlassID" + ",");

                        // Align 모드  : Auto or Manual
                        strTemp = CVar.ProcessVariable.EQ_STATUS.ToString();
                        strBuff.Append(strTemp + ",");

                        // Align Step  : 0-->Manual, 1-->Goal Calibration, 2-->Pre-Align, 3-->Contact-Align
                        switch (CVar.ProcessVariable.EQ_PROCCTRL)
                        {
                            case CEnum.ePROCCTRL.AUTO_NORMAL_ALIGN: strTemp = "AUTO-ALIGN"; break;
                            case CEnum.ePROCCTRL.AUTO_FIRST_JUDGE: strTemp = "AUTO-ALIGN"; break;
                            case CEnum.ePROCCTRL.MANUAL_CALIBRATION: strTemp = "CALIBRATION"; break;
                        }
                        strBuff.Append(strTemp + ",");

                        // Align사양 (XY Spec)
                        strTemp = pMain.cAlignCore.AlignXYAccuracy.ToString("f3");
                        strBuff.Append(strTemp + ",");

                        // Align사양 (Theta Spec)
                        strTemp = pMain.cAlignCore.AlignThAccuracy.ToString("f3");
                        strBuff.Append(strTemp + ",");

                        // 측정 결과 (합격 판정 여부)
                        strTemp = pMain.fAlign.Judge.ToString();
                        strBuff.Append(strTemp + ",");

                        // 최종 오차 (X, Y, Theta)
                        if (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData == null)
                        {
                            strBuff.Append("-9999" + ",");                  // X
                            strBuff.Append("-9999" + ",");                  // Y
                            strBuff.Append("-9999" + ",");                  // T

                            //최종 오차 (sdc 요청으로 PLC에 전송)      //sksk test
                            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_X, "-9999");
                            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_Y, "-9999");
                            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_T, "-9999");
                        }
                        else
                        {
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[0] * 1000).ToString("f4") + ",");                  // X
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[1] * 1000).ToString("f4") + ",");                  // Y
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[2] * 180 / Math.PI * 1000).ToString("f4") + ",");  // Theta

                            //최종 오차 (sdc 요청으로 PLC에 전송)      //sksk test
                            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_X, (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[0] * 1000).ToString());
                            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_Y, (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[1] * 1000).ToString());
                            pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_T, (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData[2] * 180 / Math.PI * 1000).ToString());
                        }

                        // 재시도 횟수 (Align Retry 회수)
                        strTemp = pMain.cAlignCore.CurAlignRetry.ToString();
                        strBuff.Append(strTemp + ",");                                                

                        // 프로세스 처리 시간(ms)
                        strTemp = pMain.pProc.SeqProcessTime.ToString();
                        strBuff.Append(strTemp + ",");                                                

                        //모터 현재 위치값(X1, X2, Y1, Y2)
                        strBuff.Append(pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X1_POS, CEnum.DATATYPE.DOUBLE, 4) + ","); 	          // 모터 X1현재 값(로그)
                        strBuff.Append(pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X2_POS, CEnum.DATATYPE.DOUBLE, 4) + ",");	          // 모터 X2현재 값(로그)
                        strBuff.Append(pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y1_POS, CEnum.DATATYPE.DOUBLE, 4) + ",");	          // 모터 Y1현재 값(로그)
                        strBuff.Append(pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y2_POS, CEnum.DATATYPE.DOUBLE, 4) + ",");             // 모터 Y2현재 값(로그)

                        // 모터이동 지시량
                        if (pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData == null)
                        {
                            strBuff.Append("-9999" + ",");                  // X
                            strBuff.Append("-9999" + ",");                  // Y
                            strBuff.Append("-9999" + ",");                  // T
                            strBuff.Append("-9999" + ",");                  // T
                        }
                        else
                        {
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData[0] * 1000).ToString("f4") + ",");                  // 모터 이동 지시량 Δ X1
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData[1] * 1000).ToString("f4") + ",");                  // 모터 이동 지시량 Δ X2
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData[2] * 1000).ToString("f4") + ",");                  // 모터 이동 지시량 Δ Y1
                            strBuff.Append((pMain.cAlignCore.AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData[3] * 1000).ToString("f4") + ",");                  // 모터 이동 지시량 Δ Y2
                        }

                        // 알람 번호
                        strTemp = "";
                        strBuff.Append(strTemp + ",");

                        //초기화
                        CEnum.eMATCHTYPE cam1Match = CEnum.eMATCHTYPE.GRAY;
                        CEnum.eMATCHTYPE cam2Match = CEnum.eMATCHTYPE.GRAY;
                        CEnum.eMATCHTYPE cam3Match = CEnum.eMATCHTYPE.GRAY;
                        CEnum.eMATCHTYPE cam4Match = CEnum.eMATCHTYPE.GRAY;
                        double[] cam1GoalData   = new double[2];
                        double[] cam1GlassData  = new double[2];
                        double[] cam2GoalData   = new double[2];
                        double[] cam2GlassData  = new double[2];
                        double[] cam3GoalData   = new double[2];
                        double[] cam3GlassData  = new double[2];
                        double[] cam4GoalData   = new double[2];
                        double[] cam4GlassData  = new double[2];

                        List<double> realData = new List<double>();

                        // 실좌표로 Target과 측정 Point에 대한 값을 구하기 위함
                        double[] camDistanceData = new double[4];
                        List<double> GoalData = new List<double>();
                        List<double> GlassData = new List<double>();

                        //GoalData = Image Width / Image Height
                        cam1GoalData[0] = pMain.fAlign.Camera[CVar.CAM1].ACamera.ImageWidth   / 2.0;
                        cam1GoalData[1] = pMain.fAlign.Camera[CVar.CAM1].ACamera.ImageHeight  / 2.0;
                        cam2GoalData[0] = pMain.fAlign.Camera[CVar.CAM2].ACamera.ImageWidth   / 2.0;
                        cam2GoalData[1] = pMain.fAlign.Camera[CVar.CAM2].ACamera.ImageHeight  / 2.0;
                        cam3GoalData[0] = pMain.fAlign.Camera[CVar.CAM3].ACamera.ImageWidth   / 2.0;
                        cam3GoalData[1] = pMain.fAlign.Camera[CVar.CAM3].ACamera.ImageHeight  / 2.0;
                        cam4GoalData[0] = pMain.fAlign.Camera[CVar.CAM4].ACamera.ImageWidth   / 2.0;
                        cam4GoalData[1] = pMain.fAlign.Camera[CVar.CAM4].ACamera.ImageHeight  / 2.0;

                        //GlassData = Match Result Data
                        CStruct.MatchResult[] Cam1MatchData = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult;
                        CStruct.MatchResult[] Cam2MatchData = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult;
                        CStruct.MatchResult[] Cam3MatchData = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult;
                        CStruct.MatchResult[] Cam4MatchData = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult;

                        cam1GlassData[0] = Cam1MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        cam1GlassData[1] = Cam1MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        cam2GlassData[0] = Cam2MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        cam2GlassData[1] = Cam2MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        cam3GlassData[0] = Cam3MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        cam3GlassData[1] = Cam3MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        cam4GlassData[0] = Cam4MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        cam4GlassData[1] = Cam4MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;

                        //match Type
                        switch (pMain.fAlign.Camera[CVar.CAM1].CameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY  : cam1Match = CEnum.eMATCHTYPE.GRAY; break;
                            case CEnum.eMATCHTYPE.SHAPE : cam1Match = CEnum.eMATCHTYPE.SHAPE; break;
                        }
                        switch (pMain.fAlign.Camera[CVar.CAM2].CameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY: cam2Match = CEnum.eMATCHTYPE.GRAY; break;
                            case CEnum.eMATCHTYPE.SHAPE: cam2Match = CEnum.eMATCHTYPE.SHAPE; break;
                        }
                        switch (pMain.fAlign.Camera[CVar.CAM3].CameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY: cam3Match = CEnum.eMATCHTYPE.GRAY; break;
                            case CEnum.eMATCHTYPE.SHAPE: cam3Match = CEnum.eMATCHTYPE.SHAPE; break;
                        }
                        switch (pMain.fAlign.Camera[CVar.CAM4].CameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY: cam4Match = CEnum.eMATCHTYPE.GRAY; break;
                            case CEnum.eMATCHTYPE.SHAPE: cam4Match = CEnum.eMATCHTYPE.SHAPE; break;
                        }

                        // Camera 1  //////////////////////////////////////////////////////////////////////////////////////////////////////
                        // MatchType
                        strBuff.Append(cam1Match.ToString() + ",");

                        // 마크좌표정보
                        strBuff.Append(cam1GoalData[0].ToString("f4") + ",");                       // 카메라1 Gaol 행[pixel]
                        strBuff.Append(cam1GoalData[1].ToString("f4") + ",");                       // 카메라1 Gaol 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM1, cam1GoalData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라1 Gaol 행[um]  
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라1 Gaol열[um]   
                        GoalData = realData;    //Goal Data

                        strBuff.Append("0" + ",");               // 카메라1 Goal 스케일
                        strBuff.Append("0" + ",");               // 카메라1 Goal 스코어

                        strBuff.Append(cam1GlassData[0].ToString("f4") + ",");                      // 카메라1 GLASS 행[pixel]
                        strBuff.Append(cam1GlassData[1].ToString("f4") + ",");                      // 카메라1 GLASS 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM1, cam1GlassData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라1 GLASS 행[um]     
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라1 GLASS열[um]      

                        //Set Loacl Image X,Y (SDC 요청사항 : 각 카메라에 대한 거리 정보를 Melsec에 전송)
                        //pMain.fInterface.SendAlignCam1LocalImgX = (realData[0]).ToString();
                        //pMain.fInterface.SendAlignCam1LocalImgY = (realData[1]).ToString();

                        GlassData = realData;    //glass Data
                        //Distance 계산
                        camDistanceData[CVar.CAM1] = DistanceToPoint(GoalData[0], GoalData[1], GlassData[0], GlassData[1]);

                        strBuff.Append(Cam1MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Scale.ToString("f2") + ",");               // 카메라1 Gaol 스케일
                        strBuff.Append(Cam1MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Score.ToString("f2") + ",");               // 카메라1 Gaol 스코어
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM1].ACamera.SaveImageNo + ",");                                 // 카메라1 이미지 저장 번호
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM1].ProcessTime.ToString() + ",");                      // 카메라1 처리시간
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM1].ACamera.SobelMean.D.ToString("f4") + ",");             // 카메라1 Intencity

                        // Camera 2  //////////////////////////////////////////////////////////////////////////////////////////////////////
                        // MatchType
                        strBuff.Append(cam2Match.ToString() + ",");

                        // 마크좌표정보
                        strBuff.Append(cam2GoalData[0].ToString("f4") + ",");                       // 카메라2 Gaol 행[pixel]
                        strBuff.Append(cam2GoalData[1].ToString("f4") + ",");                       // 카메라2 Gaol 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM2, cam2GoalData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라2 Gaol 행[um]  
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라2 Gaol열[um]   
                        GoalData = realData;    //Goal Data

                        strBuff.Append("0" + ",");               // 카메라2 Goal 스케일
                        strBuff.Append("0" + ",");               // 카메라2 Goal 스코어

                        strBuff.Append(cam2GlassData[0].ToString("f4") + ",");                      // 카메라2 GLASS 행[pixel]
                        strBuff.Append(cam2GlassData[1].ToString("f4") + ",");                      // 카메라2 GLASS 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM2, cam2GlassData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라2 GLASS 행[um]     
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라2 GLASS열[um]      

                        //Set Loacl Image X,Y (SDC 요청사항 : 각 카메라에 대한 거리 정보를 Melsec에 전송)
                        //pMain.fInterface.SendAlignCam2LocalImgX = (realData[0]).ToString();
                        //pMain.fInterface.SendAlignCam2LocalImgY = (realData[1]).ToString();

                        GlassData = realData;    //glass Data
                        //Distance 계산
                        camDistanceData[CVar.CAM2] = DistanceToPoint(GoalData[0], GoalData[1], GlassData[0], GlassData[1]);

                        strBuff.Append(Cam2MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Scale.ToString("f2") + ",");               // 카메라2 Gaol 스케일
                        strBuff.Append(Cam2MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Score.ToString("f2") + ",");               // 카메라2 Gaol 스코어
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM2].ACamera.SaveImageNo + ",");                                 // 카메라2 이미지 저장 번호
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM2].ProcessTime.ToString() + ",");                      // 카메라2 처리시간
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM2].ACamera.SobelMean.D.ToString("f4") + ",");             // 카메라2 Intencity

                        // Camera 3  //////////////////////////////////////////////////////////////////////////////////////////////////////
                        // MatchType
                        strBuff.Append(cam3Match.ToString() + ",");

                        // 마크좌표정보
                        strBuff.Append(cam3GoalData[0].ToString("f4") + ",");                       // 카메라3 Gaol 행[pixel]
                        strBuff.Append(cam3GoalData[1].ToString("f4") + ",");                       // 카메라3 Gaol 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM3, cam3GoalData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라3 Gaol 행[um]  
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라3 Gaol열[um]   
                        GoalData = realData;    //Goal Data

                        strBuff.Append("0" + ",");               // 카메라3 Goal 스케일
                        strBuff.Append("0" + ",");               // 카메라3 Goal 스코어

                        strBuff.Append(cam3GlassData[0].ToString("f4") + ",");                      // 카메라3 GLASS 행[pixel]
                        strBuff.Append(cam3GlassData[1].ToString("f4") + ",");                      // 카메라3 GLASS 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM3, cam3GlassData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라3 GLASS 행[um]     
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라3 GLASS열[um]      

                        //Set Loacl Image X,Y (SDC 요청사항 : 각 카메라에 대한 거리 정보를 Melsec에 전송)
                        //pMain.fInterface.SendAlignCam3LocalImgX = (realData[0]).ToString();
                        //pMain.fInterface.SendAlignCam3LocalImgY = (realData[1]).ToString();

                        GlassData = realData;    //glass Data
                        //Distance 계산
                        camDistanceData[CVar.CAM3] = DistanceToPoint(GoalData[0], GoalData[1], GlassData[0], GlassData[1]);

                        strBuff.Append(Cam3MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Scale.ToString("f2") + ",");               // 카메라3 Gaol 스케일
                        strBuff.Append(Cam3MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Score.ToString("f2") + ",");               // 카메라3 Gaol 스코어
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM3].ACamera.SaveImageNo + ",");                                 // 카메라3 이미지 저장 번호
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM3].ProcessTime.ToString() + ",");                      // 카메라3 처리시간
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM3].ACamera.SobelMean.D.ToString("f4") + ",");             // 카메라3 Intencity

                        // Camera 4  //////////////////////////////////////////////////////////////////////////////////////////////////////
                        // MatchType
                        strBuff.Append(cam4Match.ToString() + ",");

                        // 마크좌표정보
                        strBuff.Append(cam4GoalData[0].ToString("f4") + ",");                       // 카메라4 Gaol 행[pixel]
                        strBuff.Append(cam4GoalData[1].ToString("f4") + ",");                       // 카메라4 Gaol 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM4, cam4GoalData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라4 Gaol 행[um]  
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라4 Gaol열[um]   
                        GoalData = realData;    //Goal Data

                        strBuff.Append("0" + ",");               // 카메라4 Goal 스케일
                        strBuff.Append("0" + ",");               // 카메라4 Goal 스코어

                        strBuff.Append(cam4GlassData[0].ToString("f4") + ",");                      // 카메라4 GLASS 행[pixel]
                        strBuff.Append(cam4GlassData[1].ToString("f4") + ",");                      // 카메라4 GLASS 열[pixel]
                        realData = pMain.cAlignCore.GetRealLocalPosition(CVar.CAM4, cam4GlassData);
                        realData[0] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        realData[1] *= 1000;        // um로 단위를 맞추기 위해 * 1000
                        strBuff.Append(realData[0].ToString("f4") + ",");                           // 카메라4 GLASS 행[um]     
                        strBuff.Append(realData[1].ToString("f4") + ",");                           // 카메라4 GLASS열[um]      

                        //Set Loacl Image X,Y (SDC 요청사항 : 각 카메라에 대한 거리 정보를 Melsec에 전송)
                        //pMain.fInterface.SendAlignCam4LocalImgX = (realData[0]).ToString();
                        //pMain.fInterface.SendAlignCam4LocalImgY = (realData[1]).ToString();

                        GlassData = realData;    //glass Data
                        //Distance 계산
                        camDistanceData[CVar.CAM4] = DistanceToPoint(GoalData[0], GoalData[1], GlassData[0], GlassData[1]);

                        strBuff.Append(Cam4MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Scale.ToString("f2") + ",");               // 카메라4 Gaol 스케일
                        strBuff.Append(Cam4MatchData[(int)CEnum.eALIGNMODELTYPE.GLASS].Score.ToString("f2") + ",");               // 카메라4 Gaol 스코어
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM4].ACamera.SaveImageNo + ",");                                 // 카메라4 이미지 저장 번호
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM4].ProcessTime.ToString() + ",");                      // 카메라4 처리시간
                        strBuff.Append(pMain.fAlign.Camera[CVar.CAM4].ACamera.SobelMean.D.ToString("f4") + ",");             // 카메라4 Intencity

                    }
                    catch (Exception e)
                    {
                        //fAlarm.pfAlarm.SaveAlarm("Save Log", "Save Log data is invalid.", e.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                        return "";
                    }
                    break;
                case CEnum.eCAMMODE.REVIEW:
                    break;
            }
            return strBuff.ToString();

        }

        /*
         * 설명 : 두 점간의 길이 구하기
         * 변수 : dGoalX      - [in]  Goal Row
         *        dGoalY      - [in]  Goal Col  
         *        dGlasX      - [in]  Glas Row
         *        dGlasY      - [in]  Glas Col
         * 출력 : 두 점간의 길이 
         */
        private double DistanceToPoint(double dGoalX, double dGoalY, double dGlassX, double dGlassY)
        {
            return (double)Math.Sqrt(Math.Pow(dGoalX - dGlassX, 2) + Math.Pow(dGoalY - dGlassY, 2));
        }
    }
}
