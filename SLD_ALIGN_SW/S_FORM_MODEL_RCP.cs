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
using Obj_Log;
using Obj_Timer;
using Obj_SubGUI;

namespace PECVD_ALIGN_SW.Camera
{
    public partial class S_FORM_MODEL_RCP : Form
    {
        private const int MODEL_MAX_NUM = 2;			                                // 모델의 수
        private readonly string CAMERA_INI;								                // INI파일명
        private string MODEL_INI;								                                // INI파일명
        private const bool WHITE_BLACK = true;			                                // 배경 색 모델 흰색 배경 검은 
        private const bool BLACK_WHITE = false;		                                    // 배경 색 모델 검정 배경 흰색

        //클래스 참조
        private CIni cFileIni;		                						                        // INI파일 Class

        private S_FORM_CAMERA fCamera;                                                  // 카메라에 종속되어야함
        private CGrab cGrab;									                                // 화상 취득 Clase
        private CMatch[] cMatch;									                            // 참조
        private CTimer cTimer;									                                // 고정도 타이머 Class
        private CModelResearch cModelResearch;                                          // Model 자동생성 클래스

        private int[] mintModelShape = new int[MODEL_MAX_NUM];		    
        private bool[] mblnModelWhite = new bool[MODEL_MAX_NUM];		        // 모델 색상
        private double[] mdblModelLen1 = new double[MODEL_MAX_NUM];		    // 넓은 폭, 파라미터 1마스크, 기판, 각도
        private double[] mdblModelLen2 = new double[MODEL_MAX_NUM];		    // 좁은 폭, 파라미터 2마스크, 기판, 각도

        private int[] mintMeanSize = new int[MODEL_MAX_NUM];		                // 엣지 Gaussian Size
        private double[] mdblScaleMin = new double[MODEL_MAX_NUM];	        // 최소 스케일 마스크, 기판, 각도
        private double[] mdblScaleMax = new double[MODEL_MAX_NUM];	        // 최대 스케일 마스크, 기판, 각도
        private string[] mstrMinContrast = new string[MODEL_MAX_NUM];		    // 최소 콘트라스트

        private int[] mintMetric = new int[MODEL_MAX_NUM];		                    // 휘도 반전 대응 마스크
        private int[] mintMetricG = new int[MODEL_MAX_NUM];		                    // 휘도 반전 대응 마스크

        private string mstrMatchTypeMask;
        private string mstrMatchTypeGlass;

        private int mintModelMargin = 0;
        private int mintModelCount;                                                          // 모델개수
        private double mdblCameraCoef = 4.65;						                    // 카메라 계수
        private bool mblnAutoSignOld = false;						                        // 자동 모델 등록 스케일 방향
        private int mintAutoCnt = 0;							                                // 자동 모델 등록 계측 횟수
        private string mstrFunc;										                        // 함수
        private string mstrMsg;											                        // 에러 내용
        private string mstrMsgDetail;									                        // 에러 내용(상세)
        private string mstrMark;
        private double mdblCrossProportion = 5.0;

        private HTuple mhvWindowHandle;                                //할콘윈도우 디스플레이 핸들
        private HObject mhoImage;			                            // 도입 화상
        private HObject mhoImageBuff;		                            // 도입 화상(멀티 채널)
        private HObject mhoImagePart;
        private HObject mhoContEllipse;
        private HObject mhoImageModel;                                 //
        private HObject mhoImageModelOrg, mhoModelImages, mhoModelRegions;
        private HObject mhoContour, mhoRectangle, mhoImageReduced, mhoImageGauss, mhoImageZoom;

        private HTuple mhvFGHandle;							        // 화상 보드 핸들
        private HTuple mhvPointer;
        private HTuple mhvPointer2;
        private HTuple mhvType;
        private HTuple mhvImageWidth;                                  //이미지 크기 가로
        private HTuple mhvImageHeight;                                 //이미지 크기 세로
        private HTuple mhvModelMargin;                                 //모델 여백
        private HTuple mhvTemp;                                        //임시
        private HTuple mhvWidth, mhvHeight, mhvArea, mhvRowCenter, mhvColumnCenter;
        private HTuple mhvRow = 0.0;
        private HTuple mhvRow1 = 0.0;
        private HTuple mhvRow2 = 0.0;
        private HTuple mhvCol = 0.0;
        private HTuple mhvColumn1 = 0.0;
        private HTuple mhvColumn2 = 0.0;
        private HTuple mhvAngle = 0.0, mhvScale = 0.0, mhvScore = 0.0;
        private HTuple mhvLength, mhvRadius;
        private HTuple[] mhvsModelID = new HTuple[MODEL_MAX_NUM];
        private HTuple[] mhvgModelID = new HTuple[MODEL_MAX_NUM];
        private HTuple[] mhvnModelID = new HTuple[MODEL_MAX_NUM];

