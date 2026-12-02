using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;
using Obj_Global;
using Obj_Log;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_CAMERA_ALIGN_PARAM : Form
    {
        private delegate void DelShowForm(Form frm, bool select, int cam);

        private S_FORM_CAMERA_ALIGN fCamera;
        private CIni cFileIni;

        private HTuple mhvExposure = new HTuple();
        private HTuple mhvGamma = new HTuple();
        private HTuple mhvGain = new HTuple();
        

        public S_FORM_CAMERA_ALIGN_PARAM(S_FORM_CAMERA_ALIGN camera)
        {
            InitializeComponent();
            fCamera = camera;
            this.Text = "Camera " + fCamera.ACamera.CamNo + "Parameter Setting";
            cFileIni = new CIni("Camera Param Set");

            if (fCamera.pMain.fMain.fInitSetting.SimMode)
            {
                this.numExposureTime.Enabled = false;
                this.numGain.Enabled = false;
                this.numGamma.Enabled = false;
                this.numRate.Enabled = false;
            }
            this.TopMost = true;

            if (fCamera.ACamera.FgState)
            {
                numExposureTime.Text = fCamera.ACamera.Exposure.ToString();
                numGamma.Text = fCamera.ACamera.Gamma.ToString();
                numGain.Text = fCamera.ACamera.Gain.ToString();
                numRate.Text = fCamera.ACamera.Rate.ToString();
            }
        }

        public void ReadParam()
        {
            if (!fCamera.ACamera.FgState)
                return;
            try
            {
                string section = "";
		        section = String.Format("CAMERA{0}", fCamera.ACamera.CamNo);
		        fCamera.ACamera.Exposure        = int.Parse(cFileIni.Get(section        , "Exposure"        , CVar.PathVariable.CAMERA_INI).ToString());
		        fCamera.ACamera.Gamma           = double.Parse(cFileIni.Get(section     , "Gamma"           , CVar.PathVariable.CAMERA_INI).ToString());
				fCamera.ACamera.Gain            = double.Parse(cFileIni.Get(section     , "Gain"            , CVar.PathVariable.CAMERA_INI).ToString());
                fCamera.ACamera.Rate            = Int32.Parse(cFileIni.Get(section      , "FrameRate"       , CVar.PathVariable.CAMERA_INI).ToString());
                fCamera.ACamera.ImageRot        = Boolean.Parse(cFileIni.Get(section    , "ImageRot"        , CVar.PathVariable.CAMERA_INI).ToString());
                fCamera.ACamera.ImageMirrorRow  = Boolean.Parse(cFileIni.Get(section    , "MirrorRow"       , CVar.PathVariable.CAMERA_INI).ToString());
                fCamera.ACamera.ImageMirrorCol  = Boolean.Parse(cFileIni.Get(section    , "MirrorCol"       , CVar.PathVariable.CAMERA_INI).ToString());

                // 데이터 UI 업데이트
                DataUpdate();
            }
            catch (Exception eReadParam)
            {
                //fAlarm.pfAlarm.SaveAlarm("Camera.ini ReadParam Error", "S_FORM_CAMERA", eReadParam.Message, ALARM_TYPE.WARNING);
            }
        }

        /*
         * 설명 : Camera(Align,Review) Config 저장
         * 변수 : None
         * 출력 : TRUE / FALSE
         */
        public bool SetParam()
        {
            if (!fCamera.ACamera.FgState)
                return false;
            bool bresult = false;

            try
            {
                string section = "";
                section = String.Format("CAMERA{0}", fCamera.ACamera.CamNo);
                cFileIni.Set(section, "Exposure"    , numExposureTime.Value.ToString()      , CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(section, "Gamma"           , numGamma.Value.ToString()         , CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(section, "Gain"            , numGain.Value.ToString()          , CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(section, "FrameRate"       , numRate.Value.ToString()          , CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(section, "ImageRot"        , cbCamRotate.Checked.ToString()    , CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(section, "MirrorRow"       , cbCamMirrorRow.Checked.ToString() , CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(section, "MirrorCol"       , cbCamMirrorCol.Checked.ToString() , CVar.PathVariable.CAMERA_INI, false);
                bresult = true;

                return bresult;
            }
            catch
            {
                bresult = false;
                return bresult;
            }
        }

        /*
                 * 설명 : 설정된 Data 화면 출력
                 * 변수 : None
                 * 출력 : None
                 */
        public void DataUpdate()
        {
            if (!fCamera.ACamera.FgState) return;

            HTuple exposure = new HTuple();     // exposure Time
            HTuple gamma = new HTuple();     // gain
            HTuple gain = new HTuple();     // gain

            //check box 설정
            cbCamRotate.Checked     = fCamera.ACamera.ImageRot;
            cbCamMirrorRow.Checked  = fCamera.ACamera.ImageMirrorRow;
            cbCamMirrorCol.Checked  = fCamera.ACamera.ImageMirrorCol;

            //exposure Time Load
            HOperatorSet.GetFramegrabberParam(fCamera.ACamera.FGHandle, "ExposureTime", out exposure);
            tbCamExposureValue.Text = exposure.D.ToString("f0");
            //gain
            HOperatorSet.GetFramegrabberParam(fCamera.ACamera.FGHandle, "Gain", out gain);
            tbCamGainValue.Text = gain.D.ToString("f2");

            //gamma
            //HOperatorSet.GetFramegrabberParam(fCamera.ACamera.FGHandle, "Gamma", out gamma);
            //tbCamGammaValue.Text = gamma.D.ToString("f2");

        }

        /*
         * 설명 : Check Box Control (Rotate)
         * 변수 : Chagne Event
         * 출력 : None
         */
        private void cbCamRotate_CheckedChanged(object sender, EventArgs e)
        {
            fCamera.ACamera.ImageRot = cbCamRotate.Checked;
        }

        /*
         * 설명 : Check Box Control (Rotate Degree)
         * 변수 : Chagne Event
         * 출력 : None
         */
        private void numRotateDeg_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            fCamera.ACamera.ImageRotateValue = (double)obj.Value;
            cFileIni.Set("COMMON", "ImageRotValue", fCamera.ACamera.ImageRotateValue.ToString(), CVar.PathVariable.REVIEW_INI, false);
        }

        /*
         * 설명 : Check Box Control (Mirror Row)
         * 변수 : Chagne Event
         * 출력 : None
         */
        private void cbCamMirrorRow_CheckedChanged(object sender, EventArgs e)
        {
            fCamera.ACamera.ImageMirrorRow = cbCamMirrorRow.Checked;
        }

        /*
         * 설명 : Check Box Control (Mirror Col)
         * 변수 : Chagne Event
         * 출력 : None
         */
        private void cbCamMirrorCol_CheckedChanged(object sender, EventArgs e)
        {
            fCamera.ACamera.ImageMirrorCol = cbCamMirrorCol.Checked;
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////////     btn control
        /*
        * 설명 : Camera Exposure Time 설정
        * 변수 : button event
        * 출력 : None
        * */
        private void btn_Exposure_Click(object sender, EventArgs e)
        {
            try
            {
                //SimMode 가 Auto 일경우 return
                if (fCamera.pMain.fMain.fInitSetting.SimMode)   return;

                //설정한 data Load
                fCamera.ACamera.Exposure = Convert.ToInt32(numExposureTime.Value);

                //현재 camera 상태가 Live 일 경우
                if (fCamera.pMain.fAlign.bCheckCamLive)
                {
                    //카메라 Stop
                    fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                    System.Threading.Thread.Sleep(100);
                    //Exposure Time 설정
                    HOperatorSet.SetFramegrabberParam(fCamera.ACamera.FGHandle, "ExposureTime", fCamera.ACamera.Exposure);
                    System.Threading.Thread.Sleep(100);
                    //카메라 Live 진행
                    if (fCamera.pMain.fAlign.ProcessAfterLive)
                        fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                }

                //현재 camera 상태가 Stop일 경우
                else
                {
                    //Exposure Time 설정
                    HOperatorSet.SetFramegrabberParam(fCamera.ACamera.FGHandle, "ExposureTime", fCamera.ACamera.Exposure);
                }

                //화면 Update
                DataUpdate();
            }
            catch
            {
                MessageBox.Show("[ERROR] btn_Exposure_Click ");
            }
        }

        /*
         * 설명 : button Control (Save Btn)
         * 변수 : Chagne Event
         * 출력 : None
         */
        private void btnParmSave_Click(object sender, EventArgs e)
        {
            if(SetParam())
            {
                MessageBox.Show("Config Data Save");
            }
            else
            {
                MessageBox.Show("Config Data Save Error");
            }
        }

        /*
         * 설명 : button Control (Close Btn)
         * 변수 : Chagne Event
         * 출력 : None
         */
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (fCamera.pMain.fAlign.ProcessAfterLive)
                fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
            else
                fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
            fCamera.pMain.fMain.Enabled = true;
            base.Hide();
            //SetShowForm(this, false, fCamera.ACamera.CamNo);
        }

        public void SetShowForm(Form frm, bool select, int cam)
        {
            DelShowForm method = new DelShowForm(ShowForm);
            if (frm.InvokeRequired)
                this.Invoke(method, new object[] { frm, select, cam });
            else
                ShowForm(frm, select, cam);
        }

        private void ShowForm(Form frm, bool select, int cam)
        {
            frm.StartPosition = FormStartPosition.Manual;

            int xloc = 0, yloc = 0;
            switch (cam)
            {

                case 1:
                    xloc = frm.Width * 1;
                    yloc = fCamera.pMain.fAlign.Height / 2;
                    break;

                case 2:
                    xloc = frm.Width * 0;
                    yloc = fCamera.pMain.fAlign.Height / 2;
                    break;

                case 3:
                    xloc = frm.Width * 1;
                    yloc = fCamera.pMain.fAlign.Height / 2 * 0;
                    break;

                case 4:
                    xloc = frm.Width * 0;
                    yloc = fCamera.pMain.fAlign.Height / 2 * 0;
                    break;

            }

            frm.Location = new Point(xloc, yloc);
            frm.Width = 560; frm.Height = 582;//  Size = new Point(560, 497); 560, 582

            if (select)
            {
                frm.Show();
            }
            else
                frm.Hide();
        }

        private void numExposureTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                //SimMode 가 Auto 일경우 return
                if (fCamera.pMain.fMain.fInitSetting.SimMode)   return;

                //설정한 data Load
                fCamera.ACamera.Exposure = Convert.ToInt32(numExposureTime.Value);

                //현재 camera 상태가 Live 일 경우
                if (fCamera.pMain.fAlign.bCheckCamLive)
                {
                    //카메라 Stop
                    fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.STOP;
                    System.Threading.Thread.Sleep(100);
                    //Exposure Time 설정
                    HOperatorSet.SetFramegrabberParam(fCamera.ACamera.FGHandle, "ExposureTime", fCamera.ACamera.Exposure);
                    System.Threading.Thread.Sleep(100);
                    //카메라 Live 진행
                    if (fCamera.pMain.fAlign.ProcessAfterLive)
                        fCamera.ACamera.CamProcessCtrl = CEnum.eCAMCTRL.LIVE;
                }

                //현재 camera 상태가 Stop일 경우
                else
                {
                    //Exposure Time 설정
                    HOperatorSet.SetFramegrabberParam(fCamera.ACamera.FGHandle, "ExposureTime", fCamera.ACamera.Exposure);
                }

                //화면 Update
                DataUpdate();
            }
            catch
            {
                MessageBox.Show("[ERROR] btn_Exposure_Click ");
            }
        }
    }
}
