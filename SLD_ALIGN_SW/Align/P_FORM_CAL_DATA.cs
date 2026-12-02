using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SLD_ALIGN_SW
{
    public partial class P_FORM_CAL_DATA : Form
    {
        private P_FORM_ALIGN_CORE mpfAlignCore;
        private CAlignCore mcAlignCore;
        private int mintStageNo;
        

        public P_FORM_CAL_DATA(P_FORM_ALIGN_CORE alignform, CAlignCore core, int StgNo)
        {
            InitializeComponent();
            mpfAlignCore = alignform;
            mcAlignCore = core;
            mintStageNo = StgNo;
            // Align설정창 숨기기
            mpfAlignCore.Hide();
            // 해당 스테이지No에 대한 캘리브레이션 데이터 업데이트
            DisplayData();
            this.TopMost = true;
        }

        public void DisplayData()
        {
            List<List<double>> motorData = mcAlignCore.AlignParam[mintStageNo].CalStageCmd;
            List<List<double>> imageData = mcAlignCore.AlignParam[mintStageNo].CalImageData;
            StringBuilder cmd = new StringBuilder();
            StringBuilder img = new StringBuilder();
            for (int i = 0; i < motorData.Count; i++)
            {
                // 스트링 변수에 데이터 담아두기
                if (motorData.Count == imageData.Count)
                {
                    for (int j = 0; j < motorData[i].Count; j++)
                    {
                        cmd.Append(motorData[i][j].ToString("f4"));
                        cmd.Append("\t");
                    }
                    for (int k = 0; k < motorData[i].Count; k++)
                    {
                        img.Append(imageData[i][k].ToString("f3"));
                        img.Append("\t");
                    }
                    cmd.Append(Environment.NewLine);
                    img.Append(Environment.NewLine);
                }
                else
                {
                    for (int j = 0; j < motorData[i].Count; j++)
                    {
                        cmd.Append(motorData[i][j].ToString("f4"));
                        cmd.Append("\t");
                    }
                    cmd.Append(Environment.NewLine);
                }

                // 담아둔 데이터 textbox에 뿌려주기
                if (motorData.Count == imageData.Count)
                {
                    tbMotorCommandPosition.Text = cmd.ToString();
                    tbCameraImagePosition.Text = img.ToString();
                }
                else
                {
                    tbMotorCommandPosition.Text = cmd.ToString();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            mpfAlignCore.cbCalDataView.Checked = false;
            mpfAlignCore.Show();
            this.Close();
        }

        private void btnManualCalibSet_Click(object sender, EventArgs e)
        {

        }
    }
}
