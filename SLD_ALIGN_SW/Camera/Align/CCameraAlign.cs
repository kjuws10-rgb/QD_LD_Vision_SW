using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Collections;
using HalconDotNet;
using Obj_Log;
using Obj_Thread;
using Obj_Global;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public class CCameraAlign : CtrlThread
    {
        #region 멤버변수
        private S_FORM_CAMERA_ALIGN fCamera;                             // 참조

        private CIni cFileIni;
        // ModelList는 List<(0)> : Gray / List<(1)> : Shpae로 구분됨
        private List<List<CStruct.ModelList>> listGlassModelList = new List<List<CStruct.ModelList>>();
        private object mobjLock = new object();
        private bool mblnFgState = false;
        private bool mblnCompleteFlag = false;
        private bool mblnGrabFlag = false;
        private bool mblnMarkFindFlag = false;
        private int[] mintConvertType = new int[1];
        private bool[] mblnImageConvertData = new bool[3];
        private double mdblImageRotateValue;
        private int mintSWTriggerCatchCount = 0;
        private int mintSimImageCount = 0;

        //할콘 변수
        private HObject mhoImage = new HObject();			   // 도입 화상
        private HTuple mhvWindowHandle;                        //윈도우 디스플레이 핸들
        private HTuple mhvFGHandle;							   // 화상 보드 핸들
        private HTuple mhvDevID;
        private HTuple mhvPointer;
        private HTuple mhvType;
        private HTuple mhvImageWidth;                            //이미지 크기 가로
        private HTuple mhvImageHeight;                           //이미지 크기 세로
        private HTuple mhvAngle = 0.0, mhvScale = 0.0, mhvScore = 0.0;
        private HTuple mhvSobelMean = 0.0;

        private CStruct.MatchResult[] mMatchResult;
        public int CamNo;
        public CEnum.eCAMCTRL CamProcessCtrl;
        
        // 카메라 파라미터 변수
        public int LiveInterval;
        // 기본정보
        public int      ImageWidth;          // Align 화상 Width (가로)
        public int      ImageHeight;		 // Align 화상 Height (높이)

        // 카메라 ini (카메라정보)
        private bool    mblnFgEnable;
        private string  mstrFgCamPort;
        private bool    mblnImageRot;
        private bool    mblnImageMirrorRow;
        private bool    mblnImageMirrorCol;
        private int     mintSaveImageMaxNo;
        private int     mintSaveImageNo;
        private string  mstrGlassSetModelName;
        private string  mstrGlassMatchType;
        private int     mintExposure;
        private double  mdblGain;
        private double  mdblGamma;
        private int     mintRate;
        private int     mintSpotLight;
        private int     mintRingLight;
        #endregion

        #region 생성자
        public CCameraAlign(S_FORM_CAMERA_ALIGN camera, HTuple hwind, int no)
        {
			fCamera = camera;
            mhvWindowHandle = hwind;
            CamNo = no;
            cFileIni = new CIni("CCamera");

            string strDirectory;
            strDirectory = Application.StartupPath + "\\TestImage\\Camera" + CamNo + "\\";
            if (Directory.Exists(strDirectory) != true)
            {
                Directory.CreateDirectory(strDirectory);
            }

            // HALCON연산자 초기화
			HOperatorSet.SetSystem("do_low_error", "true");
        }

        #endregion

        #region 메서드

        public override void Run()
        {
            switch (CamProcessCtrl)
            {
                case CEnum.eCAMCTRL.READY:
                    CamProcessCtrl = CEnum.eCAMCTRL.NONE;
                    break;

                case CEnum.eCAMCTRL.LIVE:
                    Live();
                    break;

                case CEnum.eCAMCTRL.STOP:
                    break;

                case CEnum.eCAMCTRL.SNAP:
                    if (!mblnFgState)
                    {
                        SimulationMode();
                        // 이미지 저장
                        fCamera.SaveImage(fCamera.pMain.fAlign.SaveOriginImageLog, fCamera.pMain.fAlign.SaveDumpImageLog);
                        mblnCompleteFlag = true;
                        // 라이브 진행여부
                        fCamera.pMain.fAlign.LiveUpdate(fCamera.pMain.fAlign.ProcessAfterLive);
                    }
                    else
                    {
                        Snap();
                        // 이미지 저장
                        fCamera.SaveImage(fCamera.pMain.fAlign.SaveOriginImageLog, fCamera.pMain.fAlign.SaveDumpImageLog);
                        // 라이브 진행여부
                        fCamera.pMain.fAlign.LiveUpdate(fCamera.pMain.fAlign.ProcessAfterLive);
                    }
                    break;

                case CEnum.eCAMCTRL.GRAB:
                    // 이미지 버퍼 비우기
                    HOperatorSet.ClearAllTemplates();
                    StartGrabImage();
                    // 소프트 트리거 동작
                    SWTriggerDoForce();
                    // 화상 입력 보드 NG라면 종료
                    if (mblnFgState == false)
                    {
                        return;
                    }

                    mblnGrabFlag = true;
                    break;

                case CEnum.eCAMCTRL.TEACHING:
                    // 이미지 프로세싱 : 얼라인방법에 따라 티칭(카메라 개수, 타겟정보, 이미지정보, 얼라인방법)
                    CStruct.AlignTeachInfo info = new CStruct.AlignTeachInfo();
                    info.AlignCameraCount = CVar.ALIGN_CAMERA_COUNT;
                    info.AlignMarkType = CEnum.eALIGNMODELTYPE.GLASS;
                    info.AlignMethod = CEnum.eALIGNMETHOD.POINT_4;
                    info.MarkCountInCamera = 1;
                    info.TargetInfo = CEnum.eALIGNMODELTYPE.FOV;
                    CStruct.MatchResult[][] RepeatResult = null;

                    if (!mblnFgState)   // 시뮬레이션 모드
                    {
                        SimulationMode();
                        fCamera.StartMeasureCamera(info, out CStruct.MatchResult[] matchdata);

                        //sksk test ///////////////////////////////////////////////////////////
                        //RepeatResult = new CStruct.MatchResult[1][];
                        //RepeatResult[0] = matchdata;
                        ////측정한 데이터에 대한 최종 결과 도출
                        //mMatchResult = FinalResult(RepeatResult);
                        ///////////////////////////////////////////////////////////

                        // 결과값 출력
                        mMatchResult = matchdata;
                        
                        // 타겟 결과
                        fCamera.DispResult(info.TargetInfo);
                        // 얼라인마크 결과
                        fCamera.DispResult(info.AlignMarkType);
                        // 이미지 저장
                        fCamera.SaveImage(fCamera.pMain.fAlign.SaveOriginImageLog, fCamera.pMain.fAlign.SaveDumpImageLog);
                        // 라이브 진행여부
                        fCamera.pMain.fAlign.LiveUpdate(fCamera.pMain.fAlign.ProcessAfterLive);
                        mblnCompleteFlag = true;
                    }
                    else
                    {
                        HOperatorSet.ClearAllTemplates();
                        StartGrabImage();

                        // Mark 반복도 개선 목적으로 반복적으로 이미지를 측정하여 결과를 산출
                        if (fCamera.pMain.fAlign.MarkInspRepeatCnt < 0)     return;

                        // 0(default) 일 경우 기존방식(Camera 2번 측정 후 첫번째 이미지는 버리고 두번째 이미지로 측정하여 결과를 도출 한다.)
                        if (fCamera.pMain.fAlign.MarkInspRepeatCnt == 0)
                        {
                            //이미지 2번찍어서 두번째 이미지를 통해 결과를 도출
                            for (int i = 0; i < 2; i++)
                            {
                                // 소프트 트리거 동작
                                SWTriggerDoForce();
                                // 이미지 Grab 수행
                                GrabImage();
                            }
                            // 이미지 프로세싱
                            fCamera.StartMeasureCamera(info, out CStruct.MatchResult[] matchdata);

                            //측정 결과 설정
                            mMatchResult = matchdata;
                        }
                        else
                        {
                            // 첫번째 찍은 이미지는 삭제 한다.   ///////////////////////////////////////////////
                            // 소프트 트리거 동작
                            SWTriggerDoForce();
                            // 이미지 Grab 수행
                            GrabImage();
                            ////////////////////////////////////////////////////////////////////////////////////

                            RepeatResult = new CStruct.MatchResult[fCamera.pMain.fAlign.MarkInspRepeatCnt][];
                            for (int i = 0; i < fCamera.pMain.fAlign.MarkInspRepeatCnt + 1; i++)
                            {
                                // 소프트 트리거 동작
                                SWTriggerDoForce();
                                // 이미지 Grab 수행
                                GrabImage();
                                // 이미지 프로세싱
                                fCamera.StartMeasureCamera(info, out CStruct.MatchResult[] matchdata);
                                //측정 데이터에 대한 결과 저장
                                RepeatResult[i] = matchdata;
                            }

                            //측정한 데이터에 대한 최종 결과 도출
                            mMatchResult = FinalResult(RepeatResult);
                        }

                        // 이미지 출력
                        fCamera.DispImage();
                        // 타겟 결과
                        fCamera.DispResult(info.TargetInfo);
                        // 얼라인마크 결과
                        fCamera.DispResult(info.AlignMarkType);
                        // 센터라인 표시
                        if (fCamera.pMain.fAlign.CamCenterLine)
                            fCamera.DispMarkCenterLine();
                        // 이미지 저장
                        fCamera.SaveImage(fCamera.pMain.fAlign.SaveOriginImageLog, fCamera.pMain.fAlign.SaveDumpImageLog);
                        // 라이브 진행여부
                        fCamera.pMain.fAlign.LiveUpdate(fCamera.pMain.fAlign.ProcessAfterLive);
                        mblnCompleteFlag = true;


                        //sksk 원본
                        //for (int i = 0; i < 2; i++)
                        //{
                        //    // 소프트 트리거 동작
                        //    SWTriggerDoForce();
                        //    // 이미지 Grab 수행
                        //    GrabImage();
                        //}
                        //// 이미지 프로세싱
                        //fCamera.StartMeasureCamera(info, out CStruct.MatchResult[] matchdata);
                        //mMatchResult = matchdata;
                        //// 이미지 출력
                        //fCamera.DispImage();
                        //// 타겟 결과
                        //fCamera.DispResult(info.TargetInfo);
                        //// 얼라인마크 결과
                        //fCamera.DispResult(info.AlignMarkType);
                        //// 센터라인 표시
                        //if (fCamera.pMain.fAlign.CamCenterLine)
                        //    fCamera.DispMarkCenterLine();
                        //// 이미지 저장
                        //fCamera.SaveImage(fCamera.pMain.fAlign.SaveOriginImageLog, fCamera.pMain.fAlign.SaveDumpImageLog);
                        //// 라이브 진행여부
                        //fCamera.pMain.fAlign.LiveUpdate(fCamera.pMain.fAlign.ProcessAfterLive);
                        //mblnCompleteFlag = true;
                    }
                    break;
            }
        }

        private void Live()
        {
            if (!mblnFgState)   // 시뮬레이션 모드
            {
                return;
            }
            SWTriggerDoForce();
            GrabImage();
            fCamera.DispImage();
            if (fCamera.pMain.fAlign.CamCenterLine)
                fCamera.DispMarkCenterLine();
        }
        private void Snap()
        {
            for (int i = 0; i < 2; i++)
            {
                if (i == 0)
                {
                    SWTriggerDoForce();
                    GrabImage();
                }
                else
                {
                    SWTriggerDoForce();
                    GrabImage();
                    fCamera.DispImage();
                }
            }
        }

        public void CloseFG()
        {
            try
            {
                if(mhvFGHandle.Type != HTupleType.EMPTY)
                    HOperatorSet.CloseFramegrabber(mhvFGHandle);
            }
            catch(Exception exp)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "Framegrabber can not closed.", exp.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
        }
        public bool InitializeFG()
        {
            if (fCamera.pMain.fMain.fInitSetting.SimMode)
            {
                mblnFgState = false;
                CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                return false;
            }

            bool bReturn = false;
            mhvDevID = FgCamPort;

            try
            {
                if (FgEnable == true)
                {
                    if (mhvDevID == "0")
                    {
                        mblnFgState = false;
                        bReturn = false;
                        return false;
                    }
                    
                    try
                    {
                        //FrameGrabber Open
                        HOperatorSet.OpenFramegrabber(  "GigEVision2",       /* interface name       (default : File) */
                                                        0,                   /* horizontalResolution (default : 1) */
                                                        0,                   /* verticalResolution   (default : 1) */
                                                        0,                   /* imageWidth           (default : 0) */
                                                        0,                   /* imageHeight          (default : 0) */
                                                        0,                   /* startRow             (default : 0) */
                                                        0,                   /* startColumn          (default : 0) */
                                                        "progressive",       /* field                (default : "default") */
                                                        -1,                  /* bitsPerChannel       (default : -1) */
                                                        "default",           /* colorSpace           (default : "default") */
                                                        -1,                  /* generic              (default : -1) */
                                                        "false",             /* externalTrigger      (default : "default") */
                                                        "default",           /* cameraType           (default : "default") */
                                                        FgCamPort,          /* device               (default : ('default': device-specific default value) */
                                                        0,                   /* port                 (default : (default : -1 <device-specific default value>) */
                                                        -1,                  /* lineIn               (Camera input line of multiplexer) (default : -1 <device-specific default value>) */
                                                        out mhvFGHandle      /* acqHandle            (Handle of the opened image acquisition device) */
                                                        );
                    }
                    catch(Exception eOpenFg)
                    {
                        mblnFgState = false;
                        ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "Framegrabber can not be initialized.", eOpenFg.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                        bReturn = false;
                    }
                    
                    HOperatorSet.SetFramegrabberParam(mhvFGHandle, "TriggerMode", "On");
                    HOperatorSet.SetFramegrabberParam(mhvFGHandle, "TriggerSource", "Software");

                    StartGrabImage();
                    mblnFgState = true;
                    CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                    bReturn = true;
                }
                else
                {
                    mblnFgState = false;
                    bReturn = false;
                }
            }
            catch (Exception eOpenFg)
            {
                mblnFgState = false;
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "Framegrabber can not be initialized.", eOpenFg.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                bReturn = false;
            }
            return bReturn;
        }

        /*
         * 설명 : 카메라 파라미터 설정
         * 변수 : None
         * 출력 : None
        */
        public void InitialCamera()
        {
            try
            {
                //exposure tme 설정
                HOperatorSet.SetFramegrabberParam(FGHandle, "ExposureTime", mintRate);
                //gain 설정
                //HOperatorSet.SetFramegrabberParam(fCamera.ACameraCtrl.FGHandle, "Gain", fCamera.iGain);
            }
            catch (Exception exp)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "Framegrabber Parameters can not be initialized.", exp.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
        }
        private void HWindowInit()
        {
            double w = 0.0;
            double p = 0.0;
            p = (double)ImageHeight / (double)ImageWidth;
            HOperatorSet.GetImagePointer1(mhoImage, out mhvPointer, out mhvType, out mhvImageWidth, out mhvImageHeight);
            w = (mhvImageHeight - ((double)mhvImageWidth * p)) / 2;
            HOperatorSet.SetPart(mhvWindowHandle, w, 0, mhvImageHeight - w, mhvImageWidth-1);
            HOperatorSet.DispObj(mhoImage, mhvWindowHandle);            
        }

        private void EmptyImage()
        {
            if(mhoImage != null)
            {
                mhoImage.Dispose();
                mhoImage = null;
            }
        }

        public void SWTriggerDoForce()
        {
            try
            {
                lock (mobjLock)
                {
                    if (mblnFgState == false)
                    {
                        return;
                    }
                    mhoImage.Dispose();

                    System.GC.Collect();
                    HOperatorSet.SetFramegrabberParam(mhvFGHandle, "TriggerSoftware", 1);
                    System.Threading.Thread.Sleep(LiveInterval);
                }
                
            }
            catch (Exception eTrg)
            {
                mintSWTriggerCatchCount += 1;
                if (mintSWTriggerCatchCount > 20)
                {
                    ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "Do force Trigger failed.", eTrg.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.WARNING);
                    mintSWTriggerCatchCount = 0;
                }
            }
        }

        private void SimulationMode()
        {
            try
            {
                string[] mArrStrFile = null;
                string tempPath = "";
                tempPath = String.Format(Application.StartupPath + "\\TestImage\\Camera{0}", CamNo);
                mArrStrFile = Directory.GetFiles(tempPath, "*.bmp");

                HOperatorSet.GenEmptyObj(out mhoImage);//초기화
                mhoImage.Dispose();//초기화

                if (mArrStrFile.Count() <= mintSimImageCount)
                    mintSimImageCount = 0;
                HOperatorSet.ReadImage(out mhoImage, mArrStrFile[mintSimImageCount]); //이미지 불러오기
                ConvertingImage();
                fCamera.GetGrayMean();
                HOperatorSet.DispObj(mhoImage, mhvWindowHandle);
                this.HWindowInit(); //이미지 표시
            }
            catch (Exception eReadParam)
            {
                string pos = "";
                pos = String.Format("Camera{0}", CamNo);
                ////fAlarm.pfAlarm.SaveAlarm("Simulation Test Image is empyed!!", pos, eReadParam.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
            mintSimImageCount++;
        }

        // Row : 세로  Col : 가로
        private void GetRectangle(HObject img, int posX, int posY, HTuple width, HTuple height)
        {
            HTuple col1 = new HTuple();
            HTuple col2 = new HTuple();
            HTuple row1 = new HTuple();
            HTuple row2 = new HTuple();

            col1 = posX - (width / 2);
            col2 = posX + (width / 2);
            row1 = posY - (height / 2);
            row2 = posY + (height / 2);

            HOperatorSet.GenRectangle1(out img, row1, col1, row2, col2);
        }

        public void GetSobelMean()
        {
            object obj = new object();
            try
            {
                HTuple hvDeviation = new HTuple();
                HObject horecArea;
                HObject hoImageReduced = null;
                HObject hoEdgeAmplitude = null;
                HOperatorSet.GenEmptyObj(out horecArea);
                HOperatorSet.GenEmptyObj(out hoImageReduced);
                HOperatorSet.GenEmptyObj(out hoEdgeAmplitude);
                horecArea.Dispose();
                hoImageReduced.Dispose();
                hoEdgeAmplitude.Dispose();

                // ROI 설정
                //GetRectangle(horecArea, mhvImageWidth / 2, mhvImageHeight / 2, mhvImageWidth / 2, mhvImageHeight / 2);
                lock (obj)
                {
                    HOperatorSet.SobelAmp(mhoImage, out hoEdgeAmplitude, "sum_abs", 3);                             //sobel을 이용하여 edge 검출
                    HOperatorSet.Intensity(hoEdgeAmplitude, hoEdgeAmplitude, out mhvSobelMean, out hvDeviation);    //gray scale의 평균과 편차를 계산

                    if (mhvSobelMean.TupleLength() == 0)
                        mhvSobelMean = 0.0;
                }
            }
            catch(Exception exp)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Sobel", "Sobel Analying failed.", exp.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
        }
        public void GrabImage()
        {
            object obj = new object();

            // 화상 입력 보드 NG라면 종료
            if (mblnFgState == false)
            {
                return;
            }
            // 화상 취득
            try
            {
                HOperatorSet.SetFramegrabberParam(mhvFGHandle, "TriggerSoftware", 1);
                HOperatorSet.GrabImageAsync(out mhoImage, mhvFGHandle, -1);       //컨티니우스 모드`
                ConvertingImage();
            }
            catch (HOperatorException eGrabImage)
            {
                StartGrabImage();
                ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "Image can not be grabbed.", eGrabImage.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                return;
            }
        }

        public void ConvertingImage()
        { 
            BitArray convert = new BitArray(ImageConvertData);
            convert.CopyTo(mintConvertType, 0);
            switch (mintConvertType[0])
            {
                case 0:
                    // 변환없음
                    break;
                case 1:
                    //
                    HOperatorSet.RotateImage(mhoImage, out mhoImage, mdblImageRotateValue, "bicubic");  
                    break;
                case 2:
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "row");  
                    break;
                case 3:
                    HOperatorSet.RotateImage(mhoImage, out mhoImage, 180, "none");
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "row");  
                    break;
                case 4:
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "column");  
                    break;
                case 5:
                    HOperatorSet.RotateImage(mhoImage, out mhoImage, 180, "none");
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "column");  
                    break;
                case 6:
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "row");
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "column");  
                    break;
                case 7:
                    HOperatorSet.RotateImage(mhoImage, out mhoImage, 180, "none");
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "row");
                    HOperatorSet.MirrorImage(mhoImage, out mhoImage, "column");  
                    break;
            }
                    
        }

        public void StartGrabImage()
        {
            try
            {
                if (FgEnable == true)
                {
                    HOperatorSet.GrabImageStart(mhvFGHandle, -1);
                }
            }
            catch
            { }
        }

        public void ShutterSpeedChange(double dblShutterSpeed)
        {
            if (FgEnable == true)
            {
                try
                {
                    HOperatorSet.SetFramegrabberParam(mhvFGHandle, "shutter_speed", dblShutterSpeed * 0.1);
                }
                catch(Exception e)
                {
                    ////fAlarm.pfAlarm.SaveAlarm("Camera" + CamNo + " Grab", "ShutterSpeed Change invalied", e.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
                }
            }
        }


        /// <summary>
        /// //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// </summary>
        private CStruct.MatchResult[] FinalResult(CStruct.MatchResult[][] FullData)
        {
            CStruct.MatchResult[] AveData = new CStruct.MatchResult[2];

            //TEST
            //double[] dRowList = new double[] { 1, 8, 3, 4, 8, 4, 10, 2, 6, 7, };
            //dRowData = FindMedian(dRowList);
            //double dRowData = 0;
            //dRowData = dCalcFindMedian(dRowList);
            //
            //String str = String.Format("{0}", dRowData);
            //MessageBox.Show(str);

            //origin
            double[] dListRow       = new double[fCamera.pMain.fAlign.MarkInspRepeatCnt + 1];
            double[] dListCal       = new double[fCamera.pMain.fAlign.MarkInspRepeatCnt + 1];
            double[] dListAngle     = new double[fCamera.pMain.fAlign.MarkInspRepeatCnt + 1];
            double[] dListScore     = new double[fCamera.pMain.fAlign.MarkInspRepeatCnt + 1];
            double[] dListScale     = new double[fCamera.pMain.fAlign.MarkInspRepeatCnt + 1];

            double dMedianRow, dMedianCal, dMedianAng, dMedianScore, dMedianScale;

            //해당 값 저장
            for (int i = 0; i < fCamera.pMain.fAlign.MarkInspRepeatCnt; i++)
            {
                dListRow[i]     = FullData[0][i].Row;
                dListCal[i]     = FullData[0][i].Col;
                dListAngle[i]   = FullData[0][i].Angle;
                dListScore[i]   = FullData[0][i].Score;
                dListScale[i]   = FullData[0][i].Scale;
            }

            //중앙값 산출
            dMedianRow         = dCalcFindMedian(dListRow);
            dMedianCal         = dCalcFindMedian(dListCal);
            dMedianAng         = dCalcFindMedian(dListAngle);
            dMedianScore       = dCalcFindMedian(dListScore);
            dMedianScale       = dCalcFindMedian(dListScale);

            //결과 데이터 저장
            AveData[0].Row     = dMedianRow;
            AveData[0].Col     = dMedianCal;
            AveData[0].Angle   = dMedianAng;
            AveData[0].Score   = (int)dMedianScore;
            AveData[0].Scale   = dMedianScale;

            return AveData;
        }

        /*
         * 설명 : 데이터의 중앙값을 산출
         * 변수 : dData   [in] - 중앙값을 산출할 Data의 배열
         * 출력 : 데이터 배열의 중앙값
         */
        double dCalcFindMedian(double[] dData)
        {
            double dMedianData = 0;
            int n = (int)Math.Ceiling((double)dData.Length);
            int i, j;
            double temp;

            //오름차순 정렬
            for (i = 0; i < n - 1; i++)
            {
                for (j = 0; j < n - i - 1; j++)
                {
                    if (dData[j + 1] < dData[j])
                    {
                        temp = dData[j];
                        dData[j] = dData[j + 1];
                        dData[j + 1] = temp;
                    }
                }
            }
                
            if (n / 2 == 0)     dMedianData = (dData[n / 2] + dData[n / 2 + 1]) / 2;
            else                dMedianData = dData[(n - 1) / 2];

            return dMedianData;
        }

        /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        #endregion

        #region 속성
        public List<List<CStruct.ModelList>> GlassModelList { get { return listGlassModelList; } set { listGlassModelList = value; } }	            // 도입 화상
        public CStruct.MatchResult[] MatchResult { get { return mMatchResult; } set { mMatchResult = value; } }
        public HObject Image                { get { return mhoImage; }              set { mhoImage = value; } }	            // 도입 화상
        public bool FgState                 { get { return mblnFgState; } }			                                        // 화상 입력 보드 상태
        public bool CompleteFlag            { get { return mblnCompleteFlag; }      set { mblnCompleteFlag = value; } }
        public bool GrabFlag                { get { return mblnGrabFlag; }          set { mblnGrabFlag = value; } }
        public HTuple SobelMean             { get { return mhvSobelMean; } }
        public HTuple FGHandle              { get { return mhvFGHandle; } }
        public HTuple DevID                 { get { return mhvDevID; } }
        public double ImageRotateValue      { get { return mdblImageRotateValue; }  set { mdblImageRotateValue = value; } }
        public int[] ConvertType            { get { return mintConvertType; }       set { mintConvertType = value; } }
        public bool MarkFindFlag            { get { return mblnMarkFindFlag; }      set { mblnMarkFindFlag = value; } }

        public bool[] ImageConvertData
        {
            get 
            {
                mblnImageConvertData[0] = ImageRot;
                mblnImageConvertData[1] = ImageMirrorRow;
                mblnImageConvertData[2] = ImageMirrorCol;
                return mblnImageConvertData; 
            }
            set 
            {
                mblnImageConvertData = value; 
            }
        }


        public bool FgEnable { get => mblnFgEnable; set => mblnFgEnable = value; }
        public string FgCamPort { get => mstrFgCamPort; set => mstrFgCamPort = value; }
        public bool ImageRot { get => mblnImageRot; set => mblnImageRot = value; }
        public bool ImageMirrorRow { get => mblnImageMirrorRow; set => mblnImageMirrorRow = value; }
        public bool ImageMirrorCol { get => mblnImageMirrorCol; set => mblnImageMirrorCol = value; }
        public int SaveImageMaxNo { get => mintSaveImageMaxNo; set => mintSaveImageMaxNo = value; }
        public int SaveImageNo { get => mintSaveImageNo; set => mintSaveImageNo = value; }
        public string GlassSetModelName { get => mstrGlassSetModelName; set => mstrGlassSetModelName = value; }
        public string GlassMatchType { get => mstrGlassMatchType; set => mstrGlassMatchType = value; }
        public int Exposure { get => mintExposure; set => mintExposure = value; }
        public double Gain { get => mdblGain; set => mdblGain = value; }
        public double Gamma { get => mdblGamma; set => mdblGamma = value; }
        public int SpotLight { get => mintSpotLight; set => mintSpotLight = value; }
        public int RingLight { get => mintRingLight; set => mintRingLight = value; }
        public int Rate { get => mintRate; set => mintRate = value; }




        #endregion
    }
}
