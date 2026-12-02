using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Obj_Log;
using Obj_Global;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_CAMERA_LIGHT : Form
    {
        private delegate void DelShowForm(Form frm, bool select, int cam);

        private S_FORM_CAMERA fCamera;
        private CIni cFileIni;
        

        public S_FORM_CAMERA_LIGHT(S_FORM_CAMERA camera)
        {
            InitializeComponent();
            fCamera = camera;
            this.Text = "Camera " + fCamera.CamNo + " Light Control";
            cFileIni = new CIni("Camera Param Set");
            CVar.PathCEnum.CAMERA_INI = Application.StartupPath + "\\Camera\\Camera.ini";
            ReadParam();
            
            if (fCamera.pMain.fMain.fInitSetting.SimMode)
            {
                this.tbarCamRingLight.Enabled = false;
                this.tbarCamSpotLight.Enabled = false;
            }

            // 프로그램 실행 시 조명 On
            this.cbSpotLightOnOff.Checked = true;
            this.cbRingLightOnOff.Checked = true;

            this.timerDataUpdate.Enabled = true;
            this.TopMost = true;
        }

        public void ReadParam()
        {
            string section = "";
            section = String.Format("CAMERA{0}", fCamera.CamNo);
            CLight.Instance.SetSpotLight[fCamera.CamNo - 1] = Int32.Parse(cFileIni.Get(section, "SpotLight", CVar.PathCEnum.CAMERA_INI).ToString());
            CLight.Instance.SetRingLight[fCamera.CamNo - 1] = Int32.Parse(cFileIni.Get(section, "RingLight", CVar.PathCEnum.CAMERA_INI).ToString());

            // 데이터 UI 업데이트
            DataUpdate();
        }

        public void SetParam()
        {
            string section = "";
            section = String.Format("CAMERA{0}", fCamera.CamNo);
            cFileIni.Set(section, "SpotLight", tbarCamSpotLight.Value.ToString(), CVar.PathCEnum.CAMERA_INI, false);
            cFileIni.Set(section, "RingLight", tbarCamRingLight.Value.ToString(), CVar.PathCEnum.CAMERA_INI, false);
        }

        public void DataUpdate()
        {
            if (CLight.Instance.SetSpotLight[fCamera.CamNo - 1] >= tbarCamSpotLight.Maximum)
            {
                tbarCamSpotLight.Value = tbarCamSpotLight.Maximum;
            }
            else
            {
                if (CLight.Instance.SetSpotLight[fCamera.CamNo - 1] <= tbarCamSpotLight.Minimum)
                {
                    tbarCamSpotLight.Value = tbarCamSpotLight.Minimum;
                }
                else
                {
                    tbarCamSpotLight.Value = CLight.Instance.SetSpotLight[fCamera.CamNo - 1];
                } 
            }

            if (CLight.Instance.SetRingLight[fCamera.CamNo - 1] >= tbarCamRingLight.Maximum)
            {
                tbarCamRingLight.Value = tbarCamRingLight.Maximum;
            }
            else
            {
                if (CLight.Instance.SetRingLight[fCamera.CamNo - 1] <= tbarCamRingLight.Minimum)
                {
                    tbarCamRingLight.Value = tbarCamRingLight.Minimum;
                }
                else
                {
                    tbarCamRingLight.Value = CLight.Instance.SetRingLight[fCamera.CamNo - 1];
                } 
            }
        }

        public void SetShowForm(Form frm, bool select, int cam)
        {
            DelShowForm method = new DelShowForm(ShowForm);
            if (frm.InvokeRequired)
                this.Invoke(method, new object[] { frm, select, cam });
            else
                ShowForm(frm, select, cam);
        }

        public void SetRingLightControl(int ring)
        {
            string strData = "";
            string section = "";
            section = String.Format("CAMERA{0}", fCamera.CamNo);
            cFileIni.Set(section, "RingLight", ring.ToString(), CVar.PathCEnum.CAMERA_INI, false);
            CLight.Instance.SetRingLight[fCamera.CamNo - 1] = ring;

            if (ring >= 100)
            {
                strData = ring.ToString();
            }
            else if (ring < 100 && ring >= 10)
            {
                strData = "0" + ring.ToString();
            }
            else
            {
                strData = "00" + ring.ToString();
            }

            CLight.Instance.SendChannel = fCamera.CamNo;
            CLight.Instance.SendLevel = strData;
            CLight.Instance.eType = CONTROL_TYPE.LIGHT_CTRL;
            CLight.Instance.LightProcess = Obj_Global.CEnum.eLIGHT.WRITE;
        }

        public void SetSpotLightControl(int spot)
        {
            string strData = "";
            string section = "";
            section = String.Format("CAMERA{0}", fCamera.CamNo);
            cFileIni.Set(section, "RingLight", spot.ToString(), CVar.PathCEnum.CAMERA_INI, false);
            CLight.Instance.SetSpotLight[fCamera.CamNo - 1] = spot;

            if (spot >= 100)
            {
                strData = spot.ToString();
            }
            else if (spot < 100 && spot >= 10)
            {
                strData = "0" + spot.ToString();
            }
            else
            {
                strData = "00" + spot.ToString();
            }
            CLight.Instance.SendChannel = fCamera.CamNo + 2;
            CLight.Instance.SendLevel = strData;
            CLight.Instance.eType = CONTROL_TYPE.LIGHT_CTRL;
            CLight.Instance.LightProcess = Obj_Global.CEnum.eLIGHT.WRITE;
        }

        private void ShowForm(Form frm, bool select, int cam)
        {
            frm.StartPosition = FormStartPosition.Manual;
            switch (cam)
            {
                case 1:
                    frm.Location = new Point(frm.Width * 0, fCamera.pMain.fMain.Height / 5);
                    break;
                case 2:
                    frm.Location = new Point(frm.Width * 1, fCamera.pMain.fMain.Height / 5);
                    break;
            }
            if (select)
            {
                frm.Show();
            }
            else
                frm.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            SetParam();
            SetShowForm(this, false, fCamera.CamNo);
        }

        private void cbSpotLightOnOff_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox data = (CheckBox)sender;
            CLight.Instance.SendChannel = fCamera.CamNo + 2;
            CLight.Instance.OnOff = data.Checked;
            CLight.Instance.eType = CONTROL_TYPE.ON_OFF;
            CLight.Instance.LightProcess = Obj_Global.CEnum.eLIGHT.WRITE;
        }

        private void cbRingLightOnOff_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox data = (CheckBox)sender;
            CLight.Instance.SendChannel = fCamera.CamNo;
            CLight.Instance.OnOff = data.Checked;
            CLight.Instance.eType = CONTROL_TYPE.ON_OFF;
            CLight.Instance.LightProcess = Obj_Global.CEnum.eLIGHT.WRITE;
        }

        private void tbarCamSpotLight_ValueChanged(object sender, EventArgs e)
        {
            TrackBar tbar = (TrackBar)sender;
            SetSpotLightControl(tbar.Value);
        }

        private void tbarCamRingLight_ValueChanged(object sender, EventArgs e)
        {
            TrackBar tbar = (TrackBar)sender;
            SetRingLightControl(tbar.Value);
        }

        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {
            if (CLight.Instance.CommStatus)
            {
                lbSerialLightComm.Text = "Online";
                lbSerialLightComm.BackColor = Color.LimeGreen;
            }
            else
            {
                lbSerialLightComm.Text = "Offline";
                lbSerialLightComm.BackColor = Color.OrangeRed;
            }
            switch (fCamera.CamNo)
            { 
                case 1:
                    lbCamRingCurValue.Text = CLight.Instance.CurRingLight[0].ToString();
                    lbCamSpotCurValue.Text = CLight.Instance.CurSpotLight[0].ToString();
                    break;

                case 2:
                    lbCamRingCurValue.Text = CLight.Instance.CurRingLight[1].ToString();
                    lbCamSpotCurValue.Text = CLight.Instance.CurSpotLight[1].ToString();
                    break;
            }
        }

        private delegate void CTrackBarInvoke(TrackBar tb, int data);
        public void DelCTrackBarDataChange(TrackBar tb, int data)
        {
            CTrackBarInvoke method = new CTrackBarInvoke(CTrackBarDataChange);
            tb.Invoke(method, new object[] { tb, data });
        }
        private void CTrackBarDataChange(TrackBar tb, int data)
        {
            tb.Value = data;
        }

        private delegate void LabelInvoke(Label lb, string text, Color color);
        public void DelLabelChange(Label lb, string text, Color color)
        {
            LabelInvoke method = new LabelInvoke(LabelChange);
            lb.Invoke(method, new object[] { lb, text, color });
        }
        private void LabelChange(Label lb, string text, Color color)
        {
            lb.Text = text;
            lb.BackColor = color;
        }

        

    

        

        

      
    }
}
