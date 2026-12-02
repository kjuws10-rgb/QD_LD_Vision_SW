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
using Obj_Global;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_BOTTOM : Form
    {
        public MainControl pMain;

        public string FormName = "";

        public S_FORM_BOTTOM(MainControl mc)
        {
            InitializeComponent();
            pMain = mc;
            ClickEventHandlerInit();
            pMain.pfLogBox.TopLevel = false;
            pMain.pfLogBox.Show();
            panelLogBox.Controls.Add(pMain.pfLogBox);
        }

        public void ClickEventHandlerInit()
        {
            btnIO.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            btnReview.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            btnLogView.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            btnReview.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            btnVision.Click += new EventHandler(pMain.pfLogBox.OnClicked);
            btnAlarmWindow.Click += new EventHandler(pMain.pfLogBox.OnClicked);
        }

        private void btnVision_Click(object sender, EventArgs e)
        {
            pMain.fMain.SelectWorkMenu(CEnum.eMENU.VISION);
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            MessageBox.Show("SDC Program Open 예정");

        }

        private void btn_Repeat_Click(object sender, EventArgs e)
        {
            pMain.fMain.SelectWorkMenu(CEnum.eMENU.REPEAT);
        }

        private void btnIO_Click(object sender, EventArgs e)
        {
            pMain.fMain.SelectWorkMenu(CEnum.eMENU.IO);
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            pMain.fMain.SelectWorkMenu(CEnum.eMENU.SETTING);
        }

        private void btnAlarmWindow_Click(object sender, EventArgs e)
        {
            //if (//fAlarm.pfAlarm.AlarmIsShown == false)
            //{
            //    //fAlarm.pfAlarm.Show();
            //    //fAlarm.pfAlarm.AlarmIsShown = true;
            //}
            //else
            //{
            //    //fAlarm.pfAlarm.Hide();
            //    //fAlarm.pfAlarm.AlarmIsShown = false;
            //}

        }
        private void btnVision_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == Keys.Control)    // Ctrl 키 조합
                {
                    switch (e.KeyCode)
                    {
                        case Keys.D9:  // 숫자 1키
                            // 파라미터 읽기
                            pMain.pfAlignCore.ReadParam();
                            // 현재 스테이지에 해당하는 파일위치 찾기
                            DirectoryInfo info = new DirectoryInfo(CVar.PathVariable.ALIGN_PATH);
                            FileInfo[] ArrStrFile = info.GetFiles("*.");
                            //Directory.GetFiles(ALIGN_PATH, 
                            pMain.pfAlignCore.SelectFilePath = ArrStrFile[pMain.pfAlignCore.AlignStageNo].FullName;
                            // 얼라인 데이터 불러오기
                            pMain.cAlignCore.GetUpdateDataAlignParam();
                            // 화면 뿌리기
                            pMain.pfAlignCore.GetUIUpdate();
                            pMain.pfAlignCore.ShowDialog(pMain.fMain);
                            break;
                    }
                }
            }
            catch
            { 
            }
            
        }

        private void btnReview_KeyDown(object sender, KeyEventArgs e)
        {

        }

        
    }
}
