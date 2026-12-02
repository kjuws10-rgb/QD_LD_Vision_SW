using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Obj_SubGUI;
using Obj_Log;
using Obj_Global;

namespace SLD_ALIGN_SW
{
    public partial class P_FORM_ALIGN_CORE : Form
    {
        public MainControl pMain;

        private CIni cFileIni;
        private P_FORM_CAL_DATA pfCalData;
        private int mintAlignStageNo;
        private string mstrSelectFilePath;
        
        public P_FORM_ALIGN_CORE(MainControl mc)
        {
            InitializeComponent();
            pMain = mc;
            cFileIni = new CIni("AlignCore");
        }

        public void Initialize()
        {
            DirectoryInfo info = new DirectoryInfo(CVar.PathVariable.ALIGN_PATH);
            FileInfo[] ArrStrFile = info.GetFiles("*.");
            
            if (ArrStrFile.Length == 0)
                MessageBox.Show("There's no Calibration files");
            else
            {
                ReadParam();
                lbCalibrationList.Items.Clear();
                for (int i = 0; i < ArrStrFile.Length; i++)
                {
                    lbCalibrationList.Items.Add(ArrStrFile[i].Name);
                }
                // 초기파일 경로 설정
                mstrSelectFilePath = ArrStrFile[mintAlignStageNo].FullName;
            }
        }

