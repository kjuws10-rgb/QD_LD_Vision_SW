using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using EasyAlign;
using Obj_Global;
using Obj_Log;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public class CAlignCore
    
    {
        public MainControl pMain;
        
        private EasyAlign.WrapStaticLibEasyAlign mwcEasyAlign = null;
        private CIni cFileIni;
        private int mintTotalStageNo;
        private CStruct.AlignParam[] mstAlignParam;

        private double mdblCalMotionLimitX1;
        private double mdblCalMotionLimitX2;
        private double mdblCalMotionLimitY1;
        private double mdblCalMotionLimitY2;
        private double mdblCalOffsetX;
        private double mdblCalOffsetY;
        private double mdblCalOffsetT;
        private double mdblStageMoveLimitX1;
        private double mdblStageMoveLimitX2;
        private double mdblStageMoveLimitY1;
        private double mdblStageMoveLimitY2;
        
        private int[] mintCalGlassScoreLimit = new int[CVar.ALIGN_CAMERA_COUNT];
        private int[] mintAlignGlassScoreLimit = new int[CVar.ALIGN_CAMERA_COUNT];
        private double mdblAlignXYAccuracy, mdblAlignThAccuracy;
        private int mintSpecAlignRetry, mintCurAlignRetry;

        public double[] FwdAlignDistance = new double[4];           //FInd Result Distance 
        private int mintAlignMovingDelay = 100;

        public CAlignCore(MainControl mc)
        {
            pMain = mc;
            mwcEasyAlign = new WrapStaticLibEasyAlign();
            cFileIni = new CIni("AlignCore");

            // 스테이지 개수 확인 후 얼라인 파라미터 생성
            ReadParam();

            // 총 개수만큼 파라미터 구조체 생성
            mstAlignParam = new CStruct.AlignParam[mintTotalStageNo];
        }

        /*
         * 설명 : cAlignCore (Calibration Data) 정보를 읽기
         * 변수 : None
         * 출력 : None
         */
        public void ReadParam()
        {
            try
            {
                string section = "";
                section = String.Format("COMMON");
                
                mintTotalStageNo        = Int32.Parse(cFileIni.Get(section      , "TotalStageNumber"    , CVar.PathVariable.ALIGN_INI).ToString());
                //mwcEasyAlign.EasyAlignSetNumStage(mintTotalStageNo);

                mdblAlignXYAccuracy     = Double.Parse(cFileIni.Get(section     , "XY-AlignAccuracy"    , CVar.PathVariable.ALIGN_INI).ToString());
                mdblAlignThAccuracy     = Double.Parse(cFileIni.Get(section     , "Th-AlignAccuracy"    , CVar.PathVariable.ALIGN_INI).ToString());
                mintSpecAlignRetry        = Int32.Parse(cFileIni.Get(section       , "Retry-Align"            , CVar.PathVariable.ALIGN_INI).ToString());

                mdblCalMotionLimitX1    = Double.Parse(cFileIni.Get(section     , "CalMotionLimitX1"    , CVar.PathVariable.ALIGN_INI).ToString());
                mdblCalMotionLimitX2    = Double.Parse(cFileIni.Get(section     , "CalMotionLimitX2"    , CVar.PathVariable.ALIGN_INI).ToString());
                mdblCalMotionLimitY1    = Double.Parse(cFileIni.Get(section     , "CalMotionLimitY1"    , CVar.PathVariable.ALIGN_INI).ToString());
                mdblCalMotionLimitY2    = Double.Parse(cFileIni.Get(section     , "CalMotionLimitY2"    , CVar.PathVariable.ALIGN_INI).ToString());

                mdblCalOffsetX = Double.Parse(cFileIni.Get(section, "CalOffsetX", CVar.PathVariable.ALIGN_INI).ToString());
                mdblCalOffsetY = Double.Parse(cFileIni.Get(section, "CalOffsetY", CVar.PathVariable.ALIGN_INI).ToString());
                mdblCalOffsetT = Double.Parse(cFileIni.Get(section, "CalOffsetT", CVar.PathVariable.ALIGN_INI).ToString());

                mdblStageMoveLimitX1 = Double.Parse(cFileIni.Get(section, "StageMoveLimitX1", CVar.PathVariable.ALIGN_INI).ToString());
                mdblStageMoveLimitX2 = Double.Parse(cFileIni.Get(section, "StageMoveLimitX2", CVar.PathVariable.ALIGN_INI).ToString());
                mdblStageMoveLimitY1 = Double.Parse(cFileIni.Get(section, "StageMoveLimitY1", CVar.PathVariable.ALIGN_INI).ToString());
                mdblStageMoveLimitY2 = Double.Parse(cFileIni.Get(section, "StageMoveLimitY2", CVar.PathVariable.ALIGN_INI).ToString());

                for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                {
                    section = String.Format("CAMERA{0}", i + 1);
                    mintCalGlassScoreLimit[i] = Int32.Parse(cFileIni.Get(section, "CalGlassScoreLimit", CVar.PathVariable.ALIGN_INI).ToString());
					mintAlignGlassScoreLimit[i] = Int32.Parse(cFileIni.Get(section, "AlignGlassScoreLimit", CVar.PathVariable.ALIGN_INI).ToString());
                }
            }
            catch
            {
                MessageBox.Show("[ERROR] Read Calibration Data");
            }
        }


        public void Initialize()
        {
            if (!Directory.Exists(CVar.PathVariable.ALIGN_PATH))
            {
                Directory.CreateDirectory(CVar.PathVariable.ALIGN_PATH);
            }
            mwcEasyAlign.EasyAlignSetNumStage(mintTotalStageNo);
            mwcEasyAlign.EasyAlignInitialize();
            for (int i = 0; i < mintTotalStageNo; i++)
            {
                string ss = string.Format("EasyAlign {0}", i);
                if (!mwcEasyAlign.EasyAlignReadConfigFile(i, CVar.PathVariable.ALIGN_PATH + ss))
                {
                    // 스테이지 타입
                    int type = mwcEasyAlign.EasyAlignGetStageType(i);
                    if (!mwcEasyAlign.EasyAlignSetStageType(i, type))
                    {
                        ////fAlarm.pfAlarm.SaveAlarm("EasyAlignSetStageType Error", "Failed to change your stage " + i, "Check your File or Parameter Set", ALARM_TYPE.ABORT);
                    }
                    CEnum.eSTAGETYPE eType = CEnum.eSTAGETYPE.XYT;
                    switch(mwcEasyAlign.EasyAlignGetStageType(i))
                    {
                        case 0: eType = CEnum.eSTAGETYPE.XYT; break;
                        case 1: eType = CEnum.eSTAGETYPE.UVW; break;
                    }
                    mstAlignParam[i].StageType = eType;
                    mstAlignParam[i].FindCamera = 4;

                    // 스테이지 파라미터 설정
                    if (mstAlignParam[i].StageType == CEnum.eSTAGETYPE.UVW)
                    {
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].StagePos = new List<double>();
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageDir = new List<double>();
                        mwcEasyAlign.EasyAlignGetUvwxStageParams(pMain.pfAlignCore.AlignStageNo,
                            ref mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageRadius,
                            mstAlignParam[pMain.pfAlignCore.AlignStageNo].StagePos,
                            mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageDir);
                    }

                    // 얼라인 가중치 설정
                    SetAlignWeight(i, mstAlignParam[i].FindCamera);

                    // 얼라인 가중치 파라미터 저장
                    mstAlignParam[i].Weight = GetAlignWeight(i);

                    // 캘리브레이션 설정 파라미터
                    mwcEasyAlign.EasyAlignGetCalibPosParams(i, ref mstAlignParam[i].CalLimitXY, ref mstAlignParam[i].CalNumXY, ref mstAlignParam[i].CalLimitTH, ref mstAlignParam[i].CalNumTH);

                    // 카메라 개수 
                    //int cams = mwcEasyAlign.EasyAlignGetNumCameras(i);
                    mstAlignParam[i].CameraCount = Int32.Parse(cFileIni.Get("COMMON", "CameraNumber", CVar.PathVariable.ALIGN_INI).ToString());
                    if (!mwcEasyAlign.EasyAlignSetNumCameras(i, mstAlignParam[i].CameraCount))
                    {
                        ////fAlarm.pfAlarm.SaveAlarm("EasyAlignSetNumCameras Error", "Failed to set cameras", "Check your File or Parameter Set", ALARM_TYPE.ABORT);
                    }
                    mstAlignParam[i].CameraCount = mstAlignParam[i].CameraCount;

                    // 얼라인 가중치 개수
                    int views = mwcEasyAlign.EasyAlignGetMaxNumViews(i);
                    if (!mwcEasyAlign.EasyAlignSetMaxNumViews(i, views))
                    {
                        ////fAlarm.pfAlarm.SaveAlarm("EasyAlignSetMaxNumViews Error", "Failed to set views", "Check your File or Parameter Set", ALARM_TYPE.ABORT);
                    }
                    mstAlignParam[i].ViewCount = views;

                    // 파일이 없을 경우 초기값으로 파일생성
                    mwcEasyAlign.EasyAlignWriteConfigFile(i, CVar.PathVariable.ALIGN_PATH + ss);
                    ////fAlarm.pfAlarm.SaveAlarm("EasyAlignReadConfigFile Error", "Failed to read config file EasyAlign " + i, "Check your File or Parameter Set", ALARM_TYPE.ABORT);
                }

                // align config 파일읽기 실패일 경우 새로 파라미터를 설정하여 파일로 저장
                // 카메라 인덱스 및 타겟 인덱스
                mstAlignParam[i].CameraCount = Int32.Parse(cFileIni.Get("COMMON", "CameraNumber", CVar.PathVariable.ALIGN_INI).ToString());
                mstAlignParam[i].FindCamera = 4;
                mwcEasyAlign.EasyAlignSetNumCameras(i, mstAlignParam[i].CameraCount);

                // 각 카메라 타겟 포지션 저장
                for (int j = 0; j < mwcEasyAlign.EasyAlignGetNumCameras(i); j++)
                {
                    mstAlignParam[i].TargetPos += ToString(Transpose(mwcEasyAlign.EasyAlignGetGoalPos(i, j)));
                    mstAlignParam[i].TargetPos += " ";
                }

                switch (mwcEasyAlign.EasyAlignGetNumCameras(i))
                { 
                    case 2:
                        mstAlignParam[i].AlignCamIndex = "0 1";
                        mstAlignParam[i].AlignTargetIndex = "0 0";
                        break;

                    case 3:
                        mstAlignParam[i].AlignCamIndex = "0 1 2";
                        mstAlignParam[i].AlignTargetIndex = "0 0 0";
                        break;

                    case 4:
                        mstAlignParam[i].AlignCamIndex = "0 1 2 3";
                        mstAlignParam[i].AlignTargetIndex = "0 0 0 0";
                        break;
                }
                mwcEasyAlign.EasyAlignWriteConfigFile(i, CVar.PathVariable.ALIGN_PATH + ss);
            }

            for (int iii = 0; iii < mintTotalStageNo; iii++)
            {
                InitUpdateAlignParam(iii);
            }
        }

        public void InitUpdateAlignParam(int stgNo)
        {
            string filePath;
            DirectoryInfo info = new DirectoryInfo(CVar.PathVariable.ALIGN_PATH);
            FileInfo[] ArrStrFile = info.GetFiles("*.");
            filePath = ArrStrFile[stgNo].FullName;

            if (!mwcEasyAlign.EasyAlignReadConfigFile(stgNo, filePath))
            {
                ////fAlarm.pfAlarm.SaveAlarm("InitUpdateAlignParam Error", "Your File is impaired", "Check your Calibration File", ALARM_TYPE.ABORT);
            }
            else
            {
                // 스테이지 타입
                int type = mwcEasyAlign.EasyAlignGetStageType(stgNo);
                CEnum.eSTAGETYPE eType = CEnum.eSTAGETYPE.XYT;
                switch (type)
                {
                    case 0: eType = CEnum.eSTAGETYPE.XYT; break;
                    case 1: eType = CEnum.eSTAGETYPE.UVW; break;
                }
                mstAlignParam[stgNo].StageType = eType;

                // 스테이지 파라미터
                mstAlignParam[stgNo].StagePos = new List<double>();
                mstAlignParam[stgNo].StageDir = new List<double>();
                mwcEasyAlign.EasyAlignGetUvwxStageParams(   
                                                            stgNo,
                                                            ref mstAlignParam[stgNo].StageRadius,
                                                            mstAlignParam[stgNo].StagePos,
                                                            mstAlignParam[stgNo].StageDir
                                                         );

                // 얼라인 가중치 값
                SetAlignWeight(stgNo, mstAlignParam[stgNo].FindCamera);
                mstAlignParam[stgNo].Weight = GetAlignWeight(stgNo);

                // 캘리브레이션 설정 파라미터
                mwcEasyAlign.EasyAlignGetCalibPosParams(
                                                            stgNo,
                                                            ref mstAlignParam[stgNo].CalLimitXY,
                                                            ref mstAlignParam[stgNo].CalNumXY,
                                                            ref mstAlignParam[stgNo].CalLimitTH,
                                                            ref mstAlignParam[stgNo].CalNumTH
                                                       );
                // 캘리브레이션 오프셋 셋팅
                mwcEasyAlign.EasyAlignSetCalibPosOffset(stgNo, mdblCalOffsetX, mdblCalOffsetY, mdblCalOffsetT);

                // 카메라 개수 
                int cams = mwcEasyAlign.EasyAlignGetNumCameras(stgNo);
                mstAlignParam[stgNo].CameraCount = cams;
                mstAlignParam[stgNo].CameraPos = new string[cams];
                mstAlignParam[stgNo].CameraRes = new string[cams];

                // 얼라인 방법 개수
                int views = mwcEasyAlign.EasyAlignGetMaxNumViews(stgNo);
                mstAlignParam[stgNo].ViewCount = views;

                // 각 카메라 타겟 포지션 저장
                mstAlignParam[stgNo].TargetPos = null;
                for (int j = 0; j < mwcEasyAlign.EasyAlignGetNumCameras(stgNo); j++)
                {
                    mstAlignParam[stgNo].TargetPos += ToString(Transpose(mwcEasyAlign.EasyAlignGetGoalPos(stgNo, j)));
                    mstAlignParam[stgNo].TargetPos += " ";
                }

                // 각 카메라 위치
                List<List<double>> campos = new List<List<double>>();
                List<double> tempres;
                List<List<double>> camres;
                mwcEasyAlign.EasyAlignGetCameraPos(stgNo, campos);
                for (int i = 0; i < cams; i++)
                {
                    // 카메라 위치 저장
                    mstAlignParam[stgNo].CameraPos[i] = campos[0][i].ToString("f3") + " " + campos[1][i].ToString("f3");
                    // 카메라 분해능 저장
                    tempres = new List<double>();
                    mwcEasyAlign.EasyAlignCameraResolution(stgNo, i, tempres);
                    camres = new List<List<double>>();
                    camres.Add(tempres);
                    mstAlignParam[stgNo].CameraRes[i] = ToString(camres);
                }

                // 카메라 인덱스 및 타겟 인덱스
                switch (mwcEasyAlign.EasyAlignGetNumCameras(stgNo))
                {
                    case 2:
                        mstAlignParam[stgNo].AlignCamIndex = "0 1";
                        mstAlignParam[stgNo].AlignTargetIndex = "0 0";
                        break;

                    case 3:
                        mstAlignParam[stgNo].AlignCamIndex = "0 1 2";
                        mstAlignParam[stgNo].AlignTargetIndex = "0 0 0";
                        break;

                    case 4:
                        mstAlignParam[stgNo].AlignCamIndex = "0 1 2 3";
                        mstAlignParam[stgNo].AlignTargetIndex = "0 0 0 0";
                        break;
                }

                // 캘리브레이션 스테이지 이동좌표 데이터 저장
                List<List<double>> stagetemp = new List<List<double>>();
                List<List<double>> stagecmd = new List<List<double>>();
                mwcEasyAlign.EasyAlignGetCalibPosX(stgNo, stagetemp);
                stagecmd = Transpose(stagetemp);
                mstAlignParam[stgNo].CalStageCmd = stagecmd;

                // 캘리브레이션 이미지 데이터 저장
                List<List<double>> imagedata = new List<List<double>>();  // Calibration좌표에 해당하는 이미지 좌표값을 넣기 위해 이미지 좌표를 저장하는 변수를 초기화
                imagedata = Transpose(mwcEasyAlign.EasyAlignRecallCalibData(stgNo));
                mstAlignParam[stgNo].CalImageData = imagedata;

                // Auto Offset
                string section = "";
                section = String.Format("COMMON");
                // 얼라인 계산 후 스테이지 이동 전 딜레이 시간
                mintAlignMovingDelay = Int32.Parse(cFileIni.Get(section, "AlignMovingDelay", CVar.PathVariable.ALIGN_INI).ToString());
            }
        }

        // UI상의 데이터를 변수 파라미터에 저장
        public void SetUpdateDataAlignParam()
        {
            int curStage = pMain.pfAlignCore.AlignStageNo;
            // 스테이지 타입
            mwcEasyAlign.EasyAlignSetStageType(curStage, (int)mstAlignParam[curStage].StageType);

            // 스테이지 파라미터
            mwcEasyAlign.EasyAlignSetUvwxStageParams(curStage, mstAlignParam[curStage].StageRadius, mstAlignParam[curStage].StagePos, mstAlignParam[curStage].StageDir);

            // 얼라인 가중치 설정
            SetAlignWeight(curStage, mstAlignParam[curStage].FindCamera);

            // 캘리브레이션 설정 파라미터
            mwcEasyAlign.EasyAlignSetCalibPosParams(curStage, mstAlignParam[curStage].CalLimitXY, mstAlignParam[curStage].CalNumXY, mstAlignParam[curStage].CalLimitTH, mstAlignParam[curStage].CalNumTH);
            
            // 캘리브레이션 오프셋 셋팅
            mwcEasyAlign.EasyAlignSetCalibPosOffset(curStage, mdblCalOffsetX, mdblCalOffsetY, mdblCalOffsetT);

            // 캘리브레이션 데이터 불러오기
            List<List<double>>resdata = mwcEasyAlign.EasyAlignRecallCalibData(curStage);

            // 파라미터 쓰기
            mwcEasyAlign.EasyAlignWriteConfigFile(curStage, pMain.pfAlignCore.SelectFilePath);

            
        } 

        // 변수 파라미터의 값을 UI상에 업데이트 
        public void GetUpdateDataAlignParam()
        {
            if (!mwcEasyAlign.EasyAlignReadConfigFile(pMain.pfAlignCore.AlignStageNo, pMain.pfAlignCore.SelectFilePath))
            {
                ////fAlarm.pfAlarm.SaveAlarm("GetUpdateDataAlignParam Error", "Your File is impaired", "Check your Calibration File", ALARM_TYPE.ABORT);
            }
            else
            {
                // 스테이지 타입
                int type = mwcEasyAlign.EasyAlignGetStageType(pMain.pfAlignCore.AlignStageNo);
                CEnum.eSTAGETYPE eType = CEnum.eSTAGETYPE.XYT;
                switch (type)
                {
                    case 0: eType = CEnum.eSTAGETYPE.XYT; break;
                    case 1: eType = CEnum.eSTAGETYPE.UVW; break;
                }
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageType = eType;

                // 스테이지 파라미터
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].StagePos = new List<double>();
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageDir = new List<double>();
                mwcEasyAlign.EasyAlignGetUvwxStageParams(pMain.pfAlignCore.AlignStageNo,
                    ref mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageRadius,
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].StagePos,
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].StageDir);

                // 얼라인 가중치 값
                //SetAlignWeight(pMain.pfAlignCore.AlignStageNo, mstAlignParam[pMain.pfAlignCore.AlignStageNo].FindCamera);
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].Weight = GetAlignWeight(pMain.pfAlignCore.AlignStageNo);

                // 캘리브레이션 설정 파라미터
                mwcEasyAlign.EasyAlignGetCalibPosParams(pMain.pfAlignCore.AlignStageNo,
                    ref mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalLimitXY,
                    ref mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalNumXY,
                    ref mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalLimitTH,
                    ref mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalNumTH);

                // 카메라 개수 
                int cams = mwcEasyAlign.EasyAlignGetNumCameras(pMain.pfAlignCore.AlignStageNo);
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].CameraCount = cams;
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].CameraPos = new string[cams];
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].CameraRes = new string[cams];

                // 얼라인 방법 개수
                int views = mwcEasyAlign.EasyAlignGetMaxNumViews(pMain.pfAlignCore.AlignStageNo);
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].ViewCount = views;

                // 각 카메라 타겟 포지션 저장
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].TargetPos = null;
                for (int j = 0; j < mwcEasyAlign.EasyAlignGetNumCameras(pMain.pfAlignCore.AlignStageNo); j++)
                {
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].TargetPos += ToString(Transpose(mwcEasyAlign.EasyAlignGetGoalPos(pMain.pfAlignCore.AlignStageNo, j)));
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].TargetPos += " ";
                }

                // 각 카메라 위치
                List<List<double>> campos = new List<List<double>>();
                List<double> tempres;
                List<List<double>> camres;
                mwcEasyAlign.EasyAlignGetCameraPos(pMain.pfAlignCore.AlignStageNo, campos);
                for (int i = 0; i < cams; i++)
                {
                    // 카메라 위치 저장
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].CameraPos[i] = campos[0][i].ToString("f3") + " " + campos[1][i].ToString("f3");
                    // 카메라 분해능 저장
                    tempres = new List<double>();
                    mwcEasyAlign.EasyAlignCameraResolution(pMain.pfAlignCore.AlignStageNo, i, tempres);
                    camres = new List<List<double>>();
                    camres.Add(tempres);
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].CameraRes[i] = ToString(camres);
                }

                // 카메라 인덱스 및 타겟 인덱스
                switch (mwcEasyAlign.EasyAlignGetNumCameras(pMain.pfAlignCore.AlignStageNo))
                {
                    case 2:
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].AlignCamIndex = "0 1";
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].AlignTargetIndex = "0 0";
                        break;

                    case 3:
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].AlignCamIndex = "0 1 2";
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].AlignTargetIndex = "0 0 0";
                        break;

                    case 4:
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].AlignCamIndex = "0 1 2 3";
                        mstAlignParam[pMain.pfAlignCore.AlignStageNo].AlignTargetIndex = "0 0 0 0";
                        break;
                }

                // 캘리브레이션 스테이지 이동좌표 데이터 저장
                List<List<double>> stagetemp = new List<List<double>>();
                List<List<double>> stagecmd = new List<List<double>>();
                mwcEasyAlign.EasyAlignGetCalibPosX(pMain.pfAlignCore.AlignStageNo, stagetemp);
                stagecmd = Transpose(stagetemp);
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalStageCmd = stagecmd;

                // 캘리브레이션 이미지 데이터 저장
                List<List<double>> imagedata = new List<List<double>>();  // Calibration좌표에 해당하는 이미지 좌표값을 넣기 위해 이미지 좌표를 저장하는 변수를 초기화
                imagedata = Transpose(mwcEasyAlign.EasyAlignRecallCalibData(pMain.pfAlignCore.AlignStageNo));
                mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalImageData = imagedata;

                // Auto Offset
                string section = "";
                section = String.Format("COMMON");
                // 얼라인 계산 후 스테이지 이동 전 딜레이 시간
                mintAlignMovingDelay = Int32.Parse(cFileIni.Get(section, "AlignMovingDelay", CVar.PathVariable.ALIGN_INI).ToString());
            }
        }

        public void DeInitialize()
        {
            int isn = mwcEasyAlign.EasyAlignGetNumStage();
            for (int i = 0; i < isn; i++)
            {
                string ss = string.Format("EasyAlign {0}", i);
                if (!mwcEasyAlign.EasyAlignWriteConfigFile(i, ss)) MessageBox.Show("Failed to write config file.");
            }
        }

        public List<double> GetInverseStageData(double[] xyt)
        {
            List<double> data = new List<double>();
            List<double> res = new List<double>();
            string strTemp;
            try
            {
                mwcEasyAlign.EasyAlignGetStageInverseDataX(pMain.pfAlignCore.AlignStageNo, xyt[0], xyt[1], xyt[2], data);
                for (int i = 0; i < data.Count; i++)
                {
                    strTemp = data[i].ToString("f4");
                    res.Add(Double.Parse(strTemp));
                }
                return res;
            }
            catch
            {
                return data = new List<double>();
            }
        }

        /*
         * 설명 : 측정 한 Calibration Data 저장
         * 변수 : None
         * 출력 : None
         */
        public void SetCalibration()
        {
            try
            {
                mwcEasyAlign.EasyAlignCalibrate( pMain.pfAlignCore.AlignStageNo, 
                                                 Transpose(mstAlignParam[pMain.pfAlignCore.AlignStageNo].CalImageData));
            }
            catch 
            { }
        }

        /*
         * 설명 : Align 가중치 설정
         * 변수 : stage       - [in] ???
         *        findcam     - [in] ???
         * 출력 : None
         */
        public void SetAlignWeight(int stage, int findCam)
        {
            try
            {
                string weight = "";
                List<List<double>> mat = new List<List<double>>();
                switch (findCam)
                {
                    case 2: weight = "0.500 0.500 0.000\r\n0.500 0.500 1.000";                                                              break;
                    case 3: weight = "0.3333333333 0.3333333333 0\r\n0.3333333333 0.3333333333 0.5\r\n0.3333333333 0.3333333333 0.5";       break;
                    case 4: weight = "0.25 0.25 0\r\n0.25 0.25 0.5\r\n0.25 0.25 0.5\r\n0.25 0.25 0";           break;
                }
                
                mat = GetMatrix(weight);
                if (!mwcEasyAlign.EasyAlignSetAlignPriority(stage, findCam, Transpose(mat)))
                {
                    ////fAlarm.pfAlarm.SaveAlarm("SetAlignWeight Error", "Your Setting Value is failed", "Check your AlignCase Set", ALARM_TYPE.ABORT);
                }
                //mwcEasyAlign.EasyAlignSetAlignType(stage, (int)type);
            }
            catch
            { }
        }

        public string GetAlignWeight(int stage)
        {
            string weight = "";
            try
            {
                List<List<double>> mat = new List<List<double>>();
                weight = ToString(Transpose(mwcEasyAlign.EasyAlignGetAlignPriority(stage, mwcEasyAlign.EasyAlignGetNumCameras(stage))));
                return weight;
            }
            catch
            {
                return weight = "";
            }
        }

        public List<List<double>> GetTargetImagePosition(string pos)
        {
            List<List<double>> res = new List<List<double>>();
            
            try
            {
                res = GetMatrix2x(pos);
            }
            catch
            { 
            
            }
            return res;
        }

        public void GetCameraResolution()
        {
            // 카메라 분해능 저장
            List<double> tempres = new List<double>();
            List<List<double>> camres = new List<List<double>>();

            try
            {
                for (int i = 0; i < mwcEasyAlign.EasyAlignGetNumCameras(pMain.pfAlignCore.AlignStageNo); i++)
                {
                    mwcEasyAlign.EasyAlignCameraResolution(pMain.pfAlignCore.AlignStageNo, i, tempres);
                    camres.Add(tempres);
                    mstAlignParam[pMain.pfAlignCore.AlignStageNo].CameraRes[i] = ToString(camres);
                }
            }
            catch
            { 
            
            }
        }

        // 스테이지 좌표계 중심에서의 실제 위치값
        public string GetRealPosition(int cam, string pixpos)
        {
            List<List<double>> mat = new List<List<double>>();
            List<List<double>> res = new List<List<double>>();
            try
            {
                mat = GetMatrix2x(pixpos);
                mwcEasyAlign.EasyAlignImageToXY(pMain.pfAlignCore.AlignStageNo, cam, mat, res);
                return ToString(res);
            }
            catch
            {
                return "";
            }
        }

        
        /* 
         * 설명 : 카메라 좌표계와 Motion(ACS) 좌표계를 맞추는 작업
         * 변수 : cam         - [in] 카메라 번호
         *        pixpos      - [in] 카메라 pixel 좌표
         * 출력 : 카메라 중심에서의 Motio(ACS)의 좌표의 실제 위치 값
         * 
         */
        public List<double> GetRealLocalPosition(int cam, double[] pixpos)
        {
            List<List<double>> mat = new List<List<double>>();
            List<List<double>> strres = new List<List<double>>();
            try
            {
                string data = String.Format("{0} {1}", pixpos[0], pixpos[1]);
                mat = GetMatrix2x(data);
                mwcEasyAlign.EasyAlignImageToLocalXY(pMain.pfAlignCore.AlignStageNo, cam, mat, strres);
                return GetArray_Double(ToString2(strres));
            }
            catch
            {
                return null;
            }
        }

        private double AverageVariable(double[] data)
        {
            double avg = 0d;
            double sum = 0d;
            int realcount = 0;
            int valCount = data.Length;
            for (int i = 0; i < valCount; i++)
            {
                if (data[i] != -9999)
                {
                    sum += data[i];
                    realcount++;
                }
            }
            return avg = sum / realcount;
        }

        private double StandardVariable(double[] data)
        {
            int valCount = data.Length;
            double avg = 0d;
            int realcount = 0;
            double[] realData;

            if (valCount == 0)
            {
                return 0d;
            }
            // 평균값 구하기
            else
            {
                double sum = 0d;
                for (int i = 0; i < valCount; i++)
                {
                    if (data[i] != -9999)
                    {
                        sum += data[i];
                        realcount++;
                    }
                }
                avg = sum / realcount;

                realData = new double[realcount];
                
                // 실제 유효한 데이터를 다시 수집
                for (int i = 0; i < valCount; i++)
			    {
			        if (data[i] != -9999)
                    {
                        realData[i] = data[i];
                    }
			    }
            }

            double stdDeviation = 0d;
            double variance = 0d;

            try
            {
                for (int i = 0; i < realcount; i++)
                {
                    variance += Math.Pow(realData[i] - avg, 2);
                }
                stdDeviation = Math.Sqrt(SafeDivide(variance, realcount));
            }
            catch
            { }
            return stdDeviation;
        }

        private double SafeDivide(double data1, double data2)
        {
            double result = 0d;
            try
            {
                if ((data1 == 0) || (data2 == 0))
                {
                    return 0d;
                }
                result = data1 / data2;
            }
            catch
            { }
            return result;
        }

        /*
         * 설명 : Align 계산
         * 변수 : markokcount     - [in] 찾은 Mark의 개수
         * 출력 : None
         */
        public void Align(int markokcount)
        {
            List<int> camIndex = new List<int>();       // 카메라 index
            List<int> goalIndex = new List<int>();      // Align Target Index
            List<double> cmd = new List<double>();
            List<double> fwd = new List<double>();

            try
            {
                camIndex = GetArray_Index(AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCamIndex);    
                goalIndex = GetArray_Index(AlignParam[pMain.pfAlignCore.AlignStageNo].AlignTargetIndex);

                char sp = ' ';
                string[] strTarget = AlignParam[pMain.pfAlignCore.AlignStageNo].TargetPos.Split(sp);
                List<List<double>> mat = new List<List<double>>();
                // 현재 포지션 에러일 경우
                string[] strCurImg = AlignParam[pMain.pfAlignCore.AlignStageNo].CurrentImageData.Split(sp);
                foreach (string target in strCurImg)
                {
                    if (target == "-9999.9")
                    {
                        List<double> offcmd = new List<double>();
                        offcmd.Add(0.0);
                        offcmd.Add(0.0);
                        offcmd.Add(0.0);
                        offcmd.Add(0.0);
                        AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData = offcmd;
                        return;
                    }
                }
                //for (int i = 0; i < mwcEasyAlign.EasyAlignGetNumCameras(pMain.pfAlignCore.AlignStageNo); i++)
                for (int i = 0; i < markokcount; i++)
			    {
			        mat = GetMatrix(strTarget[i * 2] + " " + strTarget[i * 2 + 1]);
                    mwcEasyAlign.EasyAlignSetGoalPos(pMain.pfAlignCore.AlignStageNo, i, Transpose(mat));
	    		}
                   
                //Offset 설정 
                List<double> offset = new List<double>();
                //offset.Add(AlignParam[pMain.pfAlignCore.AlignStageNo].AutoOffsetData[0]);                        //x
                //offset.Add(AlignParam[pMain.pfAlignCore.AlignStageNo].AutoOffsetData[1]);                        //y
                //offset.Add(AlignParam[pMain.pfAlignCore.AlignStageNo].AutoOffsetData[2]);                        //theta
                offset.Add(0);
                offset.Add(0);
                offset.Add(0);

                // 얼라인 방식 선택
                switch (markokcount)
                { 
                    case 1:
                        OneMarkAlign(
                                    camIndex,
                                    cmd
                                    );

                        break;

                    // 2점 Align
                    case 2:
                        SetAlignWeight(pMain.pfAlignCore.AlignStageNo, markokcount);
                        mwcEasyAlign.EasyAlignX(
                                                pMain.pfAlignCore.AlignStageNo, 
                                                camIndex,
                                                goalIndex,
                                                GetMatrix2x(AlignParam[pMain.pfAlignCore.AlignStageNo].CurrentImageData), 
                                                cmd
                                                );
                        break;
                    // 3점 Align
                    case 3:
                        SetAlignWeight(pMain.pfAlignCore.AlignStageNo, markokcount);
                        mwcEasyAlign.EasyAlignX(
                                                pMain.pfAlignCore.AlignStageNo, 
                                                camIndex, 
                                                goalIndex,
                                                GetMatrix2x(AlignParam[pMain.pfAlignCore.AlignStageNo].CurrentImageData), 
                                                cmd
                                                );
                        break;
                    // 4점 Align
                    case 4:
                            // 다각형 기판에 대해 등변의 중심점을 이용한 얼라인 (이게 더 현실적인 방법임(강정우 과장님 방식))
                            // 결과값에 대한 X, Y, T 값을 계산하여 Align 결과값을 산출 (Origin)
                            mwcEasyAlign.EasyAlign_AutoX(
                                                        pMain.pfAlignCore.AlignStageNo,
                                                        camIndex,
                                                        goalIndex,
                                                        GetMatrix2x(AlignParam[pMain.pfAlignCore.AlignStageNo].CurrentImageData),
                                                        offset,
                                                        cmd
                                                        );
                        break;
                }

                // 스테이지 이동량 저장
                // 소수점 4째자리까지만 표현하여 다시 저장
                List<double> rescmd = new List<double>();
                for (int i = 0; i < cmd.Count; i++)
                {
                    rescmd.Add(Double.Parse(cmd[i].ToString("f4")));
                }
                // 상대좌표값으로 저장
                AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData = rescmd;

                // x, y, theta로 변환한 결과값 저장
                mwcEasyAlign.EasyAlignGetFwdAlignData(pMain.pfAlignCore.AlignStageNo, fwd);
                AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData = fwd;
            }
            catch
            {
                cmd.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X1_POS, CEnum.DATATYPE.DOUBLE, 4));
                cmd.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X2_POS, CEnum.DATATYPE.DOUBLE, 4));
                cmd.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y1_POS, CEnum.DATATYPE.DOUBLE, 4));
                cmd.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y2_POS, CEnum.DATATYPE.DOUBLE, 4));
                AlignParam[pMain.pfAlignCore.AlignStageNo].AlignCmdData = cmd;
                fwd.Add(-9999.9);
                fwd.Add(-9999.9);
                fwd.Add(-9999.9);
                AlignParam[pMain.pfAlignCore.AlignStageNo].FwdAlignData = fwd;
            }
        }

        public List<double> IncToAbsMove(List<double> data)
        {
            try
            {
                List<double> res = new List<double>();
                res.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X1_POS, CEnum.DATATYPE.DOUBLE, 4) + data[0]);
                res.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X2_POS, CEnum.DATATYPE.DOUBLE, 4) + data[1]);
                res.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y1_POS, CEnum.DATATYPE.DOUBLE, 4) + data[2]);
                res.Add((double)pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y2_POS, CEnum.DATATYPE.DOUBLE, 4) + data[3]);
                return res;
            }
            catch
            {
                ////fAlarm.pfAlarm.SaveAlarm("이동좌표값 계산 오류", "이동량에 대한 결과 데이터가 없습니다", "마크찾기 실패 원인", ALARM_TYPE.ABORT);
                List<double> res = new List<double>();

                ////fAlarm.pfAlarm.SaveAlarm("Process Abort Alarm", CVar.ProcessVariable.EQ_PROCCTRL.ToString() + " Process Abort", "Clear your process", ALARM_TYPE.WARNING);
                pMain.fAlign.DelCheckedChange(pMain.fAlign.cbAutoCalibration, false, Color.Gainsboro);
                //pMain.pProc.PIOReset();
                CSafety.ProcessAbortAlarmDetect = true;
                return res;
            }

            
        }
        public String ToString(List<List<double>> mat)
        {
            String ss;
            ss = "";
            int ir, ic;
            ir = mat.Count();
            for (int i = 0; i < ir; i++)
            {
                ic = mat[i].Count();
                for (int j = 0; j < ic; j++)
                {
                    ss += mat[i][j].ToString("0.000");
                    if (j < ic - 1)
                        ss += " ";
                }
                if (i < ir - 1)
                    ss += "\r\n";
            }
            return ss;
        }

        public String ToString2(List<List<double>> mat)
        {
            String ss;
            ss = "";
            int ir, ic;
            ir = mat.Count();
            for (int i = 0; i < ir; i++)
            {
                ic = mat[i].Count();
                for (int j = 0; j < ic; j++)
                {
                    ss += mat[i][j].ToString("0.000");
                    if (j < ic - 1)
                        ss += " ";
                }
                if (i < ir - 1)
                    ss += " ";
            }
            return ss;
        }

        public List<List<double>> GetMatrix(String str)
        {
            List<List<double>> tdata = new List<List<double>>();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str));
            StreamReader sr = new StreamReader(ms);
            int cols = 0;
            int rows = 0;
            string[] arr = null;
            string tmp = string.Empty;
            while (!sr.EndOfStream)
            {
                cols = 0;
                tmp = sr.ReadLine();
                arr = tmp.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                List<double> lc = new List<double>();
                foreach (string s in arr)
                {
                    lc.Add(double.Parse(s));
                    cols++;
                }
                rows++;
                tdata.Add(lc);

            }
            sr.Close();
            ms.Close();

            return tdata;
        }

        /*  
         *  설명 : 해당 좌표를 row / column 값으로 나눈다
         *  변수 : str    - [in] row/col 값으로 나눌 좌표의 string  변수
         *  출력 : row / col 의 변수
        */
        public List<List<double>> GetMatrix2x(String str)
        {
            List<List<double>> tdata = new List<List<double>>();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str));
            StreamReader sr = new StreamReader(ms);
            int size = 0;
            string[] arr = null;
            string tmp = string.Empty;
            List<double> temp_1row_data = new List<double>();
            while (!sr.EndOfStream)
            {
                tmp = sr.ReadLine();
                arr = tmp.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string s in arr)
                {
                    temp_1row_data.Add(double.Parse(s));
                    size++;
                }
            }
            sr.Close();
            ms.Close();

            int size2 = size / 2;
            List<double> lc = new List<double>();
            List<double> lc2 = new List<double>();
            for (int i = 0; i < size2; i++)
            {
                lc.Add(temp_1row_data[i * 2]);
                lc2.Add(temp_1row_data[i * 2 + 1]);
            }
            tdata.Add(lc);
            tdata.Add(lc2);
            return tdata;
        }

        public List<List<int>> GetMatrix_int(String str)
        {
            List<List<int>> tdata = new List<List<int>>();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str));
            StreamReader sr = new StreamReader(ms);
            int cols = 0;
            int rows = 0;
            string[] arr = null;
            string tmp = string.Empty;
            while (!sr.EndOfStream)
            {
                cols = 0;
                tmp = sr.ReadLine();
                arr = tmp.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                List<int> lc = new List<int>();
                foreach (string s in arr)
                {
                    lc.Add(int.Parse(s));
                    cols++;
                }
                rows++;
                tdata.Add(lc);

            }
            sr.Close();
            ms.Close();

            return tdata;
        }

        public List<int> GetArray_Index(String str)
        {
            List<int> tdata = new List<int>();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str));
            StreamReader sr = new StreamReader(ms);

            string[] arr = null;
            string tmp = string.Empty;

            tmp = sr.ReadLine();
            arr = tmp.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string s in arr)
            {
                tdata.Add(int.Parse(s));
            }

            sr.Close();
            ms.Close();

            return tdata;
        }

        public List<double> GetArray_Double(String str)
        {
            List<double> tdata = new List<double>();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str));
            StreamReader sr = new StreamReader(ms);

            string[] arr = null;
            string tmp = string.Empty;

            tmp = sr.ReadLine();
            arr = tmp.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string s in arr)
            {
                tdata.Add(double.Parse(s));
            }

            sr.Close();
            ms.Close();

            return tdata;
        }

        public List<List<double>> Transpose(List<List<double>> mat)
        {
            List<List<double>> rt = new List<List<double>>();
            int ir, ic = 0;
            ir = mat.Count();
            for (int i = 0; i < ir; i++)
            {
                if (i == 0)
                {
                    ic = mat[0].Count();
                    for (int j = 0; j < ic; j++)
                    {
                        List<double> t = new List<double>();
                        for (int k = 0; k < ir; k++)
                            t.Add(0.0); //rt의 열 갯수 만큼 추가
                        rt.Add(t);  //rt의 행 갯수 만큼 추가
                    }
                }
                for (int j = 0; j < ic; j++)
                    rt[j][i] = mat[i][j];
            }
            return rt;
        }

        public List<List<double>> GetMatrixFromCalibrationImage(string str)
        {
            List<List<double>> tdata = new List<List<double>>();
            MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str));
            StreamReader sr = new StreamReader(ms);
            int cols = 0;
            int rows = 0;
            string[] arr = null;
            string tmp = string.Empty;
            while (!sr.EndOfStream)
            {
                cols = 0;
                tmp = sr.ReadLine();
                arr = tmp.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                List<double> lc = new List<double>();
                foreach (string s in arr)
                {
                    lc.Add(double.Parse(s));
                    cols++;
                }

                rows++;
                tdata.Add(lc);
            }
            sr.Close();
            ms.Close();

            return tdata;
        }

        /*
         * 설명 : Mark를 1개만 찾았을 때 Align 하기 (찾은 Mark를 카메라의 중심점으로 UVW를 이동)
         * 변수 : indCam    - [in]  Mark 찾은 카메라의 번호
         *        impos     - [in]  Mark 찾은 이미지의 위치
         *        cmd       - [out] UVW 이동량
         * 출력 : None
         */

        public void OneMarkAlign(List<int> indCam, List<double> cmd)
        {
            string strTest;
            string strMotionCenter, strMotionPoint;
            double dImgWidth = 2448;
            double dImgHeight = 2048;
            double dPixelResol = 3.45;
            double dMotionX, dMotionY;
            double[] xyt = new double[3];

            List<List<double>> matCenter = new List<List<double>>();
            List<List<double>> matImage = new List<List<double>>();

            //찾은 Mark의 카메라가 1번일 경우 (Cam #1 : 2배율 / Cam #2,3,4 : 4배율)
            if (indCam[0] == 0)  dPixelResol /= 2;
            else                dPixelResol /= 4;

            strTest = String.Format("pixel resol : {0}", dPixelResol);
            MessageBox.Show(strTest);



            string strImgCenter = string.Format("{0}, {1}", dImgWidth / 2, dImgHeight / 2);

            strMotionCenter     = GetRealPosition(indCam[0], strImgCenter);
            strMotionPoint      = GetRealPosition(indCam[0], AlignParam[pMain.pfAlignCore.AlignStageNo].CurrentImageData);

            matCenter = GetMatrix2x(strMotionCenter);
            matImage = GetMatrix2x(strMotionPoint);

            dMotionX = matCenter[0][0] - matImage[0][0];
            dMotionY = matCenter[1][0] - matImage[1][0];

            //이동량을 mm 인지 um 인지 확인해서 동작해야 한다.
            xyt[0] = dMotionX;
            xyt[1] = dMotionY;
            xyt[2] = 0;
            cmd = pMain.cAlignCore.GetInverseStageData(xyt);
        }











        // 속성
        public int TotalStageNo { get { return mintTotalStageNo; } set { mintTotalStageNo = value; } }
        public CStruct.AlignParam[] AlignParam { get { return mstAlignParam; } set { mstAlignParam = value; } }
        public double AlignXYAccuracy { get { return mdblAlignXYAccuracy; } set { mdblAlignXYAccuracy = value; } }
        public double AlignThAccuracy { get { return mdblAlignThAccuracy; } set { mdblAlignThAccuracy = value; } }
        public int SpecAlignRetry { get { return mintSpecAlignRetry; } set { mintSpecAlignRetry = value; } }
        public int CurAlignRetry { get { return mintCurAlignRetry; } set { mintCurAlignRetry = value; } }
        public double CalMotionLimitX1 { get { return mdblCalMotionLimitX1; } set { mdblCalMotionLimitX1 = value; } }
        public double CalMotionLimitX2 { get { return mdblCalMotionLimitX2; } set { mdblCalMotionLimitX2 = value; } }
        public double CalMotionLimitY1 { get { return mdblCalMotionLimitY1; } set { mdblCalMotionLimitY1 = value; } }
        public double CalMotionLimitY2 { get { return mdblCalMotionLimitY2; } set { mdblCalMotionLimitY2 = value; } }
        public double CalOffsetX { get { return mdblCalOffsetX; } set { mdblCalOffsetX = value; } }
        public double CalOffsetY { get { return mdblCalOffsetY; } set { mdblCalOffsetY = value; } }
        public double CalOffsetT { get { return mdblCalOffsetT; } set { mdblCalOffsetT = value; } }
        public double StageMoveLimitX1 { get { return mdblStageMoveLimitX1; } set { mdblStageMoveLimitX1 = value; } }
        public double StageMoveLimitX2 { get { return mdblStageMoveLimitX2; } set { mdblStageMoveLimitX2 = value; } }
        public double StageMoveLimitY1 { get { return mdblStageMoveLimitY1; } set { mdblStageMoveLimitY1 = value; } }
        public double StageMoveLimitY2 { get { return mdblStageMoveLimitY2; } set { mdblStageMoveLimitY2 = value; } }
        public int[] CalGlassScoreLimit { get { return mintCalGlassScoreLimit; } set { mintCalGlassScoreLimit = value; } }
        public int[] AlignGlassScoreLimit { get { return mintAlignGlassScoreLimit; } set { mintAlignGlassScoreLimit = value; } }
        public int AlignMovingDelay { get { return mintAlignMovingDelay; } set { mintAlignMovingDelay = value; } }

    }
}
