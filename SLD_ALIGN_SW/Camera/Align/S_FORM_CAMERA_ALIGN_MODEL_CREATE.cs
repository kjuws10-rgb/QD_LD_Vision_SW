using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using System.Threading;
using HalconDotNet;
using Obj_Global;
using Obj_Log;
using Obj_Timer;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_CAMERA_ALIGN_MODEL_CREATE : Form
    {
        //클래스 참조
        private CIni cFileIni;		                						                        // INI파일 Class
        private S_FORM_CAMERA_ALIGN fCamera;
        private CTimer cTimer;                                                                  // 고정도 타이머 Class
        private Thread thAutoCreateModel;

        private CStruct.ModelList mstCurrentSelectModelList = new CStruct.ModelList();                    // 현재 선택된 모델정보
        private CStruct.ModelList[] AppliedSelectModelList = new CStruct.ModelList[(int)CVar.ALIGN_MARK_COUNT];                 // 마스크, 기판에 대해 현재 적용된 모델정보
        private int mintImageWidth = 2448;						                            // 화상 폭
        private int mintImageHeight = 2048;						                            // 화상 높이
        private int mintSimImageCount = 0;
        private bool mblnSetAutoCreateStartFlag = false;
        private bool mblnAutoDialogCloseFlag = false;

        private HSmartWindowControl mhoWindowDisplay = new HSmartWindowControl();
        private HTuple mhvWindowHandle;                                //할콘윈도우 디스플레이 핸들
        private HTuple[] mhvModelID = new HTuple[CVar.ALIGN_MARK_COUNT];									 // 마스크, 기판에 대해 현재 적용된 모델ID
        private HObject mhoModelXLD;												                // 모델 윤곽 마스크 ● GLASS
        private HObject mhoImage;			                            // 도입 화상
        //private HObject mhoContEllipse;
        private HTuple mhvWidth, mhvHeight;//, mhvArea, mhvRowCenter, mhvColumnCenter;
        private bool mblnThreadStatus = true;

        public List<HObject> mhoListModelObj = new List<HObject>();
        private CEnum.eALIGNMODELTYPE meModelType = new CEnum.eALIGNMODELTYPE();
        private CEnum.eMATCHTYPE meMatchType = new CEnum.eMATCHTYPE();
        private CEnum.eMODELCREATETYPE meModelCreateType = new CEnum.eMODELCREATETYPE();

        //////////////////////////////////////////////////////////////////////////////////////////////
        private HTuple mhvDrawROI = null;           // DRAW ROI
        private HObject mhoImageROI, mhoReducedROI, mhoGrabImage;


        public bool SetAutoCreateStartFlag { set { mblnSetAutoCreateStartFlag = value; } }
        public bool AutoDialogCloseFlag { set { mblnAutoDialogCloseFlag = value; } }
        public CEnum.eALIGNMODELTYPE ModelType { get { return meModelType; } set { meModelType = value; } }
        public CEnum.eMATCHTYPE MatchType { get { return meMatchType; } set { meMatchType = value; } }
        public CEnum.eMODELCREATETYPE ModelCreateType { get { return meModelCreateType; } set { meModelCreateType = value; } }
        public CStruct.ModelList[] AppliedSelectModel { get { return AppliedSelectModelList; } }
        public CStruct.ModelList CurrentSelectModelList { get { return mstCurrentSelectModelList; } set { mstCurrentSelectModelList = value; } }
        

        public S_FORM_CAMERA_ALIGN_MODEL_CREATE(S_FORM_CAMERA_ALIGN camera)
        {
            InitializeComponent();
            fCamera = camera;

            cTimer = new CTimer();
            cFileIni = new CIni("ModelCreate");
            mhoWindowDisplay = hModelDisplay;
            try
            {
                mhvWindowHandle = mhoWindowDisplay.HalconWindow;
                this.MouseWheel += mhoWindowDisplay.HSmartWindowControl_MouseWheel;
                HOperatorSet.GenEmptyObj(out mhoImage);
                HOperatorSet.GenEmptyObj(out mhoModelXLD);
            }
            catch (Exception)
            {
                //fAlarm.pfAlarm.SaveAlarm("Halcon", "Halcon License key is invalied", "", ALARM_TYPE.ABORT);
            }
            this.ReadParam();
            thAutoCreateModel = new Thread(new ThreadStart(SetAutoCreaeModeling));
            thAutoCreateModel.Start();
            this.TopMost = true;
        }

        public void DeInitialize()
        {
            mblnThreadStatus = false;
            Thread.Sleep(500);
            thAutoCreateModel.Abort();
        }

        public void ReadParam()
        {
            try
            {
                string section = "";
                section = String.Format("COMMON");
                mintImageWidth = Int32.Parse(cFileIni.Get(section, "ImageWidth", CVar.PathVariable.CAMERA_INI).ToString());
                mintImageHeight = Int32.Parse(cFileIni.Get(section, "ImageHeight", CVar.PathVariable.CAMERA_INI).ToString());
                
                section = String.Format("CAMERA{0}", fCamera.ACamera.CamNo);

                bool blnMatchIndex = false;
                // 마지막으로 적용된 기판모델 파일을 모델로 등록
                CEnum.eMATCHTYPE Glassmatchtype = new CEnum.eMATCHTYPE();
                string glassName = cFileIni.Get(section, "GlassSetModelName", CVar.PathVariable.CAMERA_INI).ToString();
                if (cFileIni.Get(section, "GlassMatchType", CVar.PathVariable.CAMERA_INI).ToString() == "GRAY")
                    Glassmatchtype = CEnum.eMATCHTYPE.GRAY;
                else if (cFileIni.Get(section, "GlassMatchType", CVar.PathVariable.CAMERA_INI).ToString() == "SHAPE")
                    Glassmatchtype = CEnum.eMATCHTYPE.SHAPE;

                blnMatchIndex = false;
                // 현재 적용된 기판 모델에 대해 등록
                for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)Glassmatchtype].Count; i++)
                {
                    if (glassName == fCamera.ACamera.GlassModelList[(int)Glassmatchtype][i].ModelName)
                    {
                        AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS] = fCamera.ACamera.GlassModelList[(int)Glassmatchtype][i];
                        blnMatchIndex = true;
                        break;
                    }
                }

                // 기존생성된 모델이 아예없거나 ini파일에 매칭되는 적용모델이름이 없으면 모델읽기 점프
                if (fCamera.ACamera.GlassModelList[(int)Glassmatchtype].Count == 0 || blnMatchIndex == false)
                {   }
                else
                {
                    // 등록할 모델 읽어주기
                    switch (AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelParam.MatchType)
                    {
                        case CEnum.eMATCHTYPE.GRAY:
                            HOperatorSet.ReadNccModel(
                                AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelPath + "\\" +
                                AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelName + ".ncm", out mhvModelID[(int)CEnum.eALIGNMODELTYPE.GLASS]);
                            break;

                        case CEnum.eMATCHTYPE.SHAPE:
                            HOperatorSet.ReadShapeModel(
                                AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelPath + "\\" +
                                AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS].ModelName + ".shm", out mhvModelID[(int)CEnum.eALIGNMODELTYPE.GLASS]);
                            HOperatorSet.GetShapeModelContours(out mhoModelXLD, mhvModelID[(int)CEnum.eALIGNMODELTYPE.GLASS], 1);
                            break;
                    }
                }
            }
            catch (Exception eReadParam)
            {
                //fAlarm.pfAlarm.SaveAlarm("Camera" + fCamera.ACamera.CamNo + " Match " + meModelType.ToString(), meModelType.ToString() + ".ini ReadParam Error.", eReadParam.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
        }

        private void HWindowInit()
        {
            double w = 0.0;
            double p = 0.0;
            p = 385.0 / 520.0;
            w = (mintImageHeight - ((double)mintImageWidth * p)) / 2;
            HOperatorSet.SetPart(mhvWindowHandle, w, 0, mintImageHeight - w, mintImageWidth - 1);
        }

        private void SimulationMode()
        {
            try
            {
                string[] mArrStrFile = null;
                string tempPath = "";
                tempPath = String.Format(Application.StartupPath + "\\TestImage\\Camera{0}", fCamera.ACamera.CamNo);
                

                mArrStrFile = Directory.GetFiles(tempPath, "*.bmp");

                HOperatorSet.GenEmptyObj(out mhoImage);//초기화
                mhoImage.Dispose();//초기화

                if (mArrStrFile.Count() <= mintSimImageCount)
                    mintSimImageCount = 0;
                HOperatorSet.ReadImage(out mhoImage, mArrStrFile[mintSimImageCount]); //이미지 불러오기
                //HOperatorSet.DispObj(mhoImage, mhvWindowHandle);
                //this.HWindowInit(); //이미지 표시
            }
            catch (Exception eReadParam)
            {
                string pos = String.Format("Camera{0}", fCamera.ACamera.CamNo);
                //fAlarm.pfAlarm.SaveAlarm("Simulation Test Image is empyed!!", pos, eReadParam.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
            mintSimImageCount++;
        }

        
        private void ReadImageModel(string path, HTuple handle)
        {
            try
            {
                HTuple ht_Handle;
                ht_Handle = (HTuple)handle;

                HOperatorSet.GenEmptyObj(out mhoImage);
                mhoImage.Dispose();
                HOperatorSet.ReadImage(out mhoImage, path);
                HOperatorSet.GetImageSize(mhoImage, out mhvWidth, out mhvHeight);
                //모델 표시할때 찌그러지지 않게 윈도우 비율 변경
                HOperatorSet.SetPart(ht_Handle, 0, 0, mhvHeight - 1, mhvWidth - 1);
                HOperatorSet.DispObj(mhoImage, ht_Handle);
            }
            catch (Exception eReadImg)
            {
                //fAlarm.pfAlarm.SaveAlarm("Camera" + fCamera.ACamera.CamNo + " Read Image", "The image could not be found", eReadImg.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.ABORT);
            }
        }
        private void lvModelList_Click(object sender, EventArgs e)
        {
            try
            {
                // check box 에 선택한 아이템 리스트를 받는다.
                ListView lv = (ListView)sender;
                ListView.SelectedListViewItemCollection checkItem = lv.SelectedItems;
                if (checkItem.Count > 0)
                {
                    foreach (ListViewItem item in checkItem)
                    {
                        string[] filenames = item.SubItems[0].Text.ToString().Split('.');
                        string filename = filenames[0];
                        List<List<CStruct.ModelList>> tempdata = new List<List<CStruct.ModelList>>();
                        CStruct.ModelList findModel = new CStruct.ModelList();
                        switch (meModelType)
                        {
                            case CEnum.eALIGNMODELTYPE.GLASS:
                                tempdata = fCamera.ACamera.GlassModelList;
                                break;
                        }
                        for (int i = 0; i < tempdata[(int)meMatchType].Count; i++)
                        {
                            if (filename == tempdata[(int)meMatchType][i].ModelName)
                            {
                                findModel = tempdata[(int)meMatchType][i];
                                break;
                            }

                        }

                        // 선택된 이미지를 화면에 불러옴
                        ReadImageModel(findModel.ModelPath + "\\" + findModel.ModelName, mhvWindowHandle);

                        // 선택된 모델변수를 저장
                        mstCurrentSelectModelList = findModel;

                        // 해당파라미터값을 UI에 불러옴
                        GetModelParamDisp(meModelType, mstCurrentSelectModelList);
                    }
                }
            }
            catch (Exception ex)
            {
                //fAlarm.pfAlarm.SaveAlarm("Select item Model Read Error", "Listview Model Tree", ex.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.WARNING);
                MessageBox.Show(ex.Message);
            }
        }

        private void GetModelParamDisp(CEnum.eALIGNMODELTYPE model, CStruct.ModelList data)
        {
            try
            {
                CStruct.ModelParam param = new CStruct.ModelParam();
                switch (cFileIni.Get("Model Parameters", "MatchType", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"))
                {
                    case "GRAY": param.MatchType = CEnum.eMATCHTYPE.GRAY; break;
                    case "SHAPE": param.MatchType = CEnum.eMATCHTYPE.SHAPE; break;
                }
                param.MinAngle = double.Parse(cFileIni.Get("Model Parameters", "MinAngle", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                param.MaxAngle = double.Parse(cFileIni.Get("Model Parameters", "MaxAngle", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));

                // 불러온 데이터를 UI에 업데이트
                tbModelName.Text = data.ModelName;
                switch (data.ModelParam.MatchType)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        param.Metric = cFileIni.Get("Model Parameters", "Metric", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini");
                        switch (cFileIni.Get("Model Parameters", "BackImage", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"))
                        {
                            case "WHITE": param.BackImage = CEnum.eBACKGROUND.WHITE; break;
                            case "BLACK": param.BackImage = CEnum.eBACKGROUND.BLACK; break;
                        }
                        Invoke((MethodInvoker)delegate ()
                        {
                            nub_ModelAngleMin.Text = param.MinAngle.ToString();
                            nub_ModelAngleMax.Text = param.MaxAngle.ToString();
                            cb_GrayMetric.SelectedItem = param.Metric;
                            cbReverse.SelectedIndex = (int)param.BackImage;
                        });
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        param.MinScale = double.Parse(cFileIni.Get("Model Parameters", "MinScale", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.MaxScale = double.Parse(cFileIni.Get("Model Parameters", "MaxScale", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ConstratMin = int.Parse(cFileIni.Get("Model Parameters", "ConstratMin", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.Constrat = int.Parse(cFileIni.Get("Model Parameters", "Constrat", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ContrastAuto = Boolean.Parse(cFileIni.Get("Model Parameters", "ContrastAuto", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ContrastMinAuto = Boolean.Parse(cFileIni.Get("Model Parameters", "ContrastMinAuto", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.Metric = cFileIni.Get("Model Parameters", "Metric", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini");
                        switch (cFileIni.Get("Model Parameters", "BackImage", data.ModelParam.MatchType.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"))
                        {
                            case "WHITE": param.BackImage = CEnum.eBACKGROUND.WHITE; break;
                            case "BLACK": param.BackImage = CEnum.eBACKGROUND.BLACK; break;
                        }
                        Invoke((MethodInvoker)delegate ()
                        {
                            nub_ModelAngleMin.Text = param.MinAngle.ToString();
                            nub_ModelAngleMax.Text = param.MaxAngle.ToString();
                            nub_ModelScaleMin.Text = param.MinScale.ToString();
                            nub_ModelScaleMax.Text = param.MaxScale.ToString();
                            nud_ContrastMin.Text = param.ConstratMin.ToString();
                            nud_Contrast.Text = param.Constrat.ToString();
                            cboxContrastAuto.Checked = param.ContrastAuto;
                            cboxContrastMinAuto.Checked = param.ContrastMinAuto;
                            cb_ShapeMetric.SelectedItem = param.Metric;
                            cbReverse.SelectedIndex = (int)param.BackImage;
                        });
                        break;
                }

                switch (model)
                {
                    case CEnum.eALIGNMODELTYPE.GLASS:
                        // Drawing
                        param.ModelDrawing.SizeX = double.Parse(cFileIni.Get("Glass Model Drawing", "SizeX", data.ModelParam.ModelDrawing.SizeX.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelDrawing.SizeY = double.Parse(cFileIni.Get("Glass Model Drawing", "SizeY", data.ModelParam.ModelDrawing.SizeY.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelDrawing.Depth = double.Parse(cFileIni.Get("Glass Model Drawing", "Depth", data.ModelParam.ModelDrawing.Depth.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelDrawing.Boader = double.Parse(cFileIni.Get("Glass Model Drawing", "Boader", data.ModelParam.ModelDrawing.Boader.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelDrawing.PixelResolution = double.Parse(cFileIni.Get("Glass Model Drawing", "PixelResolution", data.ModelParam.ModelDrawing.PixelResolution.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelDrawing.ModelingCount = int.Parse(cFileIni.Get("Glass Model Drawing", "ModelingCount", data.ModelParam.ModelDrawing.ModelingCount.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelDrawing.Ratio = int.Parse(cFileIni.Get("Glass Model Drawing", "Ratio", data.ModelParam.ModelDrawing.Ratio.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        Invoke((MethodInvoker)delegate ()
                        {
                            nud_SizeX.Text = param.ModelDrawing.SizeX.ToString();
                            nud_SizeY.Text = param.ModelDrawing.SizeY.ToString();
                            nud_Depth.Text = param.ModelDrawing.Depth.ToString();
                            nud_Border.Text = param.ModelDrawing.Boader.ToString();
                            nud_PixlResolution.Text = param.ModelDrawing.PixelResolution.ToString();
                            nud_PixlResolution.Text = param.ModelDrawing.PixelResolution.ToString();
                            nud_ModelingCount.Text = param.ModelDrawing.ModelingCount.ToString();
                            nud_Ratio.Text = param.ModelDrawing.Ratio.ToString();
                        });
                        break;
                }
                // 불러온 Drawing & Find데이터 UI업데이트
                switch (data.ModelParam.MatchType)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        // Finding
                        param.ModelFinding.MinScore = double.Parse(cFileIni.Get("Gray Model Finding", "MinScore", data.ModelParam.ModelFinding.MinScore.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.MaxOverlap = double.Parse(cFileIni.Get("Gray Model Finding", "MaxOverlap", data.ModelParam.ModelFinding.MaxOverlap.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.NumLevels = int.Parse(cFileIni.Get("Gray Model Finding", "NumLevels", data.ModelParam.ModelFinding.NumLevels.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.SubPixel = cFileIni.Get("Gray Model Finding", "SubPixel", data.ModelParam.ModelFinding.SubPixel.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini");
                        param.ModelFinding.Mult = double.Parse(cFileIni.Get("Gray Model Finding", "Mult", data.ModelParam.ModelFinding.SubPixel.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.MultOption = Boolean.Parse(cFileIni.Get("Gray Model Finding", "MultOption", data.ModelParam.ModelFinding.SubPixel.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        Invoke((MethodInvoker)delegate ()
                        {
                            nud_MinScore.Text = param.ModelFinding.MinScore.ToString();
                            nud_MaxOverlap.Text = param.ModelFinding.MaxOverlap.ToString();
                            nud_NumLevels.Text = param.ModelFinding.NumLevels.ToString();
                            cb_GraySubPixel.SelectedItem = param.ModelFinding.SubPixel;
                            nud_Mult.Text = param.ModelFinding.Mult.ToString();
                            cbMultOptionEnable.Checked = param.ModelFinding.MultOption;
                        });
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        // Finding
                        param.ModelFinding.MinScore = double.Parse(cFileIni.Get("Shape Model Finding", "MinScore", data.ModelParam.ModelFinding.MinScore.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.MaxOverlap = double.Parse(cFileIni.Get("Shape Model Finding", "MaxOverlap", data.ModelParam.ModelFinding.MaxOverlap.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.NumLevels = int.Parse(cFileIni.Get("Shape Model Finding", "NumLevels", data.ModelParam.ModelFinding.NumLevels.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        param.ModelFinding.SubPixel = cFileIni.Get("Shape Model Finding", "SubPixel", data.ModelParam.ModelFinding.SubPixel.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini");
                        param.ModelFinding.Greediness = double.Parse(cFileIni.Get("Shape Model Finding", "Greediness", data.ModelParam.ModelFinding.Greediness.ToString(), data.ModelPath + "\\" + data.ModelName + ".ini"));
                        Invoke((MethodInvoker)delegate ()
                        {
                            nud_MinScore.Text = param.ModelFinding.MinScore.ToString();
                            nud_MaxOverlap.Text = param.ModelFinding.MaxOverlap.ToString();
                            nud_NumLevels.Text = param.ModelFinding.NumLevels.ToString();
                            cb_ShapeSubPixel.SelectedItem = param.ModelFinding.SubPixel;
                            nud_Greediness.Text = param.ModelFinding.Greediness.ToString();
                        });
                        break;
                }
            }
            catch
            {
                //fAlarm.pfAlarm.SaveAlarm("생성된 모델이 없습니다.", "모델을 생성해주세요", "", ALARM_TYPE.ABORT);
            }
        }

        private void MessageHDisplay(HTuple winhandle, HTuple msg, HTuple coord, HTuple row, HTuple col, HTuple color, HTuple box)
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

        private void MessageHDisplayFontSet(HTuple winhandle, HTuple size, HTuple font, HTuple bold, HTuple slant)
        {
            HTuple hvOS = null, hvFonts = new HTuple();
            HTuple hvStyle = null, hvException = new HTuple(), hvAvailableFonts = null;
            HTuple hvFdx = null, hvIndices = new HTuple();
            HTuple hvFont_COPY_INP_TMP = font.Clone();
            HTuple hvSize_COPY_INP_TMP = size.Clone();

            // Initialize local and output iconic variables 
            //This procedure sets the text font of the current window with
            //the specified attributes.
            //
            //Input parameters:
            //WindowHandle: The graphics window for which the font will be set
            //Size: The font size. If Size=-1, the default of 16 is used.
            //Bold: If set to 'true', a bold font is used
            //Slant: If set to 'true', a slanted font is used
            //
            HOperatorSet.GetSystem("operating_system", out hvOS);
            // dev_get_preferences(...); only in hdevelop
            // dev_set_preferences(...); only in hdevelop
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
        
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!fCamera.pMain.fTop.CheckProcessMode(sender, false))
                return;
        }

        private HObject MergerObject(List<HObject> lstHobj)
        {
            HObject ho_MergerObj;
            HOperatorSet.GenEmptyObj(out ho_MergerObj);

            if (lstHobj.Count > 0)
            {
                HOperatorSet.CopyImage(lstHobj[0], out ho_MergerObj);
                if (lstHobj.Count > 1)
                {
                    for (int i = 1; i < lstHobj.Count; i++)
                    {
                        HOperatorSet.MultImage(ho_MergerObj, lstHobj[i], out ho_MergerObj, 0.1, 0);
                    }
                }
            }
            return ho_MergerObj;
        }

        private void UpdateDisplay(List<HObject> lstHobj)
        {
            HObject hoImg;
            hModelDisplay.HalconWindow.ClearWindow();

            try
            {
                HOperatorSet.CopyImage(MergerObject(lstHobj), out hoImg);

                if (cbReverse.SelectedIndex == 1)
                    HOperatorSet.InvertImage(hoImg, out hoImg);
                hModelDisplay.HalconWindow.DispObj(hoImg);
                hModelDisplay.SetFullImagePart();
            }
            catch
            {
                //fAlarm.pfAlarm.SaveAlarm("Image Display is error", "", "", ALARM_TYPE.ABORT);
            }
        }

        private void btn_init_Click(object sender, EventArgs e)
        {
            mhoListModelObj.Clear();
            hModelDisplay.HalconWindow.ClearWindow();
            UpdateDisplay(mhoListModelObj);
        }

        private void cbReverse_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            if (cb.SelectedIndex == 0)
                cbReverse.SelectedIndex = 0;
            else
                cbReverse.SelectedIndex = 1;
            UpdateDisplay(mhoListModelObj);
        }

        /* 
         * 설명 : Templete Model Model 추가
         * 변수 : Btn Click Event
         * 출력 : None
         */
        private void btn_AddAutoModel_Click(object sender, EventArgs e)
        {
            switch(ModelType)
            {
                case CEnum.eALIGNMODELTYPE.GLASS:
                    mhoListModelObj.Add(
                                DrawCrossCreateModel((double)nud_SizeX.Value,
                                (double)nud_SizeY.Value,
                                (double)nud_Depth.Value,
                                (double)nud_Border.Value,
                                (double)nud_PixlResolution.Value)
                                );
                    UpdateDisplay(mhoListModelObj);
                    break;
            }
        }

        private void btnSetModelCreate_Click(object sender, EventArgs e)
        {
            if (tbModelName.Text == "")
            {
                //fAlarm.pfAlarm.SaveAlarm("모델생성 함수 에러", "생성할 모델 이름이 없습니다", "모델이름을 작성한 후 생성해주세요.", ALARM_TYPE.ABORT);
                return;
            }
            switch(meMatchType)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    if (cb_GrayMetric.SelectedItem == null || cbReverse.SelectedItem == null || cb_GraySubPixel.SelectedItem == null)
                    {
                        //fAlarm.pfAlarm.SaveAlarm("모델생성 함수 에러", "파라미터를 설정 후 생성해주세요", "", ALARM_TYPE.ABORT);
                        return;
                    }
                    else    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    if (cb_ShapeMetric.SelectedItem == null || cbReverse.SelectedItem == null || cb_ShapeSubPixel.SelectedItem == null)
                    {
                        //fAlarm.pfAlarm.SaveAlarm("모델생성 함수 에러", "파라미터를 설정 후 생성해주세요", "", ALARM_TYPE.ABORT);
                        return;
                    }
                    else break;
            }
            // 모델생성시 Find관련 파라미터도 모두 생성
            SetCreateModel(meModelType, meMatchType);
        }
        private void SetAutoCreaeModeling()
        {
            while(mblnThreadStatus)
            {
                // Auto Modeling이 활성화 되면 시작 후 완료
                if (mblnSetAutoCreateStartFlag)
                {
                    Invoke((MethodInvoker)delegate ()
                    {
                        // 제어창 비활성화
                        this.Enabled = false;
                    });
                    // 폰트설정
                    MessageHDisplayFontSet(mhvWindowHandle, 20, "sans", "true", "false");
                    // 활성화 Flag 변경
                    mblnSetAutoCreateStartFlag = false;

                    CStruct.ModelList model = mstCurrentSelectModelList;
                    model.ModelParam.ModelDrawing.ModelingCount = (int)nud_ModelingCount.Value;
                    model.ModelParam.ModelDrawing.Ratio = (int)nud_Ratio.Value;
                    // Auto Modeling관련 파라미터 저장
                    switch (meModelType)
                    {
                        case CEnum.eALIGNMODELTYPE.GLASS:
                            cFileIni.Set("Glass Model Drawing", "ModelingCount", model.ModelParam.ModelDrawing.ModelingCount.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                            cFileIni.Set("Glass Model Drawing", "Ratio", model.ModelParam.ModelDrawing.Ratio.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                            break;
                    }

                    // UI의 정보에 맞게 ModelList작성
                    model.ModelName = tbModelName.Text;
                    // Drawing : 실제 모델링할 마크의 사이즈를 바꿔주면서 그려야하는 부분
                    model.ModelParam.ModelDrawing.ModelingCount = (int)nud_ModelingCount.Value;
                    model.ModelParam.ModelDrawing.Ratio = (int)nud_Ratio.Value;

                    // 제안된 카운트 개수만큼 ModelID 생성
                    int countmodels = (model.ModelParam.ModelDrawing.ModelingCount * 2) + 1;
                    HTuple[] ModelIDList = new HTuple[countmodels];   // 상하개수 + 현재자신의 개수
                    double[,] RadiusScaleScoreList = new double[countmodels, 3];   // 상하개수 + 현재자신의 개수
                    HObject[] DrawList = new HObject[countmodels];
                    double changeRadius = 0.0;
                    double resolution = 0.0;
                    for (int i = 0; i < countmodels; i++)
                    {
                        // 감소방향에 대한 파라미터
                        if (model.ModelParam.ModelDrawing.ModelingCount > i)
                        {
                            resolution = (100 - ((double)model.ModelParam.ModelDrawing.Ratio * (i + 1)));
                            changeRadius = model.ModelParam.ModelDrawing.Radius * (resolution / 100);
                        }
                        // 증가방향에 대한 파라미터
                        if (model.ModelParam.ModelDrawing.ModelingCount < i)
                        {
                            resolution = (100 + ((double)model.ModelParam.ModelDrawing.Ratio * (countmodels - i)));
                            changeRadius = model.ModelParam.ModelDrawing.Radius * (resolution / 100);
                        }
                        // 원래자기자신
                        if (model.ModelParam.ModelDrawing.ModelingCount == i)
                        {
                            changeRadius = model.ModelParam.ModelDrawing.Radius;
                        }
                        // Model그리기
                        RadiusScaleScoreList[i, 0] = changeRadius;
                        DrawList[i] = DrawCircleCreateModel(changeRadius, (double)nud_Border.Value, (double)nud_PixlResolution.Value);
                        //hModelDisplay.HalconWindow.ClearWindow();

                        try
                        {
                            if (model.ModelParam.BackImage == CEnum.eBACKGROUND.WHITE)
                                HOperatorSet.InvertImage(DrawList[i], out DrawList[i]);
                            hModelDisplay.HalconWindow.DispObj(DrawList[i]);
                            hModelDisplay.SetFullImagePart();
                        }
                        catch
                        {
                            //fAlarm.pfAlarm.SaveAlarm("Image Display is error", "", "", ALARM_TYPE.ABORT);
                        }

                        // 모델파일 생성
                        try
                        {
                            HTuple modelID;
                            HTuple htContrast = model.ModelParam.ContrastAuto ? (HTuple)"auto" : model.ModelParam.Constrat;
                            HTuple htContrastMin = model.ModelParam.ContrastMinAuto ? (HTuple)"auto" : model.ModelParam.ConstratMin;

                            double dRadianMin = Math.PI * model.ModelParam.MinAngle / 180.0;
                            double dRadianMax = Math.PI * model.ModelParam.MaxAngle / 180.0;

                            double dRadianExtend = dRadianMax + Math.Abs(dRadianMin);

                            Thread.Sleep(100);
                            MessageHDisplay(mhvWindowHandle, "Auto Model #" + (i + 1) + " 생성", "image", 10, 10, "red", "false");

                            switch (model.ModelParam.MatchType)
                            {
                                case CEnum.eMATCHTYPE.GRAY:
                                    HOperatorSet.CreateNccModel(
                                                                DrawList[i],
                                                                "auto",
                                                                dRadianMin,
                                                                dRadianExtend,
                                                                "auto",
                                                                model.ModelParam.Metric,
                                                                out modelID
                                                                );
                                    ModelIDList[i] = modelID;
                                    break;

                                case CEnum.eMATCHTYPE.SHAPE:
                                    double dMinScale = model.ModelParam.MinScale;
                                    double dMaxScale = model.ModelParam.MaxScale;
                                    double dScaleExtend = dMaxScale + Math.Abs(dMinScale);

                                    HOperatorSet.CreateAnisoShapeModel(
                                        DrawList[i],
                                        "auto",
                                        dRadianMin,
                                        dRadianExtend,
                                        "auto",
                                        dMinScale,                  //model.ModelParam.MinScale,
                                        dScaleExtend,               //model.ModelParam.MaxScale,
                                        "auto",
                                        dMinScale,                  //model.ModelParam.MinScale,
                                        dScaleExtend,               //model.ModelParam.MaxScale,
                                        "auto",
                                        "auto",
                                        model.ModelParam.Metric,
                                        htContrast,
                                        htContrastMin,
                                        out modelID
                                        );
                                    ModelIDList[i] = modelID;
                                    //HOperatorSet.WriteShapeModel(modelID, model.ModelPath + "\\" + model.ModelName + ".shm");
                                    break;
                            }

                        }
                        catch
                        {
                            //fAlarm.pfAlarm.SaveAlarm("Model Creation is failed", "Check your Templete Model Image", "", ALARM_TYPE.ABORT);
                        }
                        
                    }
                    // 마지막 모델 이미지를 유지시켜주고 글자삽입
                    hModelDisplay.HalconWindow.DispObj(DrawList[countmodels - 1]);
                    hModelDisplay.SetFullImagePart();
                    MessageHDisplay(mhvWindowHandle, "Optimizing New Mark", "image", 10, 10, "green", "false");

                    // 최대값 관련 변수
                    int max = 0;
                    int maxIndex = 0;

                    // 등록해놓은 ModelID 별로 이미지를 Grab하여 제일 높은 Score모델로 재등록함
                    for (int i = 0; i < countmodels; i++)
                    {
                        if (fCamera.pMain.fMain.fInitSetting.SimMode)   // 시뮬레이션 모드
                        {
                            SimulationMode();
                        }
                        else
                        {
                            HOperatorSet.ClearAllTemplates();
                            fCamera.ACamera.StartGrabImage();
                            for (int jj = 0; jj < 2; jj++)
                            {
                                // 소프트 트리거 동작
                                fCamera.ACamera.SWTriggerDoForce();
                                // 이미지 Grab 수행
                                fCamera.ACamera.GrabImage();
                            }
                        }

                        hModelDisplay.HalconWindow.DispObj(DrawList[i]);
                        hModelDisplay.SetFullImagePart();
                        // 등록한 모델들에 대해 Find실시
                        HOperatorSet.SetSystem("border_shape_models", "true");
                        try
                        {
                            HTuple row, col, angle, score, scale1, scale2;

                            if (ModelIDList[i] == null)
                            {
                                //fAlarm.pfAlarm.SaveAlarm("Camera" + fCamera.ACamera.CamNo, "적용할 모델ID가 없습니다", "", ALARM_TYPE.WARNING);
                                return;
                            }
                            switch (model.ModelParam.MatchType)
                            {
                                case CEnum.eMATCHTYPE.GRAY:
                                    // 선처리작업
                                    if (model.ModelParam.ModelFinding.MultOption)
                                    {
                                        HObject hoInvertImage, hoMultImage, hoOriginalImage;
                                        HOperatorSet.GenEmptyObj(out hoInvertImage);
                                        HOperatorSet.GenEmptyObj(out hoMultImage);
                                        HOperatorSet.GenEmptyObj(out hoOriginalImage);

                                        if (fCamera.pMain.fMain.fInitSetting.SimMode)
                                        {
                                            hoOriginalImage = mhoImage;
                                            HOperatorSet.InvertImage(hoOriginalImage, out hoInvertImage);
                                            HOperatorSet.MultImage(hoInvertImage, hoInvertImage, out hoMultImage, model.ModelParam.ModelFinding.Mult, 0);
                                            HOperatorSet.InvertImage(hoMultImage, out hoMultImage);
                                        }
                                        else
                                        {
                                            HOperatorSet.InvertImage(fCamera.ACamera.Image, out hoInvertImage);
                                            HOperatorSet.MultImage(hoInvertImage, hoInvertImage, out hoMultImage, model.ModelParam.ModelFinding.Mult, 0);
                                            HOperatorSet.InvertImage(hoMultImage, out hoMultImage);
                                        }

                                        HOperatorSet.FindNccModel(
                                        hoMultImage,
                                        ModelIDList[i],
                                        model.ModelParam.MinAngle,
                                        model.ModelParam.MaxAngle,
                                        model.ModelParam.ModelFinding.MinScore,
                                        1,
                                        model.ModelParam.ModelFinding.MaxOverlap,
                                        model.ModelParam.ModelFinding.SubPixel,
                                        model.ModelParam.ModelFinding.NumLevels,
                                        out row,
                                        out col,
                                        out angle,
                                        out score
                                        );
                                        RadiusScaleScoreList[i, 1] = (score * 100).TupleInt();
                                        RadiusScaleScoreList[i, 2] = 1;

                                        // Simulation일 경우에만
                                        if (fCamera.pMain.fMain.fInitSetting.SimMode)
                                            fCamera.ACamera.Image = hoOriginalImage;
                                    }
                                    else
                                    {
                                        HObject rawImage1;
                                        HOperatorSet.GenEmptyObj(out rawImage1);
                                        if (fCamera.pMain.fMain.fInitSetting.SimMode)
                                        {
                                            rawImage1 = mhoImage;
                                        }
                                        else
                                        {
                                            rawImage1 = fCamera.ACamera.Image;
                                        }

                                        HOperatorSet.FindNccModel(
                                        rawImage1,
                                        ModelIDList[i],
                                        model.ModelParam.MinAngle,
                                        model.ModelParam.MaxAngle,
                                        model.ModelParam.ModelFinding.MinScore,
                                        1,
                                        model.ModelParam.ModelFinding.MaxOverlap,
                                        model.ModelParam.ModelFinding.SubPixel,
                                        model.ModelParam.ModelFinding.NumLevels,
                                        out row,
                                        out col,
                                        out angle,
                                        out score
                                        );
                                        RadiusScaleScoreList[i, 1] = (score * 100).TupleInt();
                                        RadiusScaleScoreList[i, 2] = 1;
                                    }
                                    break;

                                case CEnum.eMATCHTYPE.SHAPE:
                                    HObject rawImage2;
                                    HOperatorSet.GenEmptyObj(out rawImage2);
                                    if (fCamera.pMain.fMain.fInitSetting.SimMode)
                                    {
                                        rawImage2 = mhoImage;
                                    }
                                    else
                                    {
                                        rawImage2 = fCamera.ACamera.Image;
                                    }

                                    HOperatorSet.FindAnisoShapeModel(
                                        rawImage2,
                                        ModelIDList[i],
                                        model.ModelParam.MinAngle,
                                        model.ModelParam.MaxAngle,
                                        model.ModelParam.MinScale,
                                        model.ModelParam.MaxScale,
                                        model.ModelParam.MinScale,
                                        model.ModelParam.MaxScale,
                                        model.ModelParam.ModelFinding.MinScore,
                                        1,
                                        model.ModelParam.ModelFinding.MaxOverlap,
                                        model.ModelParam.ModelFinding.SubPixel,
                                        model.ModelParam.ModelFinding.NumLevels,
                                        model.ModelParam.ModelFinding.Greediness,
                                        out row,
                                        out col,
                                        out angle,
                                        out scale1,
                                        out scale2,
                                        out score
                                        );
                                    RadiusScaleScoreList[i, 1] = (score * 100).TupleInt();
                                    RadiusScaleScoreList[i, 2] = scale1;
                                    break;
                            }
                        }
                        catch (Exception eThreadShape)
                        {
                            model = AppliedSelectModelList[(int)meModelType];

                            //fAlarm.pfAlarm.SaveAlarm
                            //    ("Camera" + fCamera.ACamera.CamNo + " Matching Error",
                            //    model.ModelParam.MatchType.ToString() + " Mode : " + AppliedSelectModelList[(int)meModelType].ModelParam.MatchType.ToString() + " Matching is invalid.",
                            //    eThreadShape.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.WARNING);

                            model.MatchResult.Row = 0.0;
                            model.MatchResult.Col = 0.0;
                            model.MatchResult.Angle = 0.0;
                            model.MatchResult.Scale = 0.0;
                            model.MatchResult.Score = 0;
                            model.MatchResult.FindMark = 0;
                        }
                    }

                    // Scale값을 통해 모델생성할지를 결정함
                    bool OkModelFlag = false;
                    for (int i = 0; i < countmodels; i++)
                    {
                        if (model.ModelParam.MinScale <= RadiusScaleScoreList[i, 2] && RadiusScaleScoreList[i, 2]  <= model.ModelParam.MaxScale)
                        {
                            OkModelFlag = true;
                        }
                    }
                    if (OkModelFlag)
                    {
                        // 등록된 스코어들 중 최대값을 찾아 해당하는 Radius와 ModelID, Model이미지를 저장함
                        for (int i = 0; i < countmodels; i++)
                        {
                            if (max < RadiusScaleScoreList[i, 1])
                            {
                                max = (int)RadiusScaleScoreList[i, 1];
                                maxIndex = i;
                            }
                        }
                        CStruct.ModelList createModel = new CStruct.ModelList();
                        createModel = model;
                        createModel.ModelParam.ModelDrawing.Radius = RadiusScaleScoreList[maxIndex, 0];
                        model = createModel;

                        // 모델파일 생성
                        SaveModelFile(DrawList[maxIndex], model, model.ModelParam.MatchType);
                        // 등록된 모델 이미지
                        SaveImage(DrawList[maxIndex], model.ModelPath + "\\" + model.ModelName);
                        // 모델 그리기 & 찾기 파라미터/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                        cFileIni.Set("Mask Model Drawing", "Radius", model.ModelParam.ModelDrawing.Radius.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        // 모델 재적용 
                        switch (model.ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY:
                                HOperatorSet.ReadNccModel(mstCurrentSelectModelList.ModelPath + "\\" + mstCurrentSelectModelList.ModelName + ".ncm", out mhvModelID[(int)meModelType]);
                                break;

                            case CEnum.eMATCHTYPE.SHAPE:
                                HOperatorSet.ReadShapeModel(mstCurrentSelectModelList.ModelPath + "\\" + mstCurrentSelectModelList.ModelName + ".shm", out mhvModelID[(int)meModelType]);
                                HOperatorSet.GetShapeModelContours(out mhoModelXLD, mhvModelID[(int)meModelType], 1);
                                break;
                        }
                        // 파라미터 Display 갱신
                        GetModelParamDisp(CEnum.eALIGNMODELTYPE.GLASS, model);

                        // List변수에 해당모델 변수를 대체
                        bool blnMatchOk = false;
                        int indexPosition = 0;
                        switch (model.ModelParam.MatchType)
                        {
                            case CEnum.eMATCHTYPE.GRAY:
                                // List변수에 해당모델 변수를 추가/대체
                                if (fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Count <= 0)
                                    fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Add(model);
                                else
                                {
                                    blnMatchOk = false;
                                    indexPosition = 0;
                                    for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Count; i++)
                                    {
                                        // 동일한 이름의 model이름이 있는지 찾아보고 Ok일 경우 해당위치에 변수를 대체
                                        if (model.ModelName == fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY][i].ModelName)
                                        {
                                            indexPosition = i;
                                            blnMatchOk = true;
                                        }
                                    }
                                    // 매칭된 조건에 변수 대체
                                    if (blnMatchOk)
                                        fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY][indexPosition] = model;
                                    // 매칭된 부분이 없으니 신규변수 추가
                                    else
                                        fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Add(model);
                                }
                                break;

                            case CEnum.eMATCHTYPE.SHAPE:
                                // List변수에 해당모델 변수를 추가/대체
                                if (fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Count <= 0)
                                    fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Add(model);
                                else
                                {
                                    blnMatchOk = false;
                                    indexPosition = 0;
                                    for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Count; i++)
                                    {
                                        // 동일한 이름의 model이름이 있는지 찾아보고 Ok일 경우 해당위치에 변수를 대체
                                        if (model.ModelName == fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE][i].ModelName)
                                        {
                                            indexPosition = i;
                                            blnMatchOk = true;
                                        }
                                    }
                                    // 매칭된 조건에 변수 대체
                                    if (blnMatchOk)
                                        fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE][indexPosition] = model;
                                    // 매칭된 부분이 없으니 신규변수 추가
                                    else
                                        fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Add(model);
                                }
                                break;
                        }
                        // 추가된 모델에 대해 파일 업데이트 진행
                        ModelListUpdate(meMatchType, meModelType);

                        hModelDisplay.HalconWindow.DispObj(DrawList[maxIndex]);
                        hModelDisplay.SetFullImagePart();
                        MessageHDisplay(mhvWindowHandle, "Complete Auto Create Modeling", "image", 10, 10, "green", "false");
                    }
                    if (!OkModelFlag)
                    {
                        hModelDisplay.HalconWindow.DispObj(DrawList[0]);
                        hModelDisplay.SetFullImagePart();
                        MessageHDisplay(mhvWindowHandle, "Failed to Auto Create Modeling", "image", 10, 10, "red", "false");
                    }
                    Invoke((MethodInvoker)delegate ()
                    {
                        // 제어창 비활성화
                        this.Enabled = true;
                    });
                }
                // Auto동작 중 사용되는 CreateModel일 경우 해당 다이얼로그를 닫아준다.
                if (mblnAutoDialogCloseFlag)
                {
                    mblnAutoDialogCloseFlag = false;
                    Invoke((MethodInvoker)delegate ()
                    {
                        if (fCamera.pMain.fAlign.ProcessAfterLive)
                            fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                        else
                            fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                        fCamera.pMain.fMain.Enabled = true;
                        base.Hide();
                    });
                }
                Thread.Sleep(500);
            }
            
        }
        private void SetCreateModel(CEnum.eALIGNMODELTYPE modeltype, CEnum.eMATCHTYPE matchtype)
        {
            CStruct.ModelList model = new CStruct.ModelList();

            // UI의 정보에 맞게 ModelList작성
            model.ModelName = tbModelName.Text;
            switch (modeltype)
            {
                case CEnum.eALIGNMODELTYPE.GLASS:
                    // Drawing
                    model.ModelParam.ModelDrawing.SizeX = (double)nud_SizeX.Value;
                    model.ModelParam.ModelDrawing.SizeY = (double)nud_SizeY.Value;
                    model.ModelParam.ModelDrawing.Depth = (double)nud_Depth.Value;
                    model.ModelParam.ModelDrawing.Boader = (double)nud_Border.Value;
                    model.ModelParam.ModelDrawing.PixelResolution = (double)nud_PixlResolution.Value;
                    model.ModelParam.ModelDrawing.ModelingCount = (int)nud_ModelingCount.Value;
                    model.ModelParam.ModelDrawing.Ratio = (int)nud_Ratio.Value;
                    break;
            }

            switch (matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    model.ModelParam.MinAngle = (double)nub_ModelAngleMin.Value;
                    model.ModelParam.MaxAngle = (double)nub_ModelAngleMax.Value;
                    if (cb_GrayMetric.SelectedItem == null)
                        model.ModelParam.Metric = cb_GrayMetric.Items[0].ToString();
                    else
                        model.ModelParam.Metric = cb_GrayMetric.SelectedItem.ToString();
                    
                    // Finding
                    model.ModelParam.ModelFinding.MinScore = (double)nud_MinScore.Value;
                    model.ModelParam.ModelFinding.MaxOverlap = (double)nud_MaxOverlap.Value;
                    model.ModelParam.ModelFinding.NumLevels = (int)nud_NumLevels.Value;
                    model.ModelParam.ModelFinding.SubPixel = cb_GraySubPixel.SelectedItem.ToString();
                    model.ModelParam.ModelFinding.Mult = (double)nud_Mult.Value;
                    model.ModelParam.ModelFinding.MultOption = cbMultOptionEnable.Checked;
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    model.ModelParam.MinAngle = (double)nub_ModelAngleMin.Value;
                    model.ModelParam.MaxAngle = (double)nub_ModelAngleMax.Value;
                    model.ModelParam.MinScale = (double)nub_ModelScaleMin.Value;
                    model.ModelParam.MaxScale = (double)nub_ModelScaleMax.Value;
                    model.ModelParam.ConstratMin = (HTuple)nud_ContrastMin.Value;
                    model.ModelParam.Constrat = (HTuple)nud_Contrast.Value;
                    model.ModelParam.ContrastAuto = cboxContrastAuto.Checked;
                    model.ModelParam.ContrastMinAuto = cboxContrastMinAuto.Checked;
                    if (cb_ShapeMetric.SelectedItem == null)
                        model.ModelParam.Metric = cb_ShapeMetric.Items[0].ToString();
                    else
                        model.ModelParam.Metric = cb_ShapeMetric.SelectedItem.ToString();

                    // Finding
                    model.ModelParam.ModelFinding.MinScore = (double)nud_MinScore.Value;
                    model.ModelParam.ModelFinding.MaxOverlap = (double)nud_MaxOverlap.Value;
                    model.ModelParam.ModelFinding.NumLevels = (int)nud_NumLevels.Value;
                    model.ModelParam.ModelFinding.SubPixel = cb_ShapeSubPixel.SelectedItem.ToString();
                    model.ModelParam.ModelFinding.Greediness = (double)nud_Greediness.Value;
                    break;
            }
            
            if (cbReverse.SelectedItem == null)
                model.ModelParam.BackImage = CEnum.eBACKGROUND.WHITE;
            else
            {
                switch (cbReverse.SelectedItem)
                {
                    case "BackGround_White": model.ModelParam.BackImage = CEnum.eBACKGROUND.WHITE; break;
                    case "BackGround_Black": model.ModelParam.BackImage = CEnum.eBACKGROUND.BLACK; break;
                }
            }
            switch(matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    model.ModelParam.MatchType = CEnum.eMATCHTYPE.GRAY;
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                        model.ModelPath = fCamera.GLASS_MODEL_PATH + "Gray";
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    model.ModelParam.MatchType = CEnum.eMATCHTYPE.SHAPE;
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                        model.ModelPath = fCamera.GLASS_MODEL_PATH + "Shape";
                    break;
            }

            HObject ho_Save;
            HOperatorSet.GenEmptyObj(out ho_Save);
            HOperatorSet.CopyImage(MergerObject(mhoListModelObj), out ho_Save);

            try
            {
                if (model.ModelParam.BackImage == CEnum.eBACKGROUND.WHITE)
                    HOperatorSet.InvertImage(ho_Save, out ho_Save);

                // 모델파일 생성
                SaveModelFile(ho_Save, model, matchtype);
                // 등록된 모델 이미지
                SaveImage(ho_Save, model.ModelPath + "\\" + model.ModelName);

                // 등록모델에 대한 ini파일생성
                // 모델생성 파라미터/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                cFileIni.Set("Model Parameters", "MatchType", model.ModelParam.MatchType.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                cFileIni.Set("Model Parameters", "MinAngle", model.ModelParam.MinAngle.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                cFileIni.Set("Model Parameters", "MaxAngle", model.ModelParam.MaxAngle.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);

                switch(matchtype)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        cFileIni.Set("Model Parameters", "Metric", model.ModelParam.Metric.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "BackImage", model.ModelParam.BackImage.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        cFileIni.Set("Model Parameters", "MinScale", model.ModelParam.MinScale.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "MaxScale", model.ModelParam.MaxScale.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "ConstratMin", model.ModelParam.ConstratMin.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "Constrat", model.ModelParam.Constrat.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "ContrastAuto", model.ModelParam.ContrastAuto.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "ContrastMinAuto", model.ModelParam.ContrastMinAuto.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "Metric", model.ModelParam.Metric.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "BackImage", model.ModelParam.BackImage.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;
                }

                // 모델 그리기 & 찾기 파라미터/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                switch(modeltype)
                {
                    case CEnum.eALIGNMODELTYPE.GLASS:
                        cFileIni.Set("Glass Model Drawing", "SizeX", model.ModelParam.ModelDrawing.SizeX.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing", "SizeY", model.ModelParam.ModelDrawing.SizeY.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing", "Depth", model.ModelParam.ModelDrawing.Depth.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing", "Boader", model.ModelParam.ModelDrawing.Boader.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing", "PixelResolution", model.ModelParam.ModelDrawing.PixelResolution.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing", "ModelingCount", model.ModelParam.ModelDrawing.ModelingCount.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing", "Ratio", model.ModelParam.ModelDrawing.Ratio.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;
                }
                switch (matchtype)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        cFileIni.Set("Gray Model Finding", "MinScore", model.ModelParam.ModelFinding.MinScore.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding", "MaxOverlap", model.ModelParam.ModelFinding.MaxOverlap.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding", "NumLevels", model.ModelParam.ModelFinding.NumLevels.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding", "SubPixel", model.ModelParam.ModelFinding.SubPixel, model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding", "Mult", model.ModelParam.ModelFinding.Mult.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding", "MultOption", model.ModelParam.ModelFinding.MultOption.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        cFileIni.Set("Shape Model Finding", "MinScore", model.ModelParam.ModelFinding.MinScore.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "MaxOverlap", model.ModelParam.ModelFinding.MaxOverlap.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "NumLevels", model.ModelParam.ModelFinding.NumLevels.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "SubPixel", model.ModelParam.ModelFinding.SubPixel, model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "Greediness", model.ModelParam.ModelFinding.Greediness.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;
                }
            }
            catch
            {
                //fAlarm.pfAlarm.SaveAlarm("Model Creation is failed", "Check your Templete Model Image", "", ALARM_TYPE.ABORT);
            }

            // List변수에 해당모델 변수를 추가/대체
            bool blnMatchOk = false;
            int indexPosition = 0;
            switch (matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                    {
                        // List변수에 해당모델 변수를 추가/대체
                        if (fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Count <= 0)
                            fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Add(model);
                        else
                        {
                            blnMatchOk = false;
                            indexPosition = 0;
                            for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Count; i++)
                            {
                                // 동일한 이름의 model이름이 있는지 찾아보고 Ok일 경우 해당위치에 변수를 대체
                                if (model.ModelName == fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY][i].ModelName)
                                {
                                    indexPosition = i;
                                    blnMatchOk = true;
                                }
                            }
                            // 매칭된 조건에 변수 대체
                            if (blnMatchOk)
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY][indexPosition] = model;
                            // 매칭된 부분이 없으니 신규변수 추가
                            else
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Add(model);
                        }
                    }
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                    {
                        // List변수에 해당모델 변수를 추가/대체
                        if (fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Count <= 0)
                            fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Add(model);
                        else
                        {
                            blnMatchOk = false;
                            indexPosition = 0;
                            for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Count; i++)
                            {
                                // 동일한 이름의 model이름이 있는지 찾아보고 Ok일 경우 해당위치에 변수를 대체
                                if (model.ModelName == fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE][i].ModelName)
                                {
                                    indexPosition = i;
                                    blnMatchOk = true;
                                }
                            }
                            // 매칭된 조건에 변수 대체
                            if (blnMatchOk)
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE][indexPosition] = model;
                            // 매칭된 부분이 없으니 신규변수 추가
                            else
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Add(model);
                        }
                    }
                    break;
            }
            // 추가된 모델에 대해 파일 업데이트 진행
            ModelListUpdate(meMatchType, meModelType);
        }

        // 현재 적용된 ModelList를 기준으로 Matching을 진행하며, public으로 다른 클래스에서도 접근 가능
        // 적용된 변수는 AppliedSelectModelList안에 선언되어 있다.
        public void SetModelFind(CEnum.eALIGNMODELTYPE modeltype)
        {
            //찾을 모델의 이미지 외부에 있을지에 대한 여부를 판별 (True / False)
            HOperatorSet.SetSystem("border_shape_models", "true");
            CStruct.ModelList model;
            try
            {
                HTuple modelId = mhvModelID[(int)modeltype];
                HTuple row, col, angle, score, scale;
                model = AppliedSelectModelList[(int)modeltype];

                if (modelId == null)
                {
                    //fAlarm.pfAlarm.SaveAlarm("Camera" + fCamera.ACamera.CamNo, "적용할 모델ID가 없습니다", "", ALARM_TYPE.WARNING);
                    return;
                }
                switch(model.ModelParam.MatchType)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        // 선처리작업
                        if (model.ModelParam.ModelFinding.MultOption)
                        {
                            HObject hoInvertImage, hoMultImage, hoOriginalImage;
                            HOperatorSet.GenEmptyObj(out hoInvertImage);
                            HOperatorSet.GenEmptyObj(out hoMultImage);
                            HOperatorSet.GenEmptyObj(out hoOriginalImage);
                            hoOriginalImage = fCamera.ACamera.Image;
                            HOperatorSet.InvertImage(fCamera.ACamera.Image, out hoInvertImage);
                            HOperatorSet.MultImage(hoInvertImage, hoInvertImage, out hoMultImage, model.ModelParam.ModelFinding.Mult, 0);
                            HOperatorSet.InvertImage(hoMultImage, out hoMultImage);
                            //fCamera.ACamera.Image = hoMultImage;

                            HOperatorSet.FindNccModel(
                            hoMultImage,
                            modelId,
                            model.ModelParam.MinAngle,
                            model.ModelParam.MaxAngle,
                            model.ModelParam.ModelFinding.MinScore,
                            1,
                            model.ModelParam.ModelFinding.MaxOverlap,
                            model.ModelParam.ModelFinding.SubPixel,
                            model.ModelParam.ModelFinding.NumLevels,
                            out row,
                            out col,
                            out angle,
                            out score
                            );
                            model.MatchResult.Row = row;
                            model.MatchResult.Col = col;
                            model.MatchResult.Angle = angle;
                            model.MatchResult.Scale = 1;
                            model.MatchResult.Score = (score * 100).TupleInt();
                            model.MatchResult.FindMark = 1;

                            // Simulation일 경우에만
                            if (fCamera.pMain.fMain.fInitSetting.SimMode)
                                fCamera.ACamera.Image = hoOriginalImage;
                        }
                        else
                        {
                            HOperatorSet.FindNccModel(
                            fCamera.ACamera.Image,
                            modelId,
                            model.ModelParam.MinAngle,
                            model.ModelParam.MaxAngle,
                            model.ModelParam.ModelFinding.MinScore,
                            1,
                            model.ModelParam.ModelFinding.MaxOverlap,
                            model.ModelParam.ModelFinding.SubPixel,
                            model.ModelParam.ModelFinding.NumLevels,
                            out row,
                            out col,
                            out angle,
                            out score
                            );
                            model.MatchResult.Row = row;
                            model.MatchResult.Col = col;
                            model.MatchResult.Angle = angle;
                            model.MatchResult.Scale = 1;
                            model.MatchResult.Score = (score * 100).TupleInt();
                            model.MatchResult.FindMark = 1;
                        }
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        HOperatorSet.FindAnisoShapeModel(
                            fCamera.ACamera.Image,
                            modelId,
                            model.ModelParam.MinAngle,
                            model.ModelParam.MaxAngle,
                            model.ModelParam.MinScale,
                            model.ModelParam.MaxScale,
                            model.ModelParam.MinScale,
                            model.ModelParam.MaxScale,
                            model.ModelParam.ModelFinding.MinScore,
                            1,
                            model.ModelParam.ModelFinding.MaxOverlap,
                            model.ModelParam.ModelFinding.SubPixel,
                            model.ModelParam.ModelFinding.NumLevels,
                            model.ModelParam.ModelFinding.Greediness,
                            out row,
                            out col,
                            out angle,
                            out scale,
                            out scale,
                            out score
                            );
                        model.MatchResult.Row = row;
                        model.MatchResult.Col = col;
                        model.MatchResult.Angle = angle;
                        model.MatchResult.Scale = scale;
                        model.MatchResult.Score = (score * 100).TupleInt();
                        model.MatchResult.FindMark = 1;
                        break;
                }
            }
            catch (Exception eThreadShape)
            {
                model = AppliedSelectModelList[(int)modeltype];

                //fAlarm.pfAlarm.SaveAlarm
                //    ("Camera" + fCamera.ACamera.CamNo + " Matching Error",
                //    modeltype.ToString() + " Mode : " + AppliedSelectModelList[(int)modeltype].ModelParam.MatchType.ToString() + " Matching is invalid.",
                //    eThreadShape.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.WARNING);

                model.MatchResult.Row = 0.0;
                model.MatchResult.Col = 0.0;
                model.MatchResult.Angle = 0.0;
                model.MatchResult.Scale = 0.0;
                model.MatchResult.Score = 0;
                model.MatchResult.FindMark = 0;
            }
            AppliedSelectModelList[(int)modeltype] = model;
        }

        private void SaveImage(HObject hObject, string strPath)
        {
            HImage save = new HImage(hObject);
            save.WriteImage("bmp", 0, strPath + ".bmp");
        }

        private void SaveModelFile(HObject hObject, CStruct.ModelList model, CEnum.eMATCHTYPE matchtype)
        {
            HObject ho_model;
            HOperatorSet.GenEmptyObj(out ho_model);

            HTuple modelID;

            HTuple htContrast       = model.ModelParam.ContrastAuto ? (HTuple)"auto" : model.ModelParam.Constrat;
            HTuple htContrastMin    = model.ModelParam.ContrastMinAuto ? (HTuple)"auto" : model.ModelParam.ConstratMin;

            HOperatorSet.CopyImage(hObject, out ho_model);
            
            double dRadianMin = Math.PI * model.ModelParam.MinAngle / 180.0;
            double dRadianMax = Math.PI * model.ModelParam.MaxAngle / 180.0;

            switch(matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    HOperatorSet.CreateNccModel(
                                                ho_model,
                                                "auto",
                                                dRadianMin,
                                                dRadianMax,
                                                "auto",
                                                model.ModelParam.Metric,
                                                out modelID
                                                );
                    HOperatorSet.WriteNccModel(modelID, model.ModelPath + "\\" + model.ModelName + ".ncm");
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    //HOperatorSet.CreateScaledShapeModel(ho_model, "auto", dRadianMin, dRadianMax, "auto", dScaleMin, dScaleMax, "auto", "auto", cb_Metric.SelectedItem.ToString(), htContrast, htContrastMin, out modelID);
                    HOperatorSet.CreateAnisoShapeModel(
                        ho_model,
                        "auto",
                        dRadianMin,
                        dRadianMax,
                        "auto",
                        model.ModelParam.MinScale,
                        model.ModelParam.MaxScale,
                        "auto",
                        model.ModelParam.MinScale,
                        model.ModelParam.MaxScale,
                        "auto",
                        "auto",
                        model.ModelParam.Metric,
                        htContrast,
                        htContrastMin,
                        out modelID
                        );
                    HOperatorSet.WriteShapeModel(modelID, model.ModelPath + "\\" + model.ModelName + ".shm");
                    break;
            }
            
        }

        private void S_FORM_CAMERA_MODEL_CREATE_Load(object sender, EventArgs e)
        {
            Point point;
            switch (meModelType)
            {
                case CEnum.eALIGNMODELTYPE.GLASS:
                    panelMaskDraw.Visible = false;
                    point = new Point(4, 10);
                    panelGlassDraw.Location = point;
                    panelGlassDraw.Visible = true;
                    nud_Depth.Visible = true;
                    break;
            }
            switch(meMatchType)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    if (ModelCreateType == CEnum.eMODELCREATETYPE.ROI)
                    {
                        tabControlCreateRoiModel.SelectedIndex = 1;
                        ShowUI(meMatchType, ModelCreateType);                        
                    }
                    else
                    {
                        tabControlCreateRoiModel.SelectedIndex = 0;
                        panelShapeDraw.Visible = false;
                        point = new Point(10, 100);
                        panelGrayDraw.Location = point;
                        panelGrayDraw.Visible = true;
                        point = new Point(215, 240);
                        panelGrayFind.Location = point;
                        panelShapeFind.Visible = false;
                        panelGrayFind.Visible = true;
                    }
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    if (ModelCreateType == CEnum.eMODELCREATETYPE.ROI)
                    {
                        tabControlCreateRoiModel.SelectedIndex = 1;
                        ShowUI(meMatchType, ModelCreateType);
                    }
                    else
                    {
                        tabControlCreateRoiModel.SelectedIndex = 0;
                        panelGrayDraw.Visible = false;
                        point = new Point(10, 100);
                        panelShapeDraw.Location = point;
                        panelShapeDraw.Visible = true;
                        point = new Point(215, 240);
                        panelShapeFind.Location = point;
                        panelShapeFind.Visible = true;
                        panelGrayFind.Visible = false;
                    }
                    break;
            }
            lbCurrentSelectModel.Text = 
                "Applied Model ▶ " + 
                AppliedSelectModelList[(int)meModelType].ModelName + " (" + 
                AppliedSelectModelList[(int)meModelType].ModelParam.MatchType.ToString() + " Matching)";
            ModelListUpdate(meMatchType, meModelType);
            GetModelParamDisp(meModelType, AppliedSelectModelList[(int)meModelType]);

        }

        private HObject DrawCrossCreateModel(double x, double y, double depth, double border, double resolution)
        {
            HObject ho_BackGround, ho_Result;
            HOperatorSet.GenEmptyObj(out ho_BackGround);
            HOperatorSet.GenEmptyObj(out ho_Result);
            HTuple outerRectID;
            HTuple htRectID1;
            HTuple htRectID2;
            double dSizeX = x / resolution;
            double dSizeY = y / resolution;
            double dDepth = depth / resolution;
            double dBorder = border / resolution;

            try
            {
                HOperatorSet.CreateDrawingObjectRectangle1(0, 0, dSizeY + (dBorder * 2), dSizeX + (dBorder * 2), out outerRectID);
                HOperatorSet.GetDrawingObjectIconic(out ho_BackGround, outerRectID);
                HOperatorSet.RegionToBin(ho_BackGround, out ho_BackGround, 0, 255, dSizeX + (dBorder * 2), dSizeY + (dBorder * 2));

                HObject hoRect1, hoRect2;
                HOperatorSet.GenEmptyObj(out hoRect1);
                HOperatorSet.GenEmptyObj(out hoRect2);

                HOperatorSet.CreateDrawingObjectRectangle1(dBorder, ((dSizeX / 2) - (dDepth / 2)) + dBorder, dSizeY + dBorder, ((dSizeX / 2) + (dDepth / 2)) + dBorder, out htRectID1);
                HOperatorSet.GetDrawingObjectIconic(out hoRect1, htRectID1);
                HOperatorSet.RegionToBin(hoRect1, out hoRect1, 0, 255, dSizeX + (dBorder * 2), dSizeY + (dBorder * 2));
                HOperatorSet.SubImage(ho_BackGround, hoRect1, out ho_BackGround, 1, 255);

                HOperatorSet.CreateDrawingObjectRectangle1(((dSizeY / 2) - (dDepth / 2)) + dBorder, dBorder, ((dSizeY / 2) + (dDepth / 2)) + dBorder, dSizeX + dBorder, out htRectID2);
                HOperatorSet.GetDrawingObjectIconic(out hoRect2, htRectID2);
                HOperatorSet.RegionToBin(hoRect2, out hoRect2, 0, 255, dSizeX + (dBorder * 2), dSizeY + (dBorder * 2));
                HOperatorSet.SubImage(ho_BackGround, hoRect2, out ho_BackGround, 1, 255);

                HOperatorSet.CopyImage(ho_BackGround, out ho_Result);
            }
            catch
            {
                MessageBox.Show("파라미터 설정값이 잘못되었습니다.");
            }
            
            return ho_Result;
        }

        private HObject DrawSquareCreateModel(double x, double y, double border, double resolution)
        {
            HObject ho_BackGround, ho_Result;
            HOperatorSet.GenEmptyObj(out ho_BackGround);
            HOperatorSet.GenEmptyObj(out ho_Result);
            HTuple outerRectID;
            double dSizeX = x / resolution;
            double dSizeY = y / resolution;
            double dBorder = border / resolution;

            try
            {
                HOperatorSet.CreateDrawingObjectRectangle1(10, 10, (dSizeY + (dBorder * 2)) - 10, (dSizeX + (dBorder * 2)) - 10, out outerRectID);
                HOperatorSet.GetDrawingObjectIconic(out ho_BackGround, outerRectID);
                HOperatorSet.RegionToBin(ho_BackGround, out ho_BackGround, 255, 0, dSizeX + (dBorder * 2), dSizeY + (dBorder * 2));
                HOperatorSet.CopyImage(ho_BackGround, out ho_Result);
            }
            catch
            {
                MessageBox.Show("파라미터 설정값이 잘못되었습니다.");
            }

            return ho_Result;
        }

        private HObject DrawCircleCreateModel(double radius, double border, double resolution)
        {
            HObject ho_BackGround, ho_Result;
            HOperatorSet.GenEmptyObj(out ho_BackGround);
            HOperatorSet.GenEmptyObj(out ho_Result);
            HTuple outerCircleID;
            double dRadius = radius / resolution;
            double dBorder = border / resolution;
            try
            {
                HOperatorSet.CreateDrawingObjectCircle((dRadius + dBorder) / 2, (dRadius + dBorder) / 2, dRadius / 2, out outerCircleID);
                HOperatorSet.GetDrawingObjectIconic(out ho_BackGround, outerCircleID);
                HOperatorSet.RegionToBin(ho_BackGround, out ho_BackGround, 255, 0, (dRadius) + (dBorder * 2), (dRadius) + (dBorder * 2));
                HOperatorSet.CopyImage(ho_BackGround, out ho_Result);
                //HOperatorSet.contour
            }
            catch
            {
                MessageBox.Show("파라미터 설정값이 잘못되었습니다.");
            }

            return ho_Result;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (fCamera.pMain.fAlign.ProcessAfterLive)
                fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
            else
                fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;


            ShowUI(CEnum.eMATCHTYPE.NONE);







            fCamera.pMain.fMain.Enabled = true;






            base.Hide();
        }

        private void btnAutoModelCreate_Click(object sender, EventArgs e)
        {
            // Auto Modeling Start Flag 활성화
            mblnSetAutoCreateStartFlag = true;
        }

        private void ModelListUpdate(CEnum.eMATCHTYPE match, CEnum.eALIGNMODELTYPE model)
        {
            switch(match)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    Invoke((MethodInvoker)delegate ()
                    {
                        this.lvModelList.Items.Clear();
                        switch (model)
                        {
                            case CEnum.eALIGNMODELTYPE.GLASS:
                                foreach (FileInfo data in FileSearch(fCamera.GLASS_MODEL_PATH + "Gray", "*.ncm"))
                                {
                                    ListViewItem item = new ListViewItem(data.Name, 0);
                                    item.SubItems.Add(data.DirectoryName.ToString());
                                    item.SubItems.Add(data.LastWriteTime.ToString()); // 파일 마지막 수정날짜
                                    this.lvModelList.Items.Add(item);
                                }
                                break;
                        }
                    });
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    Invoke((MethodInvoker)delegate ()
                    {
                        this.lvModelList.Items.Clear();
                        switch (model)
                        {
                            case CEnum.eALIGNMODELTYPE.GLASS:
                                foreach (FileInfo data in FileSearch(fCamera.GLASS_MODEL_PATH + "Shape", "*.shm"))
                                {
                                    ListViewItem item = new ListViewItem(data.Name, 0);
                                    item.SubItems.Add(data.DirectoryName.ToString());
                                    item.SubItems.Add(data.LastWriteTime.ToString()); // 파일 마지막 수정날짜
                                    this.lvModelList.Items.Add(item);
                                }
                                break;
                        }
                    });
                    
                    break;
            }
        }
        private void btnModelROIRemove_Click(object sender, EventArgs e)
        {
            if (!fCamera.pMain.fTop.CheckProcessMode(sender, false))
                return;
            //cModelResearch.ModelTrack = CEnum.eMODELTRACK.ROI_REMOVE;
        }

        private void btnModelSet_Click(object sender, EventArgs e)
        {
            string section = String.Format("CAMERA{0}", fCamera.ACamera.CamNo);
            HOperatorSet.GenEmptyObj(out mhoModelXLD);

            try
            {
                if (MessageBox.Show("선택된 모델을 설정하시겠습니까?", "모델설정", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    switch (meMatchType)
                    {
                        case CEnum.eMATCHTYPE.GRAY:
                            HOperatorSet.ReadNccModel(mstCurrentSelectModelList.ModelPath + "\\" + mstCurrentSelectModelList.ModelName + ".ncm", out mhvModelID[(int)meModelType]);
                            break;

                        case CEnum.eMATCHTYPE.SHAPE:
                            HOperatorSet.ReadShapeModel(mstCurrentSelectModelList.ModelPath + "\\" + mstCurrentSelectModelList.ModelName + ".shm", out mhvModelID[(int)meModelType]);
                            HOperatorSet.GetShapeModelContours(out mhoModelXLD, mhvModelID[(int)meModelType], 1);
                            break;
                    }
                    if (meModelType == CEnum.eALIGNMODELTYPE.GLASS)
                    {
                        cFileIni.Set(section, "GlassSetModelName", mstCurrentSelectModelList.ModelName, CVar.PathVariable.CAMERA_INI, false);
                        cFileIni.Set(section, "GlassMatchType", meMatchType.ToString(), CVar.PathVariable.CAMERA_INI, false);
                    }

                    // 최종 선택된 모델이 정상설정될 경우 적용되고 있는 Model을 업데이트 해줌
                    switch (meModelType)
                    {
                        case CEnum.eALIGNMODELTYPE.GLASS:
                            AppliedSelectModelList[(int)CEnum.eALIGNMODELTYPE.GLASS] = mstCurrentSelectModelList;
                            break;
                    }

                    // 적용된 모델을 화면에 표시
                    lbCurrentSelectModel.Text = "Applied Model ▶ " + mstCurrentSelectModelList.ModelName + " (" + mstCurrentSelectModelList.ModelParam.MatchType.ToString() + " Matching)";
                    GetModelParamDisp(meModelType, mstCurrentSelectModelList);
                }
            }
            catch
            {
                //fAlarm.pfAlarm.SaveAlarm("모델적용 에러", "선택된 모델이 없습니다", "모델선택", ALARM_TYPE.ABORT);
            }
        }

        //private void btnSetFindModel_Click(object sender, EventArgs e)
        //{
        //    if (lvModelList.SelectedItems.Count == 0)
        //    {
        //        //fAlarm.pfAlarm.SaveAlarm("모델찾기 파라미터 설정 함수 에러", "파라미터를 설정하기 위해 선택된 모델이 없습니다.", "", ALARM_TYPE.ABORT);
        //        return;
        //    }
        //    SetFindModel(CurrentSelectModelList);
        //}

        private FileInfo[] FileSearch(string path, string type)
        {
            DirectoryInfo info = new DirectoryInfo(path);
            FileInfo[] ArrStrFile = info.GetFiles(type);
            return ArrStrFile;
        }

        /*
         * 설명 : Btn Contrl (Grab Image)
         * 변수 : ??
         * 출력 : None
         */
        private void btnRoiGrab_Click(object sender, EventArgs e)
        {
            if (!fCamera.pMain.fTop.CheckProcessMode(sender, false))
                return;

            GrabRoiImage();
        }

        /*
         * 설명 : Btn Contrl (Roi Set)
         * 변수 : ??
         * 출력 : None
         */
        private void btnRoiSet_Click(object sender, EventArgs e)
        {
            if (!fCamera.pMain.fTop.CheckProcessMode(sender, false))
                return;

            //예외 처리
            if (tbModelName.Text == "")
            {
                //fAlarm.pfAlarm.SaveAlarm("모델생성 함수 에러", "생성할 모델 이름이 없습니다", "모델이름을 작성한 후 생성해주세요.", ALARM_TYPE.ABORT);
                return;
            }
            switch(meMatchType)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    if (cb_RoiGrayMetric.SelectedItem == null || cb_RoiGraySubPixel.SelectedItem == null)
                    {
                        //fAlarm.pfAlarm.SaveAlarm("모델생성 함수 에러", "파라미터를 설정 후 생성해주세요", "", ALARM_TYPE.ABORT);
                        return;
                    }
                    else    break;
                case CEnum.eMATCHTYPE.SHAPE:
                    if (cb_RoiShapeMetric.SelectedItem == null || cb_RoiShapeSubPixel.SelectedItem == null)
                    {
                        //fAlarm.pfAlarm.SaveAlarm("모델생성 함수 에러", "파라미터를 설정 후 생성해주세요", "", ALARM_TYPE.ABORT);
                        return;
                    }
                    else    break;
            }

            HOperatorSet.GenEmptyObj(out mhoImageROI);
            HOperatorSet.GenEmptyObj(out mhoReducedROI);
            HOperatorSet.GenEmptyObj(out mhoGrabImage);

            mhoImageROI.Dispose();
            mhoReducedROI.Dispose();
            mhoGrabImage.Dispose();

            HOperatorSet.GetDrawingObjectIconic(out mhoImageROI, mhvDrawROI);
            HOperatorSet.DetachDrawingObjectFromWindow(mhvWindowHandle, mhvDrawROI);
            HOperatorSet.ReduceDomain(mhoImage, mhoImageROI, out mhoReducedROI);

            // 이전에 전처리 기능을 추가해야 하나?

            // 모델생성시 Find관련 파라미터도 모두 생성
            SetCreateRoiModel(meModelType, meMatchType, mhoReducedROI);

            MessageBox.Show("모델이 등록되었습니다.");
        }

        /*
         * 설명 : Grab ROI Image 
         * 변수 : ??
         * 출력 : None
         */
        private void GrabRoiImage()
        {
            try
            {
                if (mhvDrawROI != null)                                 HOperatorSet.ClearDrawingObject(mhvDrawROI);
                if (mhvDrawROI != null && mhvDrawROI.Length != 0)       HOperatorSet.ClearDrawingObject(mhvDrawROI);
                mhvDrawROI = null;
            }
            catch
            {
            }

            //초기화
            mhoListModelObj.Clear();
            hModelDisplay.HalconWindow.ClearWindow();
            UpdateDisplay(mhoListModelObj);

            // 시뮬레이션(카메라 연결X) 모드일 경우
            if (!fCamera.ACamera.FgState)
            {
                GrabRoiImage_Simulation();
            }
            // 카메라 연결 모드일 경우
            else
            {
                GrabRoiImage_Real();
            }

            HOperatorSet.CreateDrawingObjectRectangle1(200, 200, 320, 320, out mhvDrawROI);
            HOperatorSet.AttachDrawingObjectToWindow(mhvWindowHandle, mhvDrawROI);
        }                   

        /*
         * 설명 : Grab ROI Image Simulation
         * 변수 : ??
         * 출력 : None
         */
        private void GrabRoiImage_Simulation()
        {
            SimulationMode();

            mhoListModelObj.Add(mhoImage);
            UpdateDisplay(mhoListModelObj);
        }

        /*
         * 설명 : Grab ROI Image Real Camera
         * 변수 : ??
         * 출력 : None
         */
        private void GrabRoiImage_Real()
        {
            HOperatorSet.ClearAllTemplates();
            fCamera.ACamera.StartGrabImage();
            for (int i = 0; i < 2; i++)
            {
                // 소프트 트리거 동작
                fCamera.ACamera.SWTriggerDoForce();
                // 이미지 Grab 수행
                fCamera.ACamera.GrabImage();
            }

            mhoListModelObj.Add(fCamera.ACamera.Image);
            UpdateDisplay(mhoListModelObj);
        }

        /*
         * 설명 : Set Create Roi Model
         * 변수 : ??
         * 출력 : None
         */
        private void SetCreateRoiModel(CEnum.eALIGNMODELTYPE modeltype, CEnum.eMATCHTYPE matchtype, HObject RoiObject)
        {
            HObject ho_Save;                                        // Roi를 저장할 Object
            HOperatorSet.GenEmptyObj(out ho_Save);                  // Object 초기화
            CStruct.ModelList model = new CStruct.ModelList();      // Roi 설정에 필요한 Model 정보 리스트

            // UI의 정보에 맞게 ModelList작성
            model.ModelName = tbModelName.Text;
            switch (modeltype)
            {
                case CEnum.eALIGNMODELTYPE.GLASS:
                    // 마우스를 이용하여 Roi 영역을 추출 하기 때문에 해당 값을 설정하지 않음.
                    model.ModelParam.ModelDrawing.SizeX             = 0;
                    model.ModelParam.ModelDrawing.SizeY             = 0;
                    model.ModelParam.ModelDrawing.Depth             = 0;
                    model.ModelParam.ModelDrawing.Boader            = 0;
                    model.ModelParam.ModelDrawing.PixelResolution   = 0;
                    model.ModelParam.ModelDrawing.ModelingCount     = 0;
                    model.ModelParam.ModelDrawing.Ratio             = 0;
                    break;
            }

            switch (matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    // Angle Min, Max
                    model.ModelParam.MinAngle                   = (double)nub_RoiAngleMin.Value;
                    model.ModelParam.MaxAngle                   = (double)nub_RoiAngleMax.Value;
                    // GrayMetric
                    if (cb_RoiGrayMetric.SelectedItem == null)
                        model.ModelParam.Metric = cb_RoiGrayMetric.Items[0].ToString();     
                    else
                        model.ModelParam.Metric = cb_RoiGrayMetric.SelectedItem.ToString();
                    // Finding
                    model.ModelParam.ModelFinding.MinScore      = (double)nud_RoiMinScore.Value;
                    model.ModelParam.ModelFinding.MaxOverlap    = (double)nud_RoiMaxOverlap.Value;
                    model.ModelParam.ModelFinding.NumLevels     = (int)nud_RoiNumLevels.Value;
                    model.ModelParam.ModelFinding.SubPixel      = cb_RoiGraySubPixel.SelectedItem.ToString();
                    model.ModelParam.ModelFinding.Mult          = (double)nud_RoiMult.Value;
                    model.ModelParam.ModelFinding.MultOption    = cbRoiMultOptionEnable.Checked;
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    // Angle Min, Max
                    model.ModelParam.MinAngle                   = (double)nub_RoiAngleMin.Value;
                    model.ModelParam.MaxAngle                   = (double)nub_RoiAngleMax.Value;
                    model.ModelParam.MinScale                   = (double)nub_RoiScaleMin.Value;
                    model.ModelParam.MaxScale                   = (double)nub_RoiScaleMax.Value;
                    model.ModelParam.ConstratMin                = (HTuple)nud_RoiContrastMin.Value;
                    model.ModelParam.Constrat                   = (HTuple)nud_RoiContrast.Value;

                    model.ModelParam.ContrastAuto               = cboxRoiContrastAuto.Checked;
                    model.ModelParam.ContrastMinAuto            = cboxRoiContrastMinAuto.Checked;

                    if (cb_RoiShapeMetric.SelectedItem == null)
                        model.ModelParam.Metric = cb_RoiShapeMetric.Items[0].ToString();
                    else
                        model.ModelParam.Metric = cb_RoiShapeMetric.SelectedItem.ToString();

                    //Finding
                    model.ModelParam.ModelFinding.MinScore      = (double)nud_RoiMinScore.Value;
                    model.ModelParam.ModelFinding.MaxOverlap    = (double)nud_RoiMaxOverlap.Value;
                    model.ModelParam.ModelFinding.NumLevels     = (int)nud_RoiNumLevels.Value;


                    model.ModelParam.ModelFinding.SubPixel      = cb_RoiShapeSubPixel.SelectedItem.ToString();
                    model.ModelParam.ModelFinding.Greediness    = (double)nud_RoiGreediness.Value;

                    break;
            }

            // 마우스를 이용하여 Roi 영역을 추출 하기 때문에 해당 값을 설정하지 않음.
            model.ModelParam.BackImage = 0;
            
            switch (matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    model.ModelParam.MatchType = CEnum.eMATCHTYPE.GRAY;
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                        model.ModelPath = fCamera.GLASS_MODEL_PATH + "Gray";
                    else    break;

                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    model.ModelParam.MatchType = CEnum.eMATCHTYPE.SHAPE;
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                        model.ModelPath = fCamera.GLASS_MODEL_PATH + "Shape";
                    else break;

                    break;
            }

            // 마우스를 이용하여 설정한  Roi를 ho_Save Object 에 Copy
            HOperatorSet.CopyImage(RoiObject, out ho_Save);
            try
            {
                // 모델파일 생성
                SaveModelFile(ho_Save, model, matchtype);
                // 등록된 모델 이미지
                SaveImage(ho_Save, model.ModelPath + "\\" + model.ModelName);

                // 등록모델에 대한 ini파일생성
                // 모델생성 파라미터/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                cFileIni.Set("Model Parameters"     , "MatchType"    , model.ModelParam.MatchType.ToString()    , model.ModelPath + "\\" + model.ModelName + ".ini" , false);
                cFileIni.Set("Model Parameters"     , "MinAngle"     , model.ModelParam.MinAngle.ToString()     , model.ModelPath + "\\" + model.ModelName + ".ini" , false);
                cFileIni.Set("Model Parameters"     , "MaxAngle"     , model.ModelParam.MaxAngle.ToString()     , model.ModelPath + "\\" + model.ModelName + ".ini" , false);

                switch (matchtype)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        cFileIni.Set("Model Parameters" , "Metric"          , model.ModelParam.Metric.ToString()    , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters" , "BackImage"       , model.ModelParam.BackImage.ToString() , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        cFileIni.Set("Model Parameters", "MinScale"         , model.ModelParam.MinScale.ToString()          , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "MaxScale"         , model.ModelParam.MaxScale.ToString()          , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "ConstratMin"      , model.ModelParam.ConstratMin.ToString()       , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "Constrat"         , model.ModelParam.Constrat.ToString()          , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "ContrastAuto"     , model.ModelParam.ContrastAuto.ToString()      , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "ContrastMinAuto"  , model.ModelParam.ContrastMinAuto.ToString()   , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "Metric"           , model.ModelParam.Metric.ToString()            , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Model Parameters", "BackImage"        , model.ModelParam.BackImage.ToString()         , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;
                }

                // 모델 그리기 & 찾기 파라미터/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                switch (modeltype)
                {
                    case CEnum.eALIGNMODELTYPE.GLASS:
                        cFileIni.Set("Glass Model Drawing"  , "SizeX"           , model.ModelParam.ModelDrawing.SizeX.ToString()            , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing"  , "SizeY"           , model.ModelParam.ModelDrawing.SizeY.ToString()            , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing"  , "Depth"           , model.ModelParam.ModelDrawing.Depth.ToString()            , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing"  , "Boader"          , model.ModelParam.ModelDrawing.Boader.ToString()           , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing"  , "PixelResolution" , model.ModelParam.ModelDrawing.PixelResolution.ToString()  , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing"  , "ModelingCount"   , model.ModelParam.ModelDrawing.ModelingCount.ToString()    , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Glass Model Drawing"  , "Ratio"           , model.ModelParam.ModelDrawing.Ratio.ToString()            , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;
                }
                switch (matchtype)
                {
                    case CEnum.eMATCHTYPE.GRAY:
                        cFileIni.Set("Gray Model Finding"   , "MinScore"    , model.ModelParam.ModelFinding.MinScore.ToString()     , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding"   , "MaxOverlap"  , model.ModelParam.ModelFinding.MaxOverlap.ToString()   , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding"   , "NumLevels"   , model.ModelParam.ModelFinding.NumLevels.ToString()    , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding"   , "SubPixel"    , model.ModelParam.ModelFinding.SubPixel                , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding"   , "Mult"        , model.ModelParam.ModelFinding.Mult.ToString()         , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Gray Model Finding"   , "MultOption"  , model.ModelParam.ModelFinding.MultOption.ToString()   , model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;

                    case CEnum.eMATCHTYPE.SHAPE:
                        cFileIni.Set("Shape Model Finding", "MinScore"      , model.ModelParam.ModelFinding.MinScore.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "MaxOverlap"    , model.ModelParam.ModelFinding.MaxOverlap.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "NumLevels"     , model.ModelParam.ModelFinding.NumLevels.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "SubPixel"      , model.ModelParam.ModelFinding.SubPixel, model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        cFileIni.Set("Shape Model Finding", "Greediness"    , model.ModelParam.ModelFinding.Greediness.ToString(), model.ModelPath + "\\" + model.ModelName + ".ini", false);
                        break;
                }
            }
            catch
            {
                //fAlarm.pfAlarm.SaveAlarm("Model Creation is failed", "Check your Templete Model Image", "", ALARM_TYPE.ABORT);
            }

            // List변수에 해당모델 변수를 추가/대체
            bool blnMatchOk = false;
            int indexPosition = 0;
            switch (matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                    {
                        // List변수에 해당모델 변수를 추가/대체
                        if (fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Count <= 0)
                            fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Add(model);
                        else
                        {
                            blnMatchOk = false;
                            indexPosition = 0;
                            for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Count; i++)
                            {
                                // 동일한 이름의 model이름이 있는지 찾아보고 Ok일 경우 해당위치에 변수를 대체
                                if (model.ModelName == fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY][i].ModelName)
                                {
                                    indexPosition = i;
                                    blnMatchOk = true;
                                }
                            }
                            // 매칭된 조건에 변수 대체
                            if (blnMatchOk)
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY][indexPosition] = model;
                            // 매칭된 부분이 없으니 신규변수 추가
                            else
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.GRAY].Add(model);
                        }
                    }
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    if (modeltype == CEnum.eALIGNMODELTYPE.GLASS)
                    {
                        // List변수에 해당모델 변수를 추가/대체
                        if (fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Count <= 0)
                            fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Add(model);
                        else
                        {
                            blnMatchOk = false;
                            indexPosition = 0;
                            for (int i = 0; i < fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Count; i++)
                            {
                                // 동일한 이름의 model이름이 있는지 찾아보고 Ok일 경우 해당위치에 변수를 대체
                                if (model.ModelName == fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE][i].ModelName)
                                {
                                    indexPosition = i;
                                    blnMatchOk = true;
                                }
                            }
                            // 매칭된 조건에 변수 대체
                            if (blnMatchOk)
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE][indexPosition] = model;
                            // 매칭된 부분이 없으니 신규변수 추가
                            else
                                fCamera.ACamera.GlassModelList[(int)CEnum.eMATCHTYPE.SHAPE].Add(model);
                        }
                    }
                    break;
            }
            // 추가된 모델에 대해 파일 업데이트 진행
            ModelListUpdate(meMatchType, meModelType);
        }

        private void SaveRoiModelFile(HObject hObject, CStruct.ModelList model, CEnum.eMATCHTYPE matchtype)
        {
            HObject ho_model;
            HOperatorSet.GenEmptyObj(out ho_model);

            HTuple modelID;

            HTuple htContrast = model.ModelParam.ContrastAuto ? (HTuple)"auto" : model.ModelParam.Constrat;
            HTuple htContrastMin = model.ModelParam.ContrastMinAuto ? (HTuple)"auto" : model.ModelParam.ConstratMin;

            HOperatorSet.CopyImage(hObject, out ho_model);

            double dRadianMin = Math.PI * model.ModelParam.MinAngle / 180.0;
            double dRadianMax = Math.PI * model.ModelParam.MaxAngle / 180.0;

            switch (matchtype)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    HOperatorSet.CreateNccModel(
                        ho_model,
                        "auto",
                        dRadianMin,
                        dRadianMax,
                        "auto",
                        model.ModelParam.Metric,
                        out modelID
                        );
                    HOperatorSet.WriteNccModel(modelID, model.ModelPath + "\\" + model.ModelName + ".ncm");
                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    //HOperatorSet.CreateScaledShapeModel(ho_model, "auto", dRadianMin, dRadianMax, "auto", dScaleMin, dScaleMax, "auto", "auto", cb_Metric.SelectedItem.ToString(), htContrast, htContrastMin, out modelID);
                    HOperatorSet.CreateAnisoShapeModel(
                        ho_model,
                        "auto",
                        dRadianMin,
                        dRadianMax,
                        "auto",
                        model.ModelParam.MinScale,
                        model.ModelParam.MaxScale,
                        "auto",
                        model.ModelParam.MinScale,
                        model.ModelParam.MaxScale,
                        "auto",
                        "auto",
                        model.ModelParam.Metric,
                        htContrast,
                        htContrastMin,
                        out modelID
                        );
                    HOperatorSet.WriteShapeModel(modelID, model.ModelPath + "\\" + model.ModelName + ".shm");
                    break;
            }
        }



        private void ShowUI(CEnum.eMATCHTYPE nMatchType, CEnum.eMODELCREATETYPE nModelType = CEnum.eMODELCREATETYPE.ROI)
        {
            if(ModelCreateType != CEnum.eMODELCREATETYPE.ROI)       return;

            switch (nMatchType)
            {
                case CEnum.eMATCHTYPE.GRAY:
                    lb_RoiScale.Visible             =
                    nub_RoiScaleMin.Visible         =
                    lb_RoiShapeScale.Visible        = 
                    nub_RoiScaleMax.Visible         =
                    lb_RoiShapeMetric.Visible       =
                    cb_RoiShapeMetric.Visible       =
                    lb_RoiShapeSubPixel.Visible     =
                    cb_RoiShapeSubPixel.Visible     =
                    lb_RoiContrast.Visible          =
                    nud_RoiContrast.Visible         =
                    cboxRoiContrastAuto.Visible     =
                    lb_RoiContrastMin.Visible       =
                    nud_RoiContrastMin.Visible      =
                    cboxRoiContrastMinAuto.Visible  =
                    lb_RoiGreedness.Visible         =
                    nud_RoiGreediness.Visible       = false;

                    break;

                case CEnum.eMATCHTYPE.SHAPE:
                    lb_RoiGrayMetric.Visible        =
                    cb_RoiGrayMetric.Visible        =
                    lb_RoiSubpixel.Visible          =
                    cb_RoiGraySubPixel.Visible      = false;

                    break;

                case CEnum.eMATCHTYPE.NONE:
                    //gray
                    lb_RoiGrayMetric.Visible        =
                    cb_RoiGrayMetric.Visible        =
                    lb_RoiSubpixel.Visible          =
                    cb_RoiGraySubPixel.Visible      = 
                    //shape
                    lb_RoiScale.Visible             =
                    nub_RoiScaleMin.Visible         =
                    lb_RoiShapeScale.Visible        = 
                    nub_RoiScaleMax.Visible         =
                    lb_RoiShapeMetric.Visible       =
                    cb_RoiShapeMetric.Visible       =
                    lb_RoiShapeSubPixel.Visible     =
                    cb_RoiShapeSubPixel.Visible     =
                    lb_RoiContrast.Visible          =
                    nud_RoiContrast.Visible         =
                    cboxRoiContrastAuto.Visible     =
                    lb_RoiContrastMin.Visible       =
                    nud_RoiContrastMin.Visible      =
                    cboxRoiContrastMinAuto.Visible  =
                    lb_RoiGreedness.Visible         =
                    nud_RoiGreediness.Visible       = true;
                    break;

                default: break;
            }

        }
    }
}