        private int mintFmmMaskAveSize = 250;
        private int mintOpenMaskAveSize = 250;

        private string mstrFileName;
        private int mintInitalMaskSize;
        private int mintInitalMaskSizeMax;
        private int mintInitalMaskSizeMin;
        private int mintInitalGlassSize;
        private int mintInitalGlassSizeMax;
        private int mintInitalGlassSizeMin;
        private decimal mdecModelSizeBackup1;
        private decimal mdecModelSizeBackup2;

        private double mdblScaleDiff = 0.0;
        private double mdblOldScaleDiff = 0.0;
        private double mdblOldScale = 0.0;

        public S_FORM_MODEL_RCP(S_FORM_CAMERA camera, CMatch[] match, CGrab grab)
        {
            InitializeComponent();

            fCamera = camera;			
            cMatch = match;
            cGrab = grab;

            cFileIni = new CIni("Camera" + fCamera.CamNo + " Model Research");
            cTimer = new CTimer();
            CAMERA_INI = Application.StartupPath + "\\Camera\\Camera.ini";
            MODEL_INI = Application.StartupPath + "\\Camera\\Camera" + fCamera.CamNo + "\\Model" + fCamera.SetModelNo + "\\";
            
            this.ReadParam();

            mhvWindowHandle = this.hModelDisplay.HalconID;
            cGrab = new CGrab(fCamera, cMatch, mhvWindowHandle);

            cModelResearch = new CModelResearch(mhvWindowHandle);

            this.numModelNo.Maximum = fCamera.ModelMaxNum;
            this.numModelNo.Text = fChamber.ModelNo.ToString();

            this.InitTreeView();
            this.InitControl();

            ModelLoad();

            this.fChamber.GetModelSize();
        }

        public void ReadParam()
        {
            string strDirectoryLog;

            strDirectoryLog = Application.StartupPath + "\\Camera" + fCamera.CamNo + "\\Model" + fCamera.SetModelNo + "\\";
            if (!Directory.Exists(strDirectoryLog))
            {
                Directory.CreateDirectory(strDirectoryLog);
                return;
            }
            if (!File.Exists(strDirectoryLog + "Mask.ini"))
            {
                fAlarm.pfAlarm.SaveAlarm("No File" + "Camera" + fCamera.CamNo + "Model" + fCamera.SetModelNo + " Mask.ini", "", "", ALARM_TYPE.WARNING);
                return;
            }
            if (!File.Exists(strDirectoryLog + "Glass.ini"))
            {
                fAlarm.pfAlarm.SaveAlarm("No File" + "Camera" + fCamera.CamNo + "Model" + fCamera.SetModelNo + " Glass.ini", "", "", ALARM_TYPE.WARNING);
                return;
            }
            
            mblnModelWhite[(int)Variable.eMODELTYPE.MASK] = Boolean.Parse(cFileIni.Get("COMMON", "ModelWhite", strDirectoryLog + "Mask.ini").ToString());
            mdblModelLen1[(int)Variable.eMODELTYPE.MASK] = Double.Parse(cFileIni.Get("COMMON", "ModelLen1", strDirectoryLog + "Mask.ini").ToString());
            mdblModelLen2[(int)Variable.eMODELTYPE.MASK] = Double.Parse(cFileIni.Get("COMMON", "ModelLen2", strDirectoryLog + "Mask.ini").ToString());
            mintMeanSize[(int)Variable.eMODELTYPE.MASK] = Int32.Parse(cFileIni.Get("COMMON", "MeanSize", strDirectoryLog + "Mask.ini").ToString());
            mdblScaleMin[(int)Variable.eMODELTYPE.MASK] = Double.Parse(cFileIni.Get("SHAPE", "ScaleMin", strDirectoryLog + "Mask.ini").ToString());
            mdblScaleMax[(int)Variable.eMODELTYPE.MASK] = Double.Parse(cFileIni.Get("SHAPE", "ScaleMax", strDirectoryLog + "Mask.ini").ToString());
            mstrMinContrast[(int)Variable.eMODELTYPE.MASK] = cFileIni.Get("SHAPE", "MinContrast", strDirectoryLog + "Mask.ini");
            mintMetric[(int)Variable.eMODELTYPE.MASK] = Int32.Parse(cFileIni.Get("SHAPE", "Metric", strDirectoryLog + "Mask.ini").ToString());
            mintMetricG[(int)Variable.eMODELTYPE.MASK] = Int32.Parse(cFileIni.Get("GRAY", "Metric", strDirectoryLog + "Mask.ini").ToString());

            mblnModelWhite[(int)Variable.eMODELTYPE.GLASS] = Boolean.Parse(cFileIni.Get("COMMON", "ModelWhite", strDirectoryLog + "Glass.ini").ToString());
            mdblModelLen1[(int)Variable.eMODELTYPE.GLASS] = Double.Parse(cFileIni.Get("COMMON", "ModelLen1", strDirectoryLog + "Glass.ini").ToString());
            mdblModelLen2[(int)Variable.eMODELTYPE.GLASS] = Double.Parse(cFileIni.Get("COMMON", "ModelLen2", strDirectoryLog + "Glass.ini").ToString());
            mintMeanSize[(int)Variable.eMODELTYPE.GLASS] = Int32.Parse(cFileIni.Get("COMMON", "MeanSize", strDirectoryLog + "Glass.ini").ToString());
            mdblScaleMin[(int)Variable.eMODELTYPE.GLASS] = Double.Parse(cFileIni.Get("SHAPE", "ScaleMin", strDirectoryLog + "Glass.ini").ToString());
            mdblScaleMax[(int)Variable.eMODELTYPE.GLASS] = Double.Parse(cFileIni.Get("SHAPE", "ScaleMax", strDirectoryLog + "Glass.ini").ToString());
            mstrMinContrast[(int)Variable.eMODELTYPE.GLASS] = cFileIni.Get("SHAPE", "MinContrast", strDirectoryLog + "Glass.ini");
            mintMetric[(int)Variable.eMODELTYPE.GLASS] = Int32.Parse(cFileIni.Get("SHAPE", "Metric", strDirectoryLog + "Glass.ini").ToString());
            mintMetricG[(int)Variable.eMODELTYPE.GLASS] = Int32.Parse(cFileIni.Get("GRAY", "Metric", strDirectoryLog + "Glass.ini").ToString());
        }

