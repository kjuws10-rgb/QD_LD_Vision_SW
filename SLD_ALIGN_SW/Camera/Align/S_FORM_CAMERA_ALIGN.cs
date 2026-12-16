using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using HalconDotNet;
using Obj_Global;
using Obj_SubGUI;
using Obj_Log;
using Obj_Timer;
using System.Diagnostics;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_CAMERA_ALIGN : Form
    {
        public MainControl pMain;

        private CTimer cTimer;                                                     // Timer Class
        private CCameraAlign cCamera;
        private S_FORM_CAMERA_ALIGN_MODEL_CREATE fCameraModelCreate;
        private S_FORM_CAMERA_ALIGN_PARAM fCameraParam;
        private S_FORM_CAMERA_ALIGN_LIGHT fACameraLight;


        private CIni cFileIni;
        private CStruct.MatchResult[] mMatchDataResult = new CStruct.MatchResult[CVar.ALIGN_MARK_COUNT];
        public string GLASS_MODEL_PATH;

        // Halcon변수
        private HObject mhoModelXLDc;												// 카메라에서 모델 윤곽 마스크 ● GLASS  (추가)
        private HTuple mhvWindowHandle;                                             // 할콘윈도우 디스플레이 핸들
        private HSmartWindowControl mhoWindowDisplay = new HSmartWindowControl();
        private HTuple mhvGlassRot = 0.0;							                // GLASS 각도(X축 기준)
        private HTuple mhvImageWidth = 0;						                    // 화상 폭
        private HTuple mhvImageHeight = 0;                                          // 화상 높이
        private HTuple mhvImageMean = 0;						                    // Gray Value 평균 값
        private HTuple mhvImageDev = 0;						                        // Gray Value 편차

        private double[,] mdblDispPos = new double[2, 2];                           // 화상 확대 표시
        private const int UP_LEFT = 0;							                    // 표시 범위 위 왼쪽
        private const int DOWN_RIGHT = 1;							                // 表표시 범위 우하
        private const int ROW = 0;							                        // 표시 범위 Row
        private const int COL = 1;							                        // 표시 범위 Col
        private double mdblProcessTime;
        private CEnum.eCAMMODE meCamMode;                                           // Align or Review

        private HObject mhoMarkCenterCross, mhxCenterModelXLDAffine;
        
        public S_FORM_CAMERA_ALIGN(MainControl mc, int camno, CEnum.eCAMMODE mode)
        {
            InitializeComponent();
            pMain = mc;
			cFileIni = new CIni("Camera");
            meCamMode = mode;
            mhoWindowDisplay = hCamDisplay;
            this.cmnCameraTool.Text = "CAMERA" + camno + " MARK MODEL SET";

            try
            {
                mhvWindowHandle = mhoWindowDisplay.HalconWindow;
                this.MouseWheel += mhoWindowDisplay.HSmartWindowControl_MouseWheel;
            }
            catch (Exception)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Halcon", "Halcon License key is invalied", "", ALARM_TYPE.ABORT);
            }

            cCamera = new CCameraAlign(this, mhvWindowHandle, camno);
            cTimer = new CTimer();
            ReadParam();
            string strDirectoryLog = Application.StartupPath + "\\Camera";
            string strDirectorySaveImageLog = CVar.PathVariable.LogRootPath + "ImageLog\\Camera" + cCamera.CamNo + "\\";

            // 이미지 저장 디렉토리 없을 시 폴더생성
            if (!Directory.Exists(strDirectorySaveImageLog))
            {
                Directory.CreateDirectory(strDirectorySaveImageLog);
            }

            // 카메라 파라미터 관련 디렉토리 없을 시 폴더 생성
            string strPath = String.Format("\\Camera{0}", cCamera.CamNo);
            GLASS_MODEL_PATH = strDirectoryLog + strPath + "\\Glass\\";
            FileInfo[] filelist;
            List<CStruct.ModelList> modelList;
            // 단순 분리목적의 카메라 폴더 생성
            if (!Directory.Exists(strDirectoryLog + strPath))
            {
                Directory.CreateDirectory(strDirectoryLog + strPath);
            }


            if (!Directory.Exists(GLASS_MODEL_PATH))
            {
                Directory.CreateDirectory(GLASS_MODEL_PATH);
                Directory.CreateDirectory(GLASS_MODEL_PATH + "Gray\\");
                Directory.CreateDirectory(GLASS_MODEL_PATH + "Shape\\");
            }
            try
            {
                // Gray매칭 관련 파일 검색
                filelist = FileSearch(GLASS_MODEL_PATH + "Gray", "*.ncm");
                modelList = new List<CStruct.ModelList>();
                for (int i = 0; i < filelist.Length; i++)
                {
                    CStruct.ModelList data = new CStruct.ModelList();
                    data.ModelName = filelist[i].Name.Replace(".ncm", "");
                    data.ModelPath = filelist[i].DirectoryName;
                    data.ModelParam.MatchType = CEnum.eMATCHTYPE.GRAY;
                    data.ModelParam.MinAngle = double.Parse(cFileIni.Get("Model Parameters", "MinAngle", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.MaxAngle = double.Parse(cFileIni.Get("Model Parameters", "MaxAngle", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.Metric = cFileIni.Get("Model Parameters", "Metric", data.ModelPath + "\\" + data.ModelName + ".ini");
                    switch (cFileIni.Get("Model Parameters", "BackImage", data.ModelPath + "\\" + data.ModelName + ".ini"))
                    {
                        case "WHITE":
                            data.ModelParam.BackImage = CEnum.eBACKGROUND.WHITE;
                            break;
                        case "BLACK":
                            data.ModelParam.BackImage = CEnum.eBACKGROUND.BLACK;
                            break;
                    }
                    data.ModelParam.ModelDrawing.SizeX = double.Parse(cFileIni.Get("Glass Model Drawing", "SizeX", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.SizeY = double.Parse(cFileIni.Get("Glass Model Drawing", "SizeY", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.Depth = double.Parse(cFileIni.Get("Glass Model Drawing", "Depth", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.Boader = double.Parse(cFileIni.Get("Glass Model Drawing", "Boader", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.PixelResolution = double.Parse(cFileIni.Get("Glass Model Drawing", "PixelResolution", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.ModelingCount = int.Parse(cFileIni.Get("Glass Model Drawing", "ModelingCount", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.Ratio = int.Parse(cFileIni.Get("Glass Model Drawing", "Ratio", data.ModelPath + "\\" + data.ModelName + ".ini"));

                    data.ModelParam.ModelFinding.MinScore = double.Parse(cFileIni.Get("Gray Model Finding", "MinScore", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.MaxOverlap = double.Parse(cFileIni.Get("Gray Model Finding", "MaxOverlap", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.NumLevels = int.Parse(cFileIni.Get("Gray Model Finding", "NumLevels", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.SubPixel = cFileIni.Get("Gray Model Finding", "SubPixel", data.ModelPath + "\\" + data.ModelName + ".ini");
                    data.ModelParam.ModelFinding.Mult = double.Parse(cFileIni.Get("Gray Model Finding", "Mult", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.MultOption = Boolean.Parse(cFileIni.Get("Gray Model Finding", "MultOption", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    modelList.Add(data);
                }
                // mask 모델리스트에서 gray에 해당하는 부분추가
                cCamera.GlassModelList.Add(modelList);

                // shape매칭 관련 파일 검색
                filelist = FileSearch(GLASS_MODEL_PATH + "Shape", "*.shm");
                modelList = new List<CStruct.ModelList>();
                for (int i = 0; i < filelist.Length; i++)
                {
                    CStruct.ModelList data = new CStruct.ModelList();
                    data.ModelName = filelist[i].Name.Replace(".shm", "");
                    data.ModelPath = filelist[i].DirectoryName;
                    data.ModelParam.MatchType = CEnum.eMATCHTYPE.SHAPE;
                    data.ModelParam.MinAngle = double.Parse(cFileIni.Get("Model Parameters", "MinAngle", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.MaxAngle = double.Parse(cFileIni.Get("Model Parameters", "MaxAngle", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.MinScale = double.Parse(cFileIni.Get("Model Parameters", "MinScale", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.MaxScale = double.Parse(cFileIni.Get("Model Parameters", "MaxScale", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ConstratMin = int.Parse(cFileIni.Get("Model Parameters", "ConstratMin", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.Constrat = int.Parse(cFileIni.Get("Model Parameters", "Constrat", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ContrastAuto = Boolean.Parse(cFileIni.Get("Model Parameters", "ContrastAuto", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ContrastMinAuto = Boolean.Parse(cFileIni.Get("Model Parameters", "ContrastMinAuto", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.Metric = cFileIni.Get("Model Parameters", "Metric", data.ModelPath + "\\" + data.ModelName + ".ini");
                    switch (cFileIni.Get("Model Parameters", "BackImage", data.ModelPath + "\\" + data.ModelName + ".ini"))
                    {
                        case "WHITE":
                            data.ModelParam.BackImage = CEnum.eBACKGROUND.WHITE;
                            break;
                        case "BLACK":
                            data.ModelParam.BackImage = CEnum.eBACKGROUND.BLACK;
                            break;
                    }
                    data.ModelParam.ModelDrawing.SizeX = double.Parse(cFileIni.Get("Glass Model Drawing", "SizeX", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.SizeY = double.Parse(cFileIni.Get("Glass Model Drawing", "SizeY", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.Depth = double.Parse(cFileIni.Get("Glass Model Drawing", "Depth", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.Boader = double.Parse(cFileIni.Get("Glass Model Drawing", "Boader", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.PixelResolution = double.Parse(cFileIni.Get("Glass Model Drawing", "PixelResolution", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.ModelingCount = int.Parse(cFileIni.Get("Glass Model Drawing", "ModelingCount", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelDrawing.Ratio = int.Parse(cFileIni.Get("Glass Model Drawing", "Ratio", data.ModelPath + "\\" + data.ModelName + ".ini"));

                    data.ModelParam.ModelFinding.MinScore = double.Parse(cFileIni.Get("Shape Model Finding", "MinScore", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.MaxOverlap = double.Parse(cFileIni.Get("Shape Model Finding", "MaxOverlap", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.NumLevels = int.Parse(cFileIni.Get("Shape Model Finding", "NumLevels", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    data.ModelParam.ModelFinding.SubPixel = cFileIni.Get("Shape Model Finding", "SubPixel", data.ModelPath + "\\" + data.ModelName + ".ini");
                    data.ModelParam.ModelFinding.Greediness = double.Parse(cFileIni.Get("Shape Model Finding", "Greediness", data.ModelPath + "\\" + data.ModelName + ".ini"));
                    modelList.Add(data);
                }
                // mask 모델리스트에서 shape에 해당하는 부분추가
                cCamera.GlassModelList.Add(modelList);
            }
            catch
            {
                String strCam = String.Format("{0}", camno);
                ////fAlarm.pfAlarm.SaveAlarm("S_FORM_CAMERA 생성자", "CAM NUM: " + strCam + " 모델파일이 없습니다.", "모델등록을 해주세요", ALARM_TYPE.WARNING);
            }
            if (!cCamera.InitializeFG())
            {
                // 카메라 관련 폼 생성
                fCameraModelCreate = new S_FORM_CAMERA_ALIGN_MODEL_CREATE(this);
                fCameraParam = new S_FORM_CAMERA_ALIGN_PARAM(this);
                fACameraLight = new S_FORM_CAMERA_ALIGN_LIGHT(this);
            }
            else
            {
                // 카메라 관련 폼 생성
                fCameraModelCreate = new S_FORM_CAMERA_ALIGN_MODEL_CREATE(this);
                fCameraParam = new S_FORM_CAMERA_ALIGN_PARAM(this);
                fACameraLight = new S_FORM_CAMERA_ALIGN_LIGHT(this);
            }
            //화면 표시 설정
            mhoWindowDisplay.SetFullImagePart();
            HWindowInit();
            this.timerDataUpdate.Enabled = true;
        }
        public S_FORM_CAMERA_ALIGN(int camno)
        {
            InitializeComponent();
            mhoWindowDisplay = hCamDisplay;

            try
            {
                mhvWindowHandle = mhoWindowDisplay.HalconWindow;
                this.MouseWheel += mhoWindowDisplay.HSmartWindowControl_MouseWheel;
            }
            catch (Exception)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Halcon", "Halcon License key is invalied", "", ALARM_TYPE.ABORT);
            }

            // 기준사이즈 확인
            System.Drawing.Size reviewframesize = new System.Drawing.Size(468, 370);    // Log Viewer 판넬 사이즈 고정
            System.Drawing.Size formsize = reviewframesize;

            // 카메라 폼 전체 사이즈를 Panel사이즈에 맞춰 조절
            this.Size = formsize;
            // 카메라 이미지에 해당하는 사이즈 조절
            System.Drawing.Size imgsize = new System.Drawing.Size(formsize.Width, formsize.Height);   // 140사이즈는 고정 제외시켜줘야함 (이미지 결과값 창)
            mhoWindowDisplay.Size = imgsize;
            // 이미지 결과창의 사이즈 및 위치 변경
            System.Drawing.Point imgresult = new Point(0, 0);
            plCamResult.Location = imgresult;
            System.Drawing.Size ressize = new System.Drawing.Size(0, 0);
            plCamResult.Size = ressize;
            plCamResult.Visible = false;

            //화면 표시 설정
            mhoWindowDisplay.SetFullImagePart();
        }
        public void DeInitialize()
        {
            //fCameraModelCreate.DeInitialize();
        }
        private void ReadParam()
        {
            try
            {
                
                string section, sectionsub = "";

                //카메라 공통 정보 Read (Common)
                section = String.Format("COMMON");
                
                cCamera.LiveInterval            = Int32.Parse(cFileIni.Get(section      , "LiveInterval"        , CVar.PathVariable.CAMERA_INI).ToString());  // 카메라 Live Interval
                // 카메라 기본 정보 (Width, Height)
                cCamera.ImageWidth              = Int32.Parse(cFileIni.Get(section      , "ImageWidth"          , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.ImageHeight             = Int32.Parse(cFileIni.Get(section      , "ImageHeight"         , CVar.PathVariable.CAMERA_INI).ToString());

                pMain.fAlign.ProcessAfterLive   = Boolean.Parse(cFileIni.Get(section    , "ProcessAfterLive"    , CVar.PathVariable.CAMERA_INI).ToString());
                pMain.fAlign.CamCenterLine      = Boolean.Parse(cFileIni.Get(section    , "CamCenterLine"       , CVar.PathVariable.CAMERA_INI).ToString());
                pMain.fAlign.CamAutoLightProcess= Boolean.Parse(cFileIni.Get(section    , "CamAutoLightProcess" , CVar.PathVariable.CAMERA_INI).ToString());
                pMain.fAlign.SaveOriginImageLog = Boolean.Parse(cFileIni.Get(section    , "SaveOriginImageLog"  , CVar.PathVariable.CAMERA_INI).ToString());
                pMain.fAlign.SaveDumpImageLog   = Boolean.Parse(cFileIni.Get(section    , "SaveDumpImageLog"    , CVar.PathVariable.CAMERA_INI).ToString());

                pMain.fAlign.MarkInspRepeatCnt  = Int32.Parse(cFileIni.Get(section      , "MarkInspRepeat"      , CVar.PathVariable.CAMERA_INI).ToString());
                

                //카메라 별 정보 Read (Camera #1 ~ #4)
                sectionsub = String.Format("CAMERA{0}", cCamera.CamNo);
                cCamera.FgCamPort           = cFileIni.Get(sectionsub, "FgCamPort", CVar.PathVariable.CAMERA_INI);
                cCamera.GlassSetModelName   = cFileIni.Get(sectionsub, "GlassSetModelName", CVar.PathVariable.CAMERA_INI).ToString();
                cCamera.GlassMatchType      = cFileIni.Get(sectionsub, "GlassMatchType", CVar.PathVariable.CAMERA_INI).ToString();
                cCamera.FgEnable            = Boolean.Parse(cFileIni.Get(sectionsub , "FgEnable"        , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.ImageRot            = Boolean.Parse(cFileIni.Get(sectionsub , "ImageRot"        , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.ImageMirrorRow      = Boolean.Parse(cFileIni.Get(sectionsub , "MirrorRow"       , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.ImageMirrorCol      = Boolean.Parse(cFileIni.Get(sectionsub , "MirrorCol"       , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.SaveImageMaxNo      = Int32.Parse(cFileIni.Get(sectionsub   , "SaveImageMaxNo"  , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.SaveImageNo         = Int32.Parse(cFileIni.Get(sectionsub   , "SaveImageNo"     , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.Exposure            = Int32.Parse(cFileIni.Get(sectionsub   , "Exposure"        , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.Gain                = double.Parse(cFileIni.Get(sectionsub  , "Gain"            , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.Gamma               = double.Parse(cFileIni.Get(sectionsub  , "Gamma"           , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.Rate                = Int32.Parse(cFileIni.Get(sectionsub   , "FrameRate"       , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.SpotLight           = Int32.Parse(cFileIni.Get(sectionsub   , "SpotLight"       , CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.RingLight           = Int32.Parse(cFileIni.Get(sectionsub   , "RingLight"       , CVar.PathVariable.CAMERA_INI).ToString());
            }
            catch (Exception eReadParam)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + cCamera.CamNo, "Camera.ini ReadParam Error.", eReadParam.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
        }
        public void HWindowInit()
        {
            double w = 0.0;
            double p = 0.0;

            p = (double)cCamera.ImageHeight / (double)cCamera.ImageWidth;
            w = (cCamera.ImageHeight - ((double)cCamera.ImageWidth * p)) / 2;
            HOperatorSet.SetPart(mhvWindowHandle, w, 0, cCamera.ImageHeight - w, cCamera.ImageWidth - 1);

            mhvImageWidth   = cCamera.ImageWidth;
            mhvImageHeight  = cCamera.ImageHeight;
        }

        public void DispMarkCenterLine()
        {
            double dblCenterRow;
            double dblCenterCol;
             

            mdblDispPos[UP_LEFT, ROW] = 0;                                  //줌표시 배율 초기화
            mdblDispPos[UP_LEFT, COL] = 0;
            mdblDispPos[DOWN_RIGHT, ROW] = cCamera.ImageHeight;
            mdblDispPos[DOWN_RIGHT, COL] = cCamera.ImageWidth;

            HOperatorSet.GenEmptyObj(out mhoMarkCenterCross);
            HOperatorSet.GenEmptyObj(out mhxCenterModelXLDAffine);

            dblCenterRow = ((double)mdblDispPos[DOWN_RIGHT, ROW] + (double)mdblDispPos[UP_LEFT, ROW]) * 0.5;
            dblCenterCol = ((double)mdblDispPos[DOWN_RIGHT, COL] + (double)mdblDispPos[UP_LEFT, COL]) * 0.5;

            //fCamera.ACameraCtrl.ImageRotateValue
            //cCamera.ImageRotateValue

            if ((cCamera.ImageRotateValue > 45.0 && cCamera.ImageRotateValue < 135.0) || (cCamera.ImageRotateValue > 225.0 && cCamera.ImageRotateValue < 315.0))
            {
                dblCenterRow = cCamera.ImageWidth / 2.0;
                dblCenterCol = cCamera.ImageHeight / 2.0;
            }
            else
            {
                dblCenterRow = cCamera.ImageHeight / 2.0;
                dblCenterCol = cCamera.ImageWidth / 2.0;
            }
            HOperatorSet.GenCrossContourXld(out mhoMarkCenterCross, dblCenterRow, dblCenterCol, 10000, 0);

            HOperatorSet.SetColor(mhvWindowHandle, "cyan");
            HOperatorSet.DispObj(mhoMarkCenterCross, mhvWindowHandle);
            mhoMarkCenterCross.Dispose();
        }

        private void hCamDisplay_Click(object sender, EventArgs e)
        {
            this.mhoWindowDisplay.Focus();
        }

        public void DispImage()
        {
            try
            {
                if (!pMain.fMain.fInitSetting.SimMode)
                    HOperatorSet.DispObj(cCamera.Image, mhvWindowHandle);    // 화상의 표시
                GetGrayMean();
            }
            catch (Exception)
            {

            }
        }

        public void GetGrayMean()
        {
            HTuple hvWidth, hvHeight;
            HObject hoROI = null;
            HOperatorSet.GetImageSize(cCamera.Image, out hvWidth, out hvHeight);
            HOperatorSet.GenRectangle1(out hoROI, 0, 0, hvHeight, hvWidth);
            HOperatorSet.Intensity(hoROI, cCamera.Image, out mhvImageMean, out mhvImageDev);
            Invoke((MethodInvoker)delegate()
            {
                this.tbImgIntensity.Text = ((double)mhvImageMean).ToString("f3");
            });
        }

        // out값은 실제 측정된 결과를 내부적으로 다시 사용하기 위해 쓰는 변수
        public bool StartMeasureCamera(CStruct.AlignTeachInfo info,  out CStruct.MatchResult[] result)
        {
            //bool bReturn = false;
            try
            {
                long lngTimeStart = 0;                      // 시간 계측 개시
                //double dblCamBaseAngle = 0.0;               // 카메라 기준 각
                //int iRet = 0;
                // [0] : 타겟, [1] : 얼라인 마크, [2]... : 기타 마크
                

                // 시간 계측 개시
                lngTimeStart = cTimer.GetTimeNow();

                if (info.AlignMarkType.ToString() == info.TargetInfo.ToString())
                {
                    ////fAlarm.pfAlarm.SaveAlarm("얼라인 설정 에러", "타겟과 얼라인 마크가 동일합니다.", "", ALARM_TYPE.ABORT);
                    result = mMatchDataResult;
                    return false;
                }
                
                switch (info.TargetInfo)
                {
                    case CEnum.eALIGNMODELTYPE.FOV:
                        // 타겟이 되는 결과에 대해 데이터 저장(FOV는 바로 저장)
                        mMatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Col = (mhvImageWidth / 2).I;
                        mMatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].Row = (mhvImageHeight / 2).I;
                        //mMatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET].FindMark = 1;
                        break;

                    case CEnum.eALIGNMODELTYPE.GLASS:
                        fCameraModelCreate.SetModelFind(CEnum.eALIGNMODELTYPE.GLASS);
                        // 타겟이 되는 결과에 대해 데이터 저장
                        mMatchDataResult[(int)CEnum.eALIGNMARKTYPE.TARGET] = fCameraModelCreate.AppliedSelectModel[(int)info.TargetInfo].MatchResult;
                        break;

                    case CEnum.eALIGNMODELTYPE.NONE:
                        break;
                }
                
                switch (info.AlignMarkType)
                {
                    case CEnum.eALIGNMODELTYPE.GLASS:
                        fCameraModelCreate.SetModelFind(CEnum.eALIGNMODELTYPE.GLASS);
                        // 얼라인 마크가 되는 결과에 대해 데이터 저장
                        mMatchDataResult[(int)CEnum.eALIGNMARKTYPE.ALIGNMARK] = fCameraModelCreate.AppliedSelectModel[(int)info.AlignMarkType].MatchResult;
                        break;

                    case CEnum.eALIGNMODELTYPE.NONE:
                        break;
                }

                int passcount = 0;
                // 실제 찾아야할 마크 카운트개수를 확인 NONE일 경우 전체 카운트에서 해당 횟수만큼 빼줌
                if (info.TargetInfo == CEnum.eALIGNMODELTYPE.NONE)
                    passcount++;
                if (info.AlignMarkType == CEnum.eALIGNMODELTYPE.NONE)
                    passcount++;

                int iMarkResultCount = 0;
                for (int i = 0; i < mMatchDataResult.Length - passcount; i++)
                {
                    iMarkResultCount += mMatchDataResult[i].FindMark;
                }

                // 해당카메라에서 찾아야할 마크개수를 모두 찾을 경우 true
                if (iMarkResultCount == info.MarkCountInCamera)
                    cCamera.MarkFindFlag = true;
                else
                    cCamera.MarkFindFlag = false;

                //  시간 계측 종료 실행 시간
                Invoke((MethodInvoker)delegate()
                {
                    mdblProcessTime = cTimer.GetTimeNow() - lngTimeStart;
                    this.tbImgProcessTime.Text = mdblProcessTime.ToString() + "ms";
                });
                result = mMatchDataResult;
                return true;
            }
            catch
            {
                result = mMatchDataResult;
                ////fAlarm.pfAlarm.SaveAlarm("마크 측정 실패", "마크찾기 파라미터를 확인해주세요.", "", ALARM_TYPE.ABORT);
                return false;
            }

        }

        //public bool CheckGlassDirection()
        //{
        //    bool bReturn = false;
        //    try
        //    {
        //        // Cross 마크 좌표결과
        //        CStruct.ModelList GlassModel = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eMODELTYPE.GLASS];
        //        // Direction 마크 좌표결과
        //        CStruct.ModelList SquareModel = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eMODELTYPE.SQR];
        //
        //        if (GlassModel.MatchResult.Col > SquareModel.MatchResult.Col)
        //        {
        //            return bReturn = false;
        //        }
        //        bReturn = true;
        //        return bReturn;
        //    }
        //    catch
        //    {
        //        //fAlarm.pfAlarm.SaveAlarm("Camera" + cCamera.CamNo, "찾은 마크정보가 없습니다", "", ALARM_TYPE.WARNING);
        //        return false;
        //    }
        //}

        public void DispResult(CEnum.eALIGNMODELTYPE modeltype)
        {
            try
            {
                const double LEN_CROSS = 40.0;  // 중심 크로스의 길이
                int CheckScore = 0;
                HTuple hvRow = 0.0;     // 검출 Row
                HTuple hvCol = 0.0;     // 검출 Col
                HTuple hvAngle = 0.0;       // 검출 각도
                HTuple hvScale = 1.0;       // 검출 스케일

                //HObject hxModelXLDAffine;   // 모델 윤곽 아핀 변환
                //HTuple hvHomMat2DIdentity;                      // 아핀 변환 행렬
                //HTuple hvHomMat2DScale;                     // 아핀 변환 행렬 스케일
                //HTuple hvHomMat2DRotate;                        // 아핀 변환 행렬 회전
                //HTuple hvHomMat2DTranslate;                 // 아핀 변환 행렬 평행 이동
                HOperatorSet.SetDraw(mhvWindowHandle, "margin");
                CStruct.ModelList model;

                if (modeltype != CEnum.eALIGNMODELTYPE.FOV)
                {
                    model = fCameraModelCreate.AppliedSelectModel[(int)modeltype];
                    if (model.MatchResult.FindMark != 1)
                    {
                        ////fAlarm.pfAlarm.SaveAlarm("Camera" + cCamera.CamNo, "찾은 마크정보가 없습니다", "", ALARM_TYPE.WARNING);
                        return;
                    }
                }
                else
                    model = new CStruct.ModelList();

                // 검색 범위 표시 마크가 검출되고 있음을 조건
                // Mark는 찾았으나 도메인 범위 밖일 경우 도메인 표시...패스

                //MessageHDisplayFontSet(mhvWindowHandle, 15, "mono", "true", "false");
                //MessageHDisplay(mhvWindowHandle, "영역을 설정한 후 ROI Extraction 버튼을 눌러주세요.", "window", 0, 0, "black", "true");
                switch (modeltype)
                {
                    case CEnum.eALIGNMODELTYPE.FOV:
                        HOperatorSet.SetColor(mhvWindowHandle, "blue");
                        // 중심 마크+의 표시
                        HOperatorSet.DispCross(mhvWindowHandle, mhvImageHeight / 2, mhvImageWidth / 2, LEN_CROSS, 0);
                        MessageHDisplayFontSet(mhvWindowHandle, 15, "sans", "true", "false");
                        MessageHDisplay(mhvWindowHandle, "T", "image", mhvImageHeight / 2 + LEN_CROSS, mhvImageWidth / 2, "blue", "false");

                        // 마크 찾기 결과 표시
                        Invoke((MethodInvoker)delegate ()
                        {
                            tbTargetXPos.Text = (mhvImageWidth / 2).ToString();
                            tbTargetYPos.Text = (mhvImageHeight / 2).ToString();
                        });
                        break;

                    case CEnum.eALIGNMODELTYPE.GLASS:
                        HOperatorSet.SetColor(mhvWindowHandle, "red");
                        // 중심 마크+의 표시
                        HOperatorSet.DispCross(mhvWindowHandle, model.MatchResult.Row, model.MatchResult.Col, LEN_CROSS, 0);
                        MessageHDisplayFontSet(mhvWindowHandle, 15, "sans", "true", "false");
                        MessageHDisplay(mhvWindowHandle, "M", "image", model.MatchResult.Row + LEN_CROSS, model.MatchResult.Col, "red", "false");

                        // 마크 찾기 결과 표시
                        Invoke((MethodInvoker)delegate ()
                        {
                            this.tbAlignMarkXPos.Text   = model.MatchResult.Col.ToString("f3");
                            this.tbAlignMarkYPos.Text   = model.MatchResult.Row.ToString("f3");
                            this.tbAlignMarkScore.Text  = model.MatchResult.Score.ToString("f3");
                            switch (cCamera.CamNo)
                            {
                                case 1: CheckScore = (int)pMain.fAlign.numCam1GlassAlignScore.Value; break;
                                case 2: CheckScore = (int)pMain.fAlign.numCam2GlassAlignScore.Value; break;
                            }
                            if (model.MatchResult.Score < CheckScore)
                            {
                                this.tbAlignMarkScore.BackColor = Color.IndianRed;
                            }
                            else
                            {
                                this.tbAlignMarkScore.BackColor = Color.LawnGreen;
                            }
                        });
                        switch (model.ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY:
                                Invoke((MethodInvoker)delegate ()
                                {
                                    this.tbAlignMarkScale.Text = "1.000";
                                    this.tbAlignMarkMatch.Text = "Gray";
                                });
                                break;

                            case CEnum.eMATCHTYPE.SHAPE:
                                Invoke((MethodInvoker)delegate ()
                                {
                                    this.tbAlignMarkScale.Text = model.MatchResult.Scale.ToString("f3");
                                    this.tbAlignMarkMatch.Text = "Shape";
                                });
                                break;
                        }
                        break;
                }
            }
            catch
            {

            }

        }
        public void SaveErrorImage()
        {
            string strFileName;			// 화상 저장 파일명 오리지날 화상
            string strDirectoryName = "";
            string strImageName = "";
            string strsubsection = "";

            strsubsection = String.Format("CAMERA{0}", cCamera.CamNo);
            strDirectoryName = CVar.PathVariable.LogRootPath + "ErrorImage\\Camera" + cCamera.CamNo + "\\";

            // 디렉토리 없을 시 폴더생성
            if (!Directory.Exists(strDirectoryName))
            {
                Directory.CreateDirectory(strDirectoryName);
            }
            // 수정필요 KJW
            //strImageName = pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_MASK_RETRY_COUNT, CEnum.DATATYPE.STRING, 0).ToString();
            if (strImageName == "")
            {
                strImageName = "NoImageID";
            }

            try
            {
                // 마크찾기 실패 시 에러폴더에 이미지 저장 후 빠져나가기
                cCamera.SaveImageNo = Int32.Parse(cFileIni.Get(strsubsection, "SaveImageNo", CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.SaveImageNo += 1;
                if (cCamera.SaveImageNo > cCamera.SaveImageMaxNo)
                {
                    //최대 보존 매수의 확인 최대치를 넘으면 0으로 리셋 화상 파일은 덧쓰기 저장된다
                    cCamera.SaveImageNo = 1;
                }
                cFileIni.Set(strsubsection, "SaveImageNo", cCamera.SaveImageNo.ToString(), CVar.PathVariable.CAMERA_INI, false);

                strFileName = strDirectoryName + strImageName + "_ERROR_" + cCamera.SaveImageNo;
                HOperatorSet.WriteImage(cCamera.Image, "bmp", 0, strFileName);
                return;
            }
            catch
            {
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + cCamera.CamNo, "ImageName" + cCamera.SaveImageNo + " is failed", " ", ALARM_TYPE.ABORT);
            }
        }
        public void SaveImage(bool origin, bool dump)
        {
            string strFileName;			// 화상 저장 파일명 오리지날 화상
            string strDirectoryName = "";
            string strImageName = "";
            string strsubsection = "";

            strsubsection = String.Format("CAMERA{0}", cCamera.CamNo);
            strDirectoryName = CVar.PathVariable.LogRootPath + "ImageLog\\Camera" + cCamera.CamNo + "\\";

            // 디렉토리 없을 시 폴더생성
            if (!Directory.Exists(strDirectoryName))
            {
                Directory.CreateDirectory(strDirectoryName);
            }

            // 수정필요 KJW
            //strImageName = pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_MASK_RETRY_COUNT, CEnum.DATATYPE.STRING, 0).ToString();
            if (strImageName == "")
            {
                strImageName = "NoImageID";
            }

            // Snap만 할 경우는 원본이미지만 저장
            if (cCamera.CamProcessCtrl == CEnum.eCAMCTRL.SNAP)
            {
                cCamera.SaveImageNo = Int32.Parse(cFileIni.Get(strsubsection, "SaveImageNo", CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.SaveImageNo += 1;
                if (cCamera.SaveImageNo > cCamera.SaveImageMaxNo)
                {
                    //최대 보존 매수의 확인 최대치를 넘으면 0으로 리셋 화상 파일은 덧쓰기 저장된다
                    cCamera.SaveImageNo = 1;
                }
                cFileIni.Set(strsubsection, "SaveImageNo", cCamera.SaveImageNo.ToString(), CVar.PathVariable.CAMERA_INI, false);

                strFileName = strDirectoryName + strImageName + "_" + cCamera.SaveImageNo;
                HOperatorSet.WriteImage(cCamera.Image, "bmp", 0, strFileName);
                return;
            }

            if (!cCamera.MarkFindFlag)
            {
                strDirectoryName = CVar.PathVariable.LogRootPath + "ErrorImage\\Camera" + cCamera.CamNo + "\\";
            }
            
            // 디렉토리 없을 시 폴더생성
            if (!Directory.Exists(strDirectoryName))
            {
                Directory.CreateDirectory(strDirectoryName);
            }

            try
            {
                // 마크찾기 실패 시 에러폴더에 이미지 저장 후 빠져나가기
                if (!cCamera.MarkFindFlag)
                {
                    cCamera.SaveImageNo = Int32.Parse(cFileIni.Get(strsubsection, "SaveImageNo", CVar.PathVariable.CAMERA_INI).ToString());
                    cCamera.SaveImageNo += 1;
                    if (cCamera.SaveImageNo > cCamera.SaveImageMaxNo)
                    {
                        //최대 보존 매수의 확인 최대치를 넘으면 0으로 리셋 화상 파일은 덧쓰기 저장된다
                        cCamera.SaveImageNo = 1;
                    }
                    cFileIni.Set(strsubsection, "SaveImageNo", cCamera.SaveImageNo.ToString(), CVar.PathVariable.CAMERA_INI, false);

                    strFileName = strDirectoryName + strImageName + "_ERROR_" + cCamera.SaveImageNo;
                    HOperatorSet.WriteImage(cCamera.Image, "bmp", 0, strFileName);
                    return;
                }

                // 저장조건에서 원본, dump 둘다 false일 경우 빠져나가기
                if (origin == false && dump == false)
                {
                    return;
                }

                cCamera.SaveImageNo = Int32.Parse(cFileIni.Get(strsubsection, "SaveImageNo", CVar.PathVariable.CAMERA_INI).ToString());
                cCamera.SaveImageNo += 1;
                if (cCamera.SaveImageNo > cCamera.SaveImageMaxNo)
                {
                    //최대 보존 매수의 확인 최대치를 넘으면 0으로 리셋 화상 파일은 덧쓰기 저장된다
                    cCamera.SaveImageNo = 1;
                }
                cFileIni.Set(strsubsection, "SaveImageNo", cCamera.SaveImageNo.ToString(), CVar.PathVariable.CAMERA_INI, false);

                // 화상 저장 파일 이름 
                if (origin == true)
                {
                    strFileName = strDirectoryName + strImageName + "_" + cCamera.SaveImageNo;
                    HOperatorSet.WriteImage(cCamera.Image, "bmp", 0, strFileName);
                }
                    
                if (dump == true)
                {
                    strFileName = strDirectoryName + strImageName + "_dump_" + cCamera.SaveImageNo;
                    HOperatorSet.DumpWindow(mhvWindowHandle, "jpeg 100", strFileName);
                }
            }
            catch
            {
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + cCamera.CamNo, "ImageName" + cCamera.SaveImageNo + " is failed", " ", ALARM_TYPE.ABORT);
            }
        }

        private FileInfo[] FileSearch(string path, string type)
        {
            DirectoryInfo info = new DirectoryInfo(path);
            FileInfo[] ArrStrFile = info.GetFiles(type);
            return ArrStrFile;
        }
        public void MessageHDisplay(HTuple winhandle, HTuple msg, HTuple coord, HTuple row, HTuple col, HTuple color, HTuple box)
        {
            HTuple hvGenParamName = null, hvGenParamValue = null;
            HTuple hvColor_COPY_INP_TMP = color.Clone();
            HTuple hvColumn_COPY_INP_TMP = col.Clone();
            HTuple hvCoordSystem_COPY_INP_TMP = coord.Clone();
            HTuple hvRow_COPY_INP_TMP = row.Clone();

            //Convert the parameters for disp_text.
            if ((int)((new HTuple(hvRow_COPY_INP_TMP.TupleEqual(new HTuple()))).TupleOr(
                new HTuple(hvColumn_COPY_INP_TMP.TupleEqual(new HTuple())))) != 0)
            {

                return;
            }
            if ((int)(new HTuple(hvRow_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hvRow_COPY_INP_TMP = 12;
            }
            if ((int)(new HTuple(hvColumn_COPY_INP_TMP.TupleEqual(-1))) != 0)
            {
                hvColumn_COPY_INP_TMP = 12;
            }
            //
            //Convert the parameter Box to generic parameters.
            hvGenParamName = new HTuple();
            hvGenParamValue = new HTuple();
            if ((int)(new HTuple((new HTuple(box.TupleLength())).TupleGreater(0))) != 0)
            {
                if ((int)(new HTuple(((box.TupleSelect(0))).TupleEqual("false"))) != 0)
                {
                    //Display no box
                    hvGenParamName = hvGenParamName.TupleConcat("box");
                    hvGenParamValue = hvGenParamValue.TupleConcat("false");
                }
                else if ((int)(new HTuple(((box.TupleSelect(0))).TupleNotEqual("true"))) != 0)
                {
                    //Set a color other than the default.
                    hvGenParamName = hvGenParamName.TupleConcat("box_color");
                    hvGenParamValue = hvGenParamValue.TupleConcat(box.TupleSelect(0));
                }
            }
            if ((int)(new HTuple((new HTuple(box.TupleLength())).TupleGreater(1))) != 0)
            {
                if ((int)(new HTuple(((box.TupleSelect(1))).TupleEqual("false"))) != 0)
                {
                    //Display no shadow.
                    hvGenParamName = hvGenParamName.TupleConcat("shadow");
                    hvGenParamValue = hvGenParamValue.TupleConcat("false");
                }
                else if ((int)(new HTuple(((box.TupleSelect(1))).TupleNotEqual("true"))) != 0)
                {
                    //Set a shadow color other than the default.
                    hvGenParamName = hvGenParamName.TupleConcat("shadow_color");
                    hvGenParamValue = hvGenParamValue.TupleConcat(box.TupleSelect(1));
                }
            }
            //Restore default CoordSystem behavior.
            if ((int)(new HTuple(hvCoordSystem_COPY_INP_TMP.TupleNotEqual("window"))) != 0)
            {
                hvCoordSystem_COPY_INP_TMP = "image";
            }
            //
            if ((int)(new HTuple(hvColor_COPY_INP_TMP.TupleEqual(""))) != 0)
            {
                //disp_text does not accept an empty string for Color.
                hvColor_COPY_INP_TMP = new HTuple();
            }
            //
            HOperatorSet.DispText(winhandle, msg, hvCoordSystem_COPY_INP_TMP,
                hvRow_COPY_INP_TMP, hvColumn_COPY_INP_TMP, hvColor_COPY_INP_TMP, hvGenParamName,
                hvGenParamValue);

            return;
        }

        public void MessageHDisplayFontSet(HTuple winhandle, HTuple size, HTuple font, HTuple bold, HTuple slant)
        {
            HTuple hvOS = null, hvFonts = new HTuple();
            HTuple hvStyle = null, hvException = new HTuple(), hvAvailableFonts = null;
            HTuple hvFdx = null, hvIndices = new HTuple();
            HTuple hvFont_COPY_INP_TMP = font.Clone();
            HTuple hvSize_COPY_INP_TMP = size.Clone();

            HOperatorSet.GetSystem("operating_system", out hvOS);
            if ((int)((new HTuple(hvSize_COPY_INP_TMP.TupleEqual(new HTuple()))).TupleOr(
                new HTuple(hvSize_COPY_INP_TMP.TupleEqual(-1)))) != 0)
            {
                hvSize_COPY_INP_TMP = 16;
            }
            if ((int)(new HTuple(((hvOS.TupleSubstr(0, 2))).TupleEqual("Win"))) != 0)
            {
                //Restore previous behaviour
                hvSize_COPY_INP_TMP = ((1.13677 * hvSize_COPY_INP_TMP)).TupleInt();
            }
            if ((int)(new HTuple(hvFont_COPY_INP_TMP.TupleEqual("Courier"))) != 0)
            {
                hvFonts = new HTuple();
                hvFonts[0] = "Courier";
                hvFonts[1] = "Courier 10 Pitch";
                hvFonts[2] = "Courier New";
                hvFonts[3] = "CourierNew";
            }
            else if ((int)(new HTuple(hvFont_COPY_INP_TMP.TupleEqual("mono"))) != 0)
            {
                hvFonts = new HTuple();
                hvFonts[0] = "Consolas";
                hvFonts[1] = "Menlo";
                hvFonts[2] = "Courier";
                hvFonts[3] = "Courier 10 Pitch";
                hvFonts[4] = "FreeMono";
            }
            else if ((int)(new HTuple(hvFont_COPY_INP_TMP.TupleEqual("sans"))) != 0)
            {
                hvFonts = new HTuple();
                hvFonts[0] = "Luxi Sans";
                hvFonts[1] = "DejaVu Sans";
                hvFonts[2] = "FreeSans";
                hvFonts[3] = "Arial";
            }
            else if ((int)(new HTuple(hvFont_COPY_INP_TMP.TupleEqual("serif"))) != 0)
            {
                hvFonts = new HTuple();
                hvFonts[0] = "Times New Roman";
                hvFonts[1] = "Luxi Serif";
                hvFonts[2] = "DejaVu Serif";
                hvFonts[3] = "FreeSerif";
                hvFonts[4] = "Utopia";
            }
            else
            {
                hvFonts = hvFont_COPY_INP_TMP.Clone();
            }
            hvStyle = "";
            if ((int)(new HTuple(bold.TupleEqual("true"))) != 0)
            {
                hvStyle = hvStyle + "Bold";
            }
            else if ((int)(new HTuple(bold.TupleNotEqual("false"))) != 0)
            {
                hvException = "Wrong value of control parameter Bold";
                throw new HalconException(hvException);
            }
            if ((int)(new HTuple(slant.TupleEqual("true"))) != 0)
            {
                hvStyle = hvStyle + "Italic";
            }
            else if ((int)(new HTuple(slant.TupleNotEqual("false"))) != 0)
            {
                hvException = "Wrong value of control parameter Slant";
                throw new HalconException(hvException);
            }
            if ((int)(new HTuple(hvStyle.TupleEqual(""))) != 0)
            {
                hvStyle = "Normal";
            }
            HOperatorSet.QueryFont(winhandle, out hvAvailableFonts);
            hvFont_COPY_INP_TMP = "";
            for (hvFdx = 0; (int)hvFdx <= (int)((new HTuple(hvFonts.TupleLength())) - 1); hvFdx = (int)hvFdx + 1)
            {
                hvIndices = hvAvailableFonts.TupleFind(hvFonts.TupleSelect(hvFdx));
                if ((int)(new HTuple((new HTuple(hvIndices.TupleLength())).TupleGreater(0))) != 0)
                {
                    if ((int)(new HTuple(((hvIndices.TupleSelect(0))).TupleGreaterEqual(0))) != 0)
                    {
                        hvFont_COPY_INP_TMP = hvFonts.TupleSelect(hvFdx);
                        break;
                    }
                }
            }
            if ((int)(new HTuple(hvFont_COPY_INP_TMP.TupleEqual(""))) != 0)
            {
                throw new HalconException("Wrong value of control parameter Font");
            }
            hvFont_COPY_INP_TMP = (((hvFont_COPY_INP_TMP + "-") + hvStyle) + "-") + hvSize_COPY_INP_TMP;
            HOperatorSet.SetFont(winhandle, hvFont_COPY_INP_TMP);
            // dev_set_preferences(...); only in hdevelop

            return;
        }
        public void AutoCreateModel()
        {
            CStruct.ModelList model = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS];
            cCamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;

            Invoke((MethodInvoker)delegate ()
            {
                pMain.fMain.Enabled = false;
                fCameraModelCreate.TopLevel = true;
                fCameraModelCreate.ModelType = CEnum.eALIGNMODELTYPE.GLASS;
                fCameraModelCreate.MatchType = model.ModelParam.MatchType;
                switch (model.ModelParam.MatchType)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        fCameraModelCreate.lbDisplayName.Text = "[Camera#" + ACamera.CamNo + " Create Model Menu] ▶ Mask Gray Matching";
                        break;
                    case CEnum.eMATCHTYPE.SHAPE:
                        fCameraModelCreate.lbDisplayName.Text = "[Camera#" + ACamera.CamNo + " Create Model Menu] ▶ Mask Shape Matching";
                        break;
                }

                // 다이얼로그 위치 맞춰주기
                Point point = new Point();
                if (cCamera.CamNo == 1)
                {
                    point.X = 0; point.Y = 0;
                }
                else
                {
                    point.X = 500; point.Y = 0;
                }
                fCameraModelCreate.Location = point;
                fCameraModelCreate.panelAutoModeling.Visible = true;
                fCameraModelCreate.CurrentSelectModelList = model;      // 최초 팝업창 켜질 시에는 적용된 모델리스트가 현재 리스트가 되야함
                fCameraModelCreate.SetAutoCreateStartFlag = true;
                fCameraModelCreate.AutoDialogCloseFlag = true;
                fCameraModelCreate.ShowDialog(this);
            });
        }

        private void camParamSetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cCamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            pMain.fMain.Enabled = false;
            fCameraParam.TopLevel = true;
            fCameraParam.ReadParam();
            fCameraParam.ShowDialog(this);
        }
        
        private void glassgrayROICreateModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cCamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            pMain.fMain.Enabled = false;
            fCameraModelCreate.TopLevel = true;
            fCameraModelCreate.ModelType = CEnum.eALIGNMODELTYPE.GLASS;
            fCameraModelCreate.MatchType = CEnum.eMATCHTYPE.GRAY;
            fCameraModelCreate.ModelCreateType = CEnum.eMODELCREATETYPE.ROI;
            fCameraModelCreate.lbDisplayName.Text = "[Camera#" + ACamera.CamNo + " Create Model Menu] ▶ Glass Gray Matching";
            fCameraModelCreate.panelAutoModeling.Visible = false;

            fCameraModelCreate.ReadParam();
            fCameraModelCreate.CurrentSelectModelList = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS];      // 최초 팝업창 켜질 시에는 적용된 모델리스트가 현재 리스트가 되야함
            fCameraModelCreate.ShowDialog(this);
        }

        private void glassgrayDRAWCreateModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cCamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            pMain.fMain.Enabled = false;
            fCameraModelCreate.TopLevel = true;
            fCameraModelCreate.ModelType = CEnum.eALIGNMODELTYPE.GLASS;
            fCameraModelCreate.MatchType = CEnum.eMATCHTYPE.GRAY;
            fCameraModelCreate.ModelCreateType = CEnum.eMODELCREATETYPE.DRAW;
            fCameraModelCreate.lbDisplayName.Text = "[Camera#" + ACamera.CamNo + " Create Model Menu] ▶ Glass Gray Matching";
            fCameraModelCreate.panelAutoModeling.Visible = false;

            fCameraModelCreate.ReadParam();
            fCameraModelCreate.CurrentSelectModelList = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS];      // 최초 팝업창 켜질 시에는 적용된 모델리스트가 현재 리스트가 되야함
            fCameraModelCreate.ShowDialog(this);
        }

        private void glassshapeROICreateModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cCamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            pMain.fMain.Enabled = false;
            fCameraModelCreate.TopLevel = true;
            fCameraModelCreate.ModelType = CEnum.eALIGNMODELTYPE.GLASS;
            fCameraModelCreate.MatchType = CEnum.eMATCHTYPE.SHAPE;
            fCameraModelCreate.ModelCreateType = CEnum.eMODELCREATETYPE.ROI;
            fCameraModelCreate.lbDisplayName.Text = "[Camera#" + ACamera.CamNo + " Create Model Menu] ▶ Glass Shape Matching";
            fCameraModelCreate.panelAutoModeling.Visible = false;

            fCameraModelCreate.ReadParam();
            fCameraModelCreate.CurrentSelectModelList = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS];      // 최초 팝업창 켜질 시에는 적용된 모델리스트가 현재 리스트가 되야함
            fCameraModelCreate.ShowDialog(this);
        }
        private void glassshapeDRAWCreateModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cCamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            pMain.fMain.Enabled = false;
            fCameraModelCreate.TopLevel = true;
            fCameraModelCreate.ModelType = CEnum.eALIGNMODELTYPE.GLASS;
            fCameraModelCreate.MatchType = CEnum.eMATCHTYPE.SHAPE;
            fCameraModelCreate.ModelCreateType = CEnum.eMODELCREATETYPE.DRAW;
            fCameraModelCreate.lbDisplayName.Text = "[Camera#" + ACamera.CamNo + " Create Model Menu] ▶ Glass Shape Matching";
            fCameraModelCreate.panelAutoModeling.Visible = false;

            fCameraModelCreate.ReadParam();
            fCameraModelCreate.CurrentSelectModelList = fCameraModelCreate.AppliedSelectModel[(int)CEnum.eALIGNMODELTYPE.GLASS];      // 최초 팝업창 켜질 시에는 적용된 모델리스트가 현재 리스트가 되야함
            fCameraModelCreate.ShowDialog(this);
        }

        private void lightControlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                fACameraLight.ReadLightParam();
                fACameraLight.ShowDialog(this);
            }
            catch
            {
                ////fAlarm.pfAlarm.SaveAlarm("LightControl Function Error", "Comport Open is Failed", "", ALARM_TYPE.ABORT);
            }
            
        }
        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {
            Color color = new Color();
            string strCamMode = "";
            Color Statuscolor = new Color();
            string strCamStatus = "";
            switch (cCamera.CamProcessCtrl)
            {
                case CEnum.eCAMCTRL.READY:
                    color = Color.Yellow;
                    strCamMode = "Ready";
                    break;

                case CEnum.eCAMCTRL.LIVE:
                    color = Color.Green;
                    strCamMode = "LIVE";
                    Statuscolor = Color.Green;
                    strCamStatus = "Connected";
                    break;

                case CEnum.eCAMCTRL.STOP:
                    color = Color.DimGray;
                    strCamMode = "STOP";
                    Statuscolor = Color.IndianRed;
                    strCamStatus = "DisConnected";
                    break;

                case CEnum.eCAMCTRL.TEACHING:
                    color = Color.Yellow;
                    strCamMode = "Processing";
                    break;

                case CEnum.eCAMCTRL.SNAP:
                    color = Color.RoyalBlue;
                    strCamMode = "Snap";
                    break;
            }

            Invoke((MethodInvoker)delegate()
            {
                this.lbCamMode.BackColor = color;
                this.lbCamMode.Text = strCamMode;
                this.lbCamMode.ForeColor = Color.White;

                this.lbCamStatus.BackColor = Statuscolor;
                this.lbCamStatus.Text = strCamStatus;
                this.lbCamStatus.ForeColor = Color.White;
            });
        }



        public CCameraAlign ACamera { get { return cCamera; } set { cCamera = value; } }
        public HObject ModelXLDc { get { return mhoModelXLDc; } set { mhoModelXLDc = value; } }			// 모델 윤곽 마스크 ● GLASS+각도 □
        public CStruct.MatchResult[] MatchDataResult { get { return mMatchDataResult; } set { mMatchDataResult = value; } }
        public HTuple WindowHandle { get { return mhvWindowHandle; } set { mhvWindowHandle = value; } }
        public HSmartWindowControl WindowDisplay { get { return mhoWindowDisplay; } set { mhoWindowDisplay = value; } }
        public HTuple ImageMean { get { return mhvImageMean; } set { mhvImageMean = value; } }
        public double ProcessTime { get { return mdblProcessTime; } }
        public S_FORM_CAMERA_ALIGN_MODEL_CREATE CameraModelCreate { get => fCameraModelCreate; set => fCameraModelCreate = value; }
    }
}