        public void ReadParam()
        {
            DirectoryInfo info = new DirectoryInfo(CVar.PathVariable.ALIGN_PATH);
            FileInfo[] ArrStrFile = info.GetFiles("*.");

            if (ArrStrFile.Length == 0)
                MessageBox.Show("There's no Calibration files");
            else
            {
                lbCalibrationList.Items.Clear();
                for (int i = 0; i < ArrStrFile.Length; i++)
                {
                    lbCalibrationList.Items.Add(ArrStrFile[i].Name);
                }

                string section = "";
                section = String.Format("COMMON");
                mintAlignStageNo = Int32.Parse(cFileIni.Get(section, "AlignStageNo", CVar.PathVariable.ALIGN_INI).ToString());
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnCalDataSet_Click(object sender, EventArgs e)
        {
            try
            {
                SetUIUpdate();
                pMain.cAlignCore.SetUpdateDataAlignParam();
                pMain.cAlignCore.GetUpdateDataAlignParam();
            }
            catch
            {
                ////fAlarm.pfAlarm.SaveAlarm("CalDataSet Error", "Check your Calibration List No", "", ALARM_TYPE.WARNING);
            }
        }

        private void lbCalibrationList_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            DirectoryInfo info = new DirectoryInfo(CVar.PathVariable.ALIGN_PATH);
            FileInfo[] ArrStrFile = info.GetFiles("*.");

            if (sender == null)
            {
                MessageBox.Show("이게 왜 뜨냐 ?");
                return;
            }

            ListBox obj = (ListBox)sender;
            string temp = obj.SelectedItem.ToString();
            int iStgTemp = Int32.Parse(temp.Replace("EasyAlign ", null));

            // 설정한 스테이지 개수보다 큰 index를 불러올 경우
            if (iStgTemp > pMain.cAlignCore.TotalStageNo - 1)
            {
                ////fAlarm.pfAlarm.SaveAlarm("Set Stage No Error", "Your Stage Index is failed", "Set Stage Number Check", ALARM_TYPE.ABORT);
                return;
            }

            mintAlignStageNo = iStgTemp;
            mstrSelectFilePath = ArrStrFile[mintAlignStageNo].FullName;
            lbCurrentStageNo.Text = "Current Stage No : " + mintAlignStageNo;

            string section = "";
            section = String.Format("COMMON");
            cFileIni.Set(section, "AlignStageNo", mintAlignStageNo.ToString(), CVar.PathVariable.ALIGN_INI, false);
            // 선택한 파일의 데이터를 화면에 뿌려줌
            pMain.cAlignCore.GetUpdateDataAlignParam();
            // 화면 뿌리기
            GetUIUpdate();
            // 캘리브레이션 데이터 있을 경우 계산완료 필수
            pMain.cAlignCore.SetCalibration();
        }

        public void GetUIUpdate()
        {
            this.lbCurrentStageNo.Text      = "Current Stage No : " + pMain.pfAlignCore.AlignStageNo.ToString();
            this.cbStageType.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StageType.ToString();
            this.tbStageRadius.Text         = pMain.cAlignCore.AlignParam[mintAlignStageNo].StageRadius.ToString("f4");
            this.tbStagePosU.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[0].ToString("f4");
            this.tbStagePosV.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[1].ToString("f4");
            this.tbStagePosW.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[2].ToString("f4");
            this.tbStagePosX.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[3].ToString("f4");
            this.tbStageDirU.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[0].ToString("f4");
            this.tbStageDirV.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[1].ToString("f4");
            this.tbStageDirW.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[2].ToString("f4");
            this.tbStageDirX.Text           = pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[3].ToString("f4");
            this.tbFindCamera.Text          = pMain.cAlignCore.AlignParam[mintAlignStageNo].FindCamera.ToString();
            this.tbCamCalibRange.Text       = pMain.cAlignCore.AlignParam[mintAlignStageNo].CalLimitXY.ToString("f3");
            this.tbStgCalibRange.Text       = pMain.cAlignCore.AlignParam[mintAlignStageNo].CalLimitTH.ToString("f3");
            this.tbCamCalibCount.Text       = pMain.cAlignCore.AlignParam[mintAlignStageNo].CalNumXY.ToString();
            this.tbStgCalibCount.Text       = pMain.cAlignCore.AlignParam[mintAlignStageNo].CalNumTH.ToString();
            this.tbCameraNumber.Text        = pMain.cAlignCore.AlignParam[mintAlignStageNo].CameraCount.ToString();
            this.tbCamera1Pos.Text          = pMain.cAlignCore.AlignParam[mintAlignStageNo].CameraPos[0];
            this.tbCamera2Pos.Text          = pMain.cAlignCore.AlignParam[mintAlignStageNo].CameraPos[1];
            this.tbCamera3Pos.Text          = pMain.cAlignCore.AlignParam[mintAlignStageNo].CameraPos[2];
            this.tbCamera4Pos.Text          = pMain.cAlignCore.AlignParam[mintAlignStageNo].CameraPos[3];
            this.tbCalOffsetX.Text = pMain.cAlignCore.CalOffsetX.ToString();
            this.tbCalOffsetY.Text = pMain.cAlignCore.CalOffsetY.ToString();
            this.tbCalOffsetT.Text = pMain.cAlignCore.CalOffsetT.ToString();

        }

        public void SetUIUpdate()
        {
            mintAlignStageNo = Int32.Parse(this.lbCurrentStageNo.Text.Replace("Current Stage No : ", null));
            cFileIni.Set("COMMON", "AlignStageNo", mintAlignStageNo.ToString(), CVar.PathVariable.ALIGN_INI, false);

            CEnum.eSTAGETYPE type = CEnum.eSTAGETYPE.UVW;
            switch (cbStageType.SelectedIndex)
            {
                case 0: type = CEnum.eSTAGETYPE.XYT; break;
                case 1: type = CEnum.eSTAGETYPE.UVW; break;
            }
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StageType = type;

            pMain.cAlignCore.AlignParam[mintAlignStageNo].StageRadius = Double.Parse(this.tbStageRadius.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[0] = Double.Parse(this.tbStagePosU.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[1] = Double.Parse(this.tbStagePosV.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[2] = Double.Parse(this.tbStagePosW.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StagePos[3] = Double.Parse(this.tbStagePosX.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[0] = Double.Parse(this.tbStageDirU.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[1] = Double.Parse(this.tbStageDirV.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[2] = Double.Parse(this.tbStageDirW.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].StageDir[3] = Double.Parse(this.tbStageDirX.Text);

            pMain.cAlignCore.AlignParam[mintAlignStageNo].CalLimitXY = Double.Parse(this.tbCamCalibRange.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].CalLimitTH = Double.Parse(this.tbStgCalibRange.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].CalNumXY = Int32.Parse(this.tbCamCalibCount.Text);
            pMain.cAlignCore.AlignParam[mintAlignStageNo].CalNumTH = Int32.Parse(this.tbStgCalibCount.Text);

            //cFileIni.Set("COMMON", "OffsetDataX", this.numOffsetX.Text, CVar.PathVariable.ALIGN_INI, false);
            //cFileIni.Set("COMMON", "OffsetDataY", this.numOffsetY.Text, CVar.PathVariable.ALIGN_INI, false);
            //cFileIni.Set("COMMON", "OffsetDataT", this.numOffsetTh.Text, CVar.PathVariable.ALIGN_INI, false);
        }

        private void cbCalDataView_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbCalDataView.Checked)
                {
                    pfCalData = new P_FORM_CAL_DATA(this, pMain.cAlignCore, mintAlignStageNo);
                    pfCalData.Show();
                }
            }
            catch
            { }
        }




        // 속성
        public int AlignStageNo { get { return mintAlignStageNo; } }
        public string SelectFilePath { get { return mstrSelectFilePath; } set { mstrSelectFilePath = value; } }

  
    }
}