        public void InitTreeView()
        {
            TreeNode root = treeFolder.Nodes.Add("Models");
            TreeFill(root);
        }

        public void TreeFill(TreeNode dirNode)
        {
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath + "\\Camera" + fCamera.CamNo + "\\");
            foreach (DirectoryInfo dirItem in dir.GetDirectories())
            {
                TreeNode newNode = new TreeNode(dirItem.Name);
                newNode.ImageIndex = 1;
                newNode.SelectedImageIndex = 1;
                dirNode.Nodes.Add(newNode);
            }
        }

        private void treeFolder_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string path;
            path = treeFolder.SelectedNode.FullPath;

            if (treeFolder.TopNode.Text == treeFolder.SelectedNode.FullPath)
            {
                return;
            }
            path = path.Substring(path.IndexOf("\\") + 1);

            this.lvModelList.Items.Clear();
            string searchPatterns = "*.bmp|*.shm|*.ncm";
            string[] files = searchPatterns.
                Split('|').
                SelectMany(searchPattern => Directory.GetFiles(Application.StartupPath + "\\Camera" + fCamera.CamNo + "\\" + path + "\\", searchPattern)).ToArray();
            for (int i = 0; i < files.Length; i++)
            {
                FileInfo fileInfo = new FileInfo(files[i]);
                ListViewItem item = new ListViewItem(fileInfo.Name, 0);
                item.SubItems.Add(fileInfo.DirectoryName.ToString());
                item.SubItems.Add(fileInfo.LastWriteTime.ToString()); // 파일 마지막 수정날짜
                this.lvModelList.Items.Add(item);
            }
        }

        private void lvModelList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // check box 에 선택한 아이템 리스트를 받는다.
                ListView.SelectedListViewItemCollection checkItem = this.lvModelList.SelectedItems;
                if (checkItem.Count > 0)
                {
                    foreach (ListViewItem item in checkItem)
                    {
                        string filename = item.SubItems[0].Text.ToString();
                        string filePath = item.SubItems[1].Text.ToString();
                        FileInfo fileInfo = new FileInfo(filePath);
                        cGrab.ReadImageModel(filePath + "\\" + filename, mhvWindowHandle);
                    }
                }
            }
            catch (Exception ex)
            {
                fAlarm.pfAlarm.SaveAlarm("Select item Model Read Error", "Listview Model Tree", ex.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.WARNING);
                MessageBox.Show(ex.Message);
            }
        }

        //마크 종류 가져오기
        //private Variable.eMODELTYPE GetMarkType()
        //{
        //    Variable.eMODELTYPE eMarkType = Variable.eMODELTYPE.MASK;
        //
        //    if (this.optMask.Checked == true)
        //    {
        //        intMarkType = MODEL_MASK;
        //    }
        //    if (this.optSubs.Checked == true)
        //    {
        //        intMarkType = MODEL_SUBS;
        //    }
        //    if (this.optAngle.Checked == true)
        //    {
        //        intMarkType = MODEL_ANGLE;
        //    }
        //    return intMarkType;
        //}

        /*
        private void ModelLoad()
        {
            int intModelNum;
            int intMatchTypeMask;
            string strSectionSub;

            strSectionSub = "CAMERA" + fCamera.CamNo;
            ReadParam();
            intModelNum = Convert.ToInt32(this.numModelNo.Text);

            // 모델 번호 바꿔 읽기
            MODEL_INI = Application.StartupPath + "\\Camera" + fCamera.CamNo + "\\Model" + intModelNum + "\\";
            if ((fCamera.ModelMaxNum) < intModelNum)
            {
                fAlarm.pfAlarm.SaveAlarm("Model Number(" + intModelNum + ") is can not Read", "Listview Model Tree", "", ALARM_TYPE.WARNING);
                return;
            }
            // 표시를 갱신
            ReadParam();
            DispModel();

            // 모델 번호를 다시 작성
            cFileIni.Set("strSectionSub", "SetModelNo", this.numModelNo.Text, CAMERA_INI, false);
            // 쓴 모델 번호에 화면을 갱신
            fCamera.SetModelNo = intModelNum;
            // 창 표시도 갱신
            intModelNum = fCamera.SetModelNo;
            // 표시 갱신
            this.DispShape();


            intMatchTypeAngle = Convert.ToInt32(cFileIni.Get("COMMON", "MatchType", MODEL_INI + "Angle" + ".ini", true));		// 검색 방법
            switch (intMatchTypeAngle)
            {
                case 1:
                    mstrMatchTypeAngle = "S";
                    break;
                case 2:
                    mstrMatchTypeAngle = "G";
                    break;
                case 3:
                    mstrMatchTypeAngle = "C";
                    break;
            }

            intMatchTypeMask = Convert.ToInt32(cFileIni.Get("COMMON", "MatchType", MODEL_INI + "Mask" + ".ini", true));		    // 검색 방법
            switch (intMatchTypeMask)
            {
                case 1:
                    mstrMatchTypeMask = "S";
                    break;
                case 2:
                    mstrMatchTypeMask = "G";
                    break;
                case 3:
                    mstrMatchTypeMask = "C";
                    break;
            }

            intMatchTypeSubs = Convert.ToInt32(cFileIni.Get("COMMON", "MatchType", MODEL_INI + "Subs" + ".ini", true));		    // 검색 방법
            switch (intMatchTypeSubs)
            {
                case 1:
                    mstrMatchTypeSubs = "S";
                    break;
                case 2:
                    mstrMatchTypeSubs = "G";
                    break;
                case 3:
                    mstrMatchTypeSubs = "C";
                    break;
            }
        }

        public void DispModel()
        {
            //왼쪽창에 모델 보여주기
            //this.ChangeControlSize();
            if (this.GetMarkType() == MATCH_SHAPE)
            {
                switch (mintModelShape[this.GetMarkType()])
                {
                    case SHAPE_CIRCLE:
                        cGrab.ReadImageModel(MODEL_INI + "Mask.bmp", this.hWindowCtrl.HalconID.ToInt32());
                        break;
                    case SHAPE_CROSS:
                        cGrab.ReadImageModel(MODEL_INI + "Subs.bmp", this.hWindowCtrl.HalconID.ToInt32());
                        break;
                    case SHAPE_SQUARE:
                        cGrab.ReadImageModel(MODEL_INI + "Angle.bmp", this.hWindowCtrl.HalconID.ToInt32());
                        break;
                }
            }
            else
            {
                switch (mintModelShape[this.GetMarkType()])
                {
                    case SHAPE_CIRCLE:
                        cGrab.ReadImageModel(MODEL_INI + "Mask.bmp", this.hWindowCtrl.HalconID.ToInt32());
                        break;
                    case SHAPE_CROSS:
                        cGrab.ReadImageModel(MODEL_INI + "Subs.bmp", this.hWindowCtrl.HalconID.ToInt32());
                        break;
                    case SHAPE_SQUARE:
                        cGrab.ReadImageModel(MODEL_INI + "Angle.bmp", this.hWindowCtrl.HalconID.ToInt32());
                        break;
                }
            }

        }

        */




    }
}
