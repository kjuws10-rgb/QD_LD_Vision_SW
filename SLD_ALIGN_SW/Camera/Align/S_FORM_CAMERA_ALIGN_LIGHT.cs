using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Obj_Log;
using Obj_Global;
using Obj_SubGUI;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_CAMERA_ALIGN_LIGHT : Form
    {
        private S_FORM_CAMERA_ALIGN fCamera;
        private int nValue = 0;
        private CIni cFileIni;
        private CLightParameterStore cLightStore;

        // =================================================================================================
        // UI 색상 정의
        // =================================================================================================
        private readonly Color mclrOnSelectedBack = Color.FromArgb(0, 170, 80);          // ON 선택 : 녹색
        private readonly Color mclrOnSelectedFore = Color.White;

        private readonly Color mclrOffSelectedBack = Color.FromArgb(200, 80, 70);        // OFF 선택 : 적색
        private readonly Color mclrOffSelectedFore = Color.White;

        private readonly Color mclrUnSelectedBack = Color.FromArgb(210, 210, 210);       // 미선택 : 회색
        private readonly Color mclrUnSelectedFore = Color.FromArgb(80, 80, 80);

        private readonly Color mclrUnknownBack = Color.FromArgb(170, 170, 170);          // 상태 알 수 없음
        private readonly Color mclrUnknownFore = Color.Black;

        private readonly Color mclrValueOnBack = Color.FromArgb(230, 255, 235);          // 값 표시창 ON 느낌
        private readonly Color mclrValueOffBack = Color.FromArgb(240, 240, 240);         // 값 표시창 OFF 느낌
        private readonly Color mclrValueFore = Color.Black;

        public S_FORM_CAMERA_ALIGN_LIGHT(S_FORM_CAMERA_ALIGN camera)
        {
            InitializeComponent();

            fCamera = camera;
            cFileIni = new CIni("Camera Param Set");
            cLightStore = new CLightParameterStore();

            InitLightButtonStyle();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            ReadLightParam();
            DataUpdateLightValue();
        }

        public void ReadLightParam()
        {
            try
            {
                int nSpot = 0;
                int nRing = 0;
                bool bSpotOn = false;
                bool bRingOn = false;

                if (cLightStore == null)
                    cLightStore = new CLightParameterStore();

                cLightStore.EnsureDefault();
                cLightStore.LoadSystemSettingFromIni();

                if (!cLightStore.ReadCameraLight(fCamera.ACamera.CamNo, out nSpot, out bSpotOn, out nRing, out bRingOn))
                {
                    ReadCameraIniLightParam(out nSpot, out nRing);
                    bSpotOn = nSpot > 0;
                    bRingOn = nRing > 0;
                }

                nSpot = CVar.LimitLightValue(nSpot);
                nRing = CVar.LimitLightValue(nRing);

                fCamera.ACamera.SpotLight = nSpot;
                fCamera.ACamera.RingLight = nRing;

                SetControlValue(numAlignLightSpot, nSpot);
                SetControlValue(numAlignLightRing, nRing);

                tbACamSpotCurValue.Text = Convert.ToString(nSpot);
                tbACamRingCurValue.Text = Convert.ToString(nRing);

                SetCachedCameraLight(nSpot, bSpotOn, nRing, bRingOn);

                UpdateLightStateUI(bSpotOn, bRingOn);
            }
            catch
            {
            }
        }

        private void ReadCameraIniLightParam(out int nSpot, out int nRing)
        {
            nSpot = 0;
            nRing = 0;

            try
            {
                string section = "";

                section = String.Format("CAMERA{0}", fCamera.ACamera.CamNo);

                object objSpot = cFileIni.Get(section, "SpotLight", CVar.PathVariable.CAMERA_INI);
                object objRing = cFileIni.Get(section, "RingLight", CVar.PathVariable.CAMERA_INI);

                if (objSpot != null)
                    Int32.TryParse(objSpot.ToString(), out nSpot);

                if (objRing != null)
                    Int32.TryParse(objRing.ToString(), out nRing);

                nSpot = CVar.LimitLightValue(nSpot);
                nRing = CVar.LimitLightValue(nRing);
            }
            catch
            {
                nSpot = 0;
                nRing = 0;
            }
        }

        private void SetCachedCameraLight(int nSpotValue, bool bSpotOn, int nRingValue, bool bRingOn)
        {
            try
            {
                CAlignLight cLight = null;
                int nSpotChannel = -1;
                int nRingChannel = -1;

                if (!GetAlignLightMap(fCamera.ACamera.CamNo, out cLight, out nSpotChannel, out nRingChannel))
                    return;

                cLight.SetCachedLightValueNoSave(nSpotChannel, nSpotValue);
                cLight.SetCachedLightOnOffNoSave(nSpotChannel, bSpotOn);

                cLight.SetCachedLightValueNoSave(nRingChannel, nRingValue);
                cLight.SetCachedLightOnOffNoSave(nRingChannel, bRingOn);
            }
            catch
            {
            }
        }

        private bool SetLightParam()
        {
            bool bStatus = false;

            try
            {
                int nSpotValue = GetControlIntValue(tbACamSpotCurValue);
                int nRingValue = GetControlIntValue(tbACamRingCurValue);

                bool bSpotOn = false;
                bool bRingOn = false;

                CAlignLight cLight = null;
                int nSpotChannel = -1;
                int nRingChannel = -1;

                if (GetAlignLightMap(fCamera.ACamera.CamNo, out cLight, out nSpotChannel, out nRingChannel))
                {
                    bSpotOn = cLight.GetCachedLightOnOff(nSpotChannel);
                    bRingOn = cLight.GetCachedLightOnOff(nRingChannel);
                }
                else
                {
                    bSpotOn = nSpotValue > 0;
                    bRingOn = nRingValue > 0;
                }

                nSpotValue = CVar.LimitLightValue(nSpotValue);
                nRingValue = CVar.LimitLightValue(nRingValue);

                if (cLightStore == null)
                    cLightStore = new CLightParameterStore();

                bStatus = cLightStore.SaveCameraLight(
                    fCamera.pMain,
                    fCamera.ACamera.CamNo,
                    nSpotValue,
                    bSpotOn,
                    nRingValue,
                    bRingOn
                    );

                if (bStatus)
                {
                    fCamera.ACamera.SpotLight = nSpotValue;
                    fCamera.ACamera.RingLight = nRingValue;

                    SetControlValue(numAlignLightSpot, nSpotValue);
                    SetControlValue(numAlignLightRing, nRingValue);

                    tbACamSpotCurValue.Text = Convert.ToString(nSpotValue);
                    tbACamRingCurValue.Text = Convert.ToString(nRingValue);

                    UpdateLightStateUI(bSpotOn, bRingOn);
                }
            }
            catch
            {
                bStatus = false;
            }

            return bStatus;
        }

        // =================================================================================================
        // 공통 유틸
        // =================================================================================================

        private int GetControlIntValue(Control ctrl)
        {
            int nRet = 0;

            try
            {
                if (ctrl == null) return 0;

                if (ctrl is NumericUpDown)
                {
                    NumericUpDown num = ctrl as NumericUpDown;
                    nRet = Convert.ToInt32(num.Value);
                }
                else
                {
                    Int32.TryParse(ctrl.Text, out nRet);
                }
            }
            catch
            {
                nRet = 0;
            }

            return CVar.LimitLightValue(nRet);
        }

        private void SetControlValue(Control ctrl, int nValue)
        {
            try
            {
                if (ctrl == null) return;

                nValue = CVar.LimitLightValue(nValue);

                if (ctrl is NumericUpDown)
                {
                    NumericUpDown num = ctrl as NumericUpDown;

                    if (num.Minimum > CVar.LIGHT_CONTROL_VALUE_MIN)
                        num.Minimum = CVar.LIGHT_CONTROL_VALUE_MIN;

                    if (num.Maximum < CVar.LIGHT_CONTROL_VALUE_MAX)
                        num.Maximum = CVar.LIGHT_CONTROL_VALUE_MAX;

                    num.Value = nValue;
                }
                else
                {
                    ctrl.Text = Convert.ToString(nValue);
                }
            }
            catch
            {
                if (ctrl != null)
                    ctrl.Text = Convert.ToString(nValue);
            }
        }

        private bool GetAlignLightMap(int nCamNo, out CAlignLight cLight, out int nSpotChannel, out int nRingChannel)
        {
            cLight = null;
            nSpotChannel = -1;
            nRingChannel = -1;

            try
            {
                int nControllerIndex = -1;

                if (!CVar.GetAlignCameraLightMap(nCamNo, out nControllerIndex, out nSpotChannel, out nRingChannel))
                    return false;

                if (fCamera == null) return false;
                if (fCamera.pMain == null) return false;
                if (fCamera.pMain.cAlignLight == null) return false;

                if (nControllerIndex < 0) return false;
                if (nControllerIndex >= fCamera.pMain.cAlignLight.Length) return false;

                cLight = fCamera.pMain.cAlignLight[nControllerIndex];

                if (cLight == null) return false;

                return true;
            }
            catch
            {
                cLight = null;
                nSpotChannel = -1;
                nRingChannel = -1;
                return false;
            }
        }

        // =================================================================================================
        // UI 상태 표시
        // =================================================================================================

        private void InitLightButtonStyle()
        {
            try
            {
                InitButtonBaseStyle(btnACamSpotOn);
                InitButtonBaseStyle(btnACamSpotOff);
                InitButtonBaseStyle(btnACamRingOn);
                InitButtonBaseStyle(btnACamRingOff);

                btnACamSpotOn.Text = "SPOT ON";
                btnACamSpotOff.Text = "SPOT OFF";
                btnACamRingOn.Text = "RING ON";
                btnACamRingOff.Text = "RING OFF";
            }
            catch
            {
            }
        }

        private void InitButtonBaseStyle(Control ctrl)
        {
            try
            {
                if (ctrl == null) return;

                ctrl.Cursor = Cursors.Hand;

                if (ctrl is ButtonBase)
                {
                    ButtonBase btn = ctrl as ButtonBase;

                    btn.UseVisualStyleBackColor = false;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 210, 240);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(120, 170, 220);
                }
            }
            catch
            {
            }
        }

        private void UpdateLightStateUI(bool bSpotOn, bool bRingOn)
        {
            try
            {
                UpdateSpotButtonState(bSpotOn);
                UpdateRingButtonState(bRingOn);

                UpdateValueTextBoxState(tbACamSpotCurValue, bSpotOn);
                UpdateValueTextBoxState(tbACamRingCurValue, bRingOn);
            }
            catch
            {
            }
        }

        private void UpdateSpotButtonState(bool bSpotOn)
        {
            try
            {
                SetButtonStateStyle(btnACamSpotOn, bSpotOn, true);
                SetButtonStateStyle(btnACamSpotOff, !bSpotOn, false);

                if (bSpotOn)
                {
                    btnACamSpotOn.Text = "SPOT ON";
                    btnACamSpotOff.Text = "SPOT OFF";
                }
                else
                {
                    btnACamSpotOn.Text = "SPOT ON";
                    btnACamSpotOff.Text = "SPOT OFF";
                }
            }
            catch
            {
            }
        }

        private void UpdateRingButtonState(bool bRingOn)
        {
            try
            {
                SetButtonStateStyle(btnACamRingOn, bRingOn, true);
                SetButtonStateStyle(btnACamRingOff, !bRingOn, false);

                if (bRingOn)
                {
                    btnACamRingOn.Text = "RING ON";
                    btnACamRingOff.Text = "RING OFF";
                }
                else
                {
                    btnACamRingOn.Text = "RING ON";
                    btnACamRingOff.Text = "RING OFF";
                }
            }
            catch
            {
            }
        }

        private void SetButtonStateStyle(Control ctrl, bool bSelected, bool bOnButton)
        {
            try
            {
                if (ctrl == null) return;

                if (bSelected)
                {
                    if (bOnButton)
                    {
                        ctrl.BackColor = mclrOnSelectedBack;
                        ctrl.ForeColor = mclrOnSelectedFore;
                    }
                    else
                    {
                        ctrl.BackColor = mclrOffSelectedBack;
                        ctrl.ForeColor = mclrOffSelectedFore;
                    }

                    ctrl.Font = new Font(ctrl.Font, FontStyle.Bold);
                }
                else
                {
                    ctrl.BackColor = mclrUnSelectedBack;
                    ctrl.ForeColor = mclrUnSelectedFore;
                    ctrl.Font = new Font(ctrl.Font, FontStyle.Regular);
                }

                if (ctrl is ButtonBase)
                {
                    ButtonBase btn = ctrl as ButtonBase;
                    btn.UseVisualStyleBackColor = false;
                }
            }
            catch
            {
            }
        }

        private void UpdateValueTextBoxState(Control ctrl, bool bOn)
        {
            try
            {
                if (ctrl == null) return;

                ctrl.BackColor = bOn ? mclrValueOnBack : mclrValueOffBack;
                ctrl.ForeColor = mclrValueFore;
            }
            catch
            {
            }
        }

        private void UpdateLightStateUIFromCache()
        {
            try
            {
                CAlignLight cLight = null;
                int nSpotChannel = -1;
                int nRingChannel = -1;

                if (!GetAlignLightMap(fCamera.ACamera.CamNo, out cLight, out nSpotChannel, out nRingChannel))
                {
                    SetButtonUnknownStyle();
                    return;
                }

                bool bSpotOn = cLight.GetCachedLightOnOff(nSpotChannel);
                bool bRingOn = cLight.GetCachedLightOnOff(nRingChannel);

                UpdateLightStateUI(bSpotOn, bRingOn);
            }
            catch
            {
            }
        }

        private void SetButtonUnknownStyle()
        {
            try
            {
                SetUnknownButton(btnACamSpotOn);
                SetUnknownButton(btnACamSpotOff);
                SetUnknownButton(btnACamRingOn);
                SetUnknownButton(btnACamRingOff);
            }
            catch
            {
            }
        }

        private void SetUnknownButton(Control ctrl)
        {
            try
            {
                if (ctrl == null) return;

                ctrl.BackColor = mclrUnknownBack;
                ctrl.ForeColor = mclrUnknownFore;
                ctrl.Font = new Font(ctrl.Font, FontStyle.Regular);

                if (ctrl is ButtonBase)
                {
                    ButtonBase btn = ctrl as ButtonBase;
                    btn.UseVisualStyleBackColor = false;
                }
            }
            catch
            {
            }
        }

        // =================================================================================================
        // 조명값 설정
        // =================================================================================================

        private bool SetSpotLightOn(int nCamNum, int nValue)
        {
            bool bStatus = false;

            CAlignLight cLight = null;
            int nSpotChannel = -1;
            int nRingChannel = -1;

            if (!GetAlignLightMap(nCamNum, out cLight, out nSpotChannel, out nRingChannel))
                return false;

            nValue = CVar.LimitLightValue(nValue);

            bStatus = cLight.SetLightValue(nSpotChannel, nValue);

            if (bStatus)
                bStatus = cLight.SetLightOnOff(true, nSpotChannel);

            if (bStatus)
            {
                fCamera.ACamera.SpotLight = nValue;
                tbACamSpotCurValue.Text = Convert.ToString(nValue);

                cLight.SetCachedLightValueNoSave(nSpotChannel, nValue);
                cLight.SetCachedLightOnOffNoSave(nSpotChannel, true);

                SaveCurrentCameraLightToIni();
                UpdateLightStateUIFromCache();
            }

            return bStatus;
        }

        private bool SetSpotLightOff(int nCamNum)
        {
            bool bStatus = false;

            CAlignLight cLight = null;
            int nSpotChannel = -1;
            int nRingChannel = -1;

            if (!GetAlignLightMap(nCamNum, out cLight, out nSpotChannel, out nRingChannel))
                return false;

            bStatus = cLight.SetLightOnOff(false, nSpotChannel);

            if (bStatus)
            {
                cLight.SetCachedLightOnOffNoSave(nSpotChannel, false);

                SaveCurrentCameraLightToIni();
                UpdateLightStateUIFromCache();
            }

            return bStatus;
        }

        private bool SetRingLightOn(int nCamNum, int nValue)
        {
            bool bStatus = false;

            CAlignLight cLight = null;
            int nSpotChannel = -1;
            int nRingChannel = -1;

            if (!GetAlignLightMap(nCamNum, out cLight, out nSpotChannel, out nRingChannel))
                return false;

            nValue = CVar.LimitLightValue(nValue);

            bStatus = cLight.SetLightValue(nRingChannel, nValue);

            if (bStatus)
                bStatus = cLight.SetLightOnOff(true, nRingChannel);

            if (bStatus)
            {
                fCamera.ACamera.RingLight = nValue;
                tbACamRingCurValue.Text = Convert.ToString(nValue);

                cLight.SetCachedLightValueNoSave(nRingChannel, nValue);
                cLight.SetCachedLightOnOffNoSave(nRingChannel, true);

                SaveCurrentCameraLightToIni();
                UpdateLightStateUIFromCache();
            }

            return bStatus;
        }

        private bool SetRingLightOff(int nCamNum)
        {
            bool bStatus = false;

            CAlignLight cLight = null;
            int nSpotChannel = -1;
            int nRingChannel = -1;

            if (!GetAlignLightMap(nCamNum, out cLight, out nSpotChannel, out nRingChannel))
                return false;

            bStatus = cLight.SetLightOnOff(false, nRingChannel);

            if (bStatus)
            {
                cLight.SetCachedLightOnOffNoSave(nRingChannel, false);

                SaveCurrentCameraLightToIni();
                UpdateLightStateUIFromCache();
            }

            return bStatus;
        }

        private void SaveCurrentCameraLightToIni()
        {
            try
            {
                if (cLightStore == null)
                    cLightStore = new CLightParameterStore();

                CAlignLight cLight = null;
                int nSpotChannel = -1;
                int nRingChannel = -1;

                if (!GetAlignLightMap(fCamera.ACamera.CamNo, out cLight, out nSpotChannel, out nRingChannel))
                    return;

                int nSpotValue = cLight.GetCachedLightValue(nSpotChannel);
                bool bSpotOn = cLight.GetCachedLightOnOff(nSpotChannel);

                int nRingValue = cLight.GetCachedLightValue(nRingChannel);
                bool bRingOn = cLight.GetCachedLightOnOff(nRingChannel);

                cLightStore.SaveCameraLight(
                    fCamera.pMain,
                    fCamera.ACamera.CamNo,
                    nSpotValue,
                    bSpotOn,
                    nRingValue,
                    bRingOn
                    );
            }
            catch
            {
            }
        }

        private void DataUpdateLightValue()
        {
            try
            {
                int nCam = fCamera.ACamera.CamNo;

                CAlignLight cLight = null;
                int nSpotChannel = -1;
                int nRingChannel = -1;

                if (!GetAlignLightMap(nCam, out cLight, out nSpotChannel, out nRingChannel))
                {
                    SetButtonUnknownStyle();
                    return;
                }

                tbACamSpotCurValue.Text = Convert.ToString(cLight.GetCachedLightValue(nSpotChannel));
                tbACamRingCurValue.Text = Convert.ToString(cLight.GetCachedLightValue(nRingChannel));

                UpdateLightStateUIFromCache();
            }
            catch
            {
            }
        }

        // =================================================================================================
        // Button Click Event
        // =================================================================================================

        private void btnACamSpotOn_Click(object sender, EventArgs e)
        {
            bool bStatus = false;

            nValue = GetControlIntValue(this.numAlignLightSpot);

            bStatus = SetSpotLightOn(fCamera.ACamera.CamNo, nValue);

            DataUpdateLightValue();

            if (!bStatus) MessageBox.Show("FAIL Spot Light ON");
        }

        private void btnACamSpotOff_Click(object sender, EventArgs e)
        {
            bool bStatus = false;

            bStatus = SetSpotLightOff(fCamera.ACamera.CamNo);

            DataUpdateLightValue();

            if (!bStatus) MessageBox.Show("FAIL Spot Light OFF");
        }

        private void btnACamRingOn_Click(object sender, EventArgs e)
        {
            bool bStatus = false;

            nValue = GetControlIntValue(this.numAlignLightRing);

            bStatus = SetRingLightOn(fCamera.ACamera.CamNo, nValue);

            DataUpdateLightValue();

            if (!bStatus) MessageBox.Show("FAIL Ring Light ON");
        }

        private void btnACamRingOff_Click(object sender, EventArgs e)
        {
            bool bStatus = false;

            bStatus = SetRingLightOff(fCamera.ACamera.CamNo);

            DataUpdateLightValue();

            if (!bStatus) MessageBox.Show("FAIL Ring Light OFF");
        }

        private void btnACamSave_Click(object sender, EventArgs e)
        {
            if (SetLightParam())
            {
                DataUpdateLightValue();
                MessageBox.Show("Light Setting Save");
            }
            else
            {
                MessageBox.Show("Light Setting Error");
            }
        }

        private void btnACamClose_Click(object sender, EventArgs e)
        {
            base.Hide();
        }
    }
}