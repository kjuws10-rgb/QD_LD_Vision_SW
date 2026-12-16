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
using Obj_Log;
using Obj_SubGUI;
using Obj_Global;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_LOGVIEW : Form
    {
        public MainControl pMain;

        private readonly string LOG_PATH;						                        // INI파일명
        private readonly string IMAGE_FILE_PATH;						                // INI파일명
        private CIni cFileIni;								                                    // INI파일 Class

        private S_FORM_CAMERA_ALIGN[] LogViewAlignCamera = new S_FORM_CAMERA_ALIGN[CVar.ALIGN_CAMERA_COUNT];
        private int[] mintImageIndex = new int[4];                                      // 각 로그에서 실행할 이미지번호 인덱스
        private int[,] mintMaskLogIndex = new int[2, 4];
        private int[,] mintGlassLogIndex = new int[2, 4];
        private int[,] mintDisplayLogIndex = new int[2, 2];

        string mstrLogFilePath = "";

        public S_FORM_LOGVIEW(MainControl mc)
        {
            InitializeComponent();
            pMain = mc;
            cFileIni = new CIni("LOG VIEWER");
            CVar.PathVariable.CAMERA_INI = Application.StartupPath + "\\Camera\\Camera.ini";
            LOG_PATH = CVar.PathVariable.LogRootPath + "DataLog";
            IMAGE_FILE_PATH = CVar.PathVariable.LogRootPath + "ImageLog";

            try
            {
                // File List 초기 업데이트
                this.lvAlignLogFileList.Items.Clear();
                string searchPatterns = "*.csv|";
                string[] files = searchPatterns.
                    Split('|').
                    SelectMany(searchPattern => Directory.GetFiles(LOG_PATH, searchPattern)).ToArray();
                for (int i = 0; i < files.Length; i++)
                {
                    FileInfo fileInfo = new FileInfo(files[i]);
                    ListViewItem item = new ListViewItem(fileInfo.Name, 0);
                    ListViewItem viewitem = new ListViewItem(fileInfo.Name, 0);
                    item.SubItems.Add(fileInfo.DirectoryName.ToString());
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString()); // 파일 마지막 수정날짜
                    this.lvAlignLogFileList.Items.Add(item);
                }
            }
            catch { }

            // 카메라 생성자
            for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
            {
                LogViewAlignCamera[i] = new S_FORM_CAMERA_ALIGN(i + 1);
            }
            
            // 카메라 UI 붙이기
            LogViewAlignCamera[0].TopLevel = false;
            panelFLogCam1.Controls.Add(LogViewAlignCamera[0]);
            LogViewAlignCamera[0].Show();
            LogViewAlignCamera[1].TopLevel = false;
            panelFLogCam2.Controls.Add(LogViewAlignCamera[1]);
            LogViewAlignCamera[1].Show();
            LogViewAlignCamera[2].TopLevel = false;
            panelFLogCam3.Controls.Add(LogViewAlignCamera[2]);
            LogViewAlignCamera[2].Show();
            LogViewAlignCamera[3].TopLevel = false;
            panelFLogCam4.Controls.Add(LogViewAlignCamera[3]);
            LogViewAlignCamera[3].Show();
        }

        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {

        }

        private void lvLogList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (lvLogList.SelectedItems.Count == 1)
                {
                    ListView.SelectedListViewItemCollection items = lvLogList.SelectedItems;

                    for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                    {
                        ReviewShow(IMAGE_FILE_PATH, i + 1, Convert.ToInt32(items[0].SubItems[mintImageIndex[i]].Text));

                        //Invoke((MethodInvoker)delegate()
                        //{
                        //    // Mask 값 읽기
                        //    LogViewCamera[i].tbMaskXPos.Text = items[0].SubItems[mintMaskLogIndex[i, 0]].Text;
                        //    LogViewCamera[i].tbMaskYPos.Text = items[0].SubItems[mintMaskLogIndex[i, 1]].Text;
                        //    LogViewCamera[i].tbMaskScale.Text = items[0].SubItems[mintMaskLogIndex[i, 2]].Text;
                        //    LogViewCamera[i].tbMaskScore.Text = items[0].SubItems[mintMaskLogIndex[i, 3]].Text;
                        //    // Glass 값 읽기
                        //    LogViewCamera[i].tbGlassXPos.Text = items[0].SubItems[mintGlassLogIndex[i, 0]].Text;
                        //    LogViewCamera[i].tbGlassYPos.Text = items[0].SubItems[mintGlassLogIndex[i, 1]].Text;
                        //    LogViewCamera[i].tbGlassScale.Text = items[0].SubItems[mintGlassLogIndex[i, 2]].Text;
                        //    LogViewCamera[i].tbGlassScore.Text = items[0].SubItems[mintGlassLogIndex[i, 3]].Text;
                        //    // Display 값 읽기
                        //    LogViewCamera[i].tbImgProcessTime.Text = items[0].SubItems[mintDisplayLogIndex[i, 0]].Text;
                        //    LogViewCamera[i].tbImgIntensity.Text = items[0].SubItems[mintDisplayLogIndex[i, 1]].Text;
                        //});
                    }
                }
            }
            catch
            { 
            
            }
        }

        private void ReviewShow(string filePath, int iCamNo, int iImageNo)
        {
            String[] files = Directory.GetFiles(filePath + "\\Camera" + iCamNo, "*.jpg", SearchOption.AllDirectories);
            HObject ho_Image;
            HTuple hv_Width = 0;
            HTuple hv_Height = 0;
            HOperatorSet.GenEmptyObj(out ho_Image);

            foreach (string s in files)
            {
                if (s.Contains(iImageNo.ToString() + "_dump" + ".jpg"))
                {
                    HOperatorSet.ReadImage(out ho_Image, s);
                    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                    HOperatorSet.SetPart(LogViewAlignCamera[iCamNo - 1].WindowHandle, 0, 0, hv_Height - 1, hv_Width - 1);
                    HOperatorSet.DispObj(ho_Image, LogViewAlignCamera[iCamNo - 1].WindowHandle);
                    break;
                }
            }
            ho_Image.Dispose();
        }

        private void lvLogFileList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // check box 에 선택한 아이템 리스트를 받는다.
                ListView.SelectedListViewItemCollection checkItem = this.lvAlignLogFileList.SelectedItems;
                if (checkItem.Count > 0)
                {
                    foreach (ListViewItem item in checkItem)
                    {
                        string filename = item.SubItems[0].Text.ToString();
                        string filePath = item.SubItems[1].Text.ToString();
                        FileInfo fileInfo = new FileInfo(filePath);
                        mstrLogFilePath = fileInfo.FullName + "\\" + filename;
                    }
                }
                lvLogList.Clear();
                StreamReader sr = new StreamReader(mstrLogFilePath, Encoding.Default);

                string txtSpread = sr.ReadToEnd();
                string[] rows = txtSpread.Split("\r".ToCharArray());

                string[] delimiterCharC = rows[0].Split(",".ToCharArray());

                lvLogList.Columns.Clear();

                int cnt = 0;
                
                if (lvLogList.Items.Count <= 0)
                {
                    for (int i = 0; i < delimiterCharC.Length; i++)
                    {
                        lvLogList.Columns.Add(delimiterCharC[i], -2, HorizontalAlignment.Center);
                        if (delimiterCharC[i].Contains("SaveImageNo"))
                            mintImageIndex[cnt++] = i;
                    }
                }

                // Mask Index찾기 : Image X Pos
                SearchIndex(delimiterCharC, mintMaskLogIndex, 0, "MaskRow[pixel]");
                // Mask Index찾기 : Image Y Pos
                SearchIndex(delimiterCharC, mintMaskLogIndex, 1, "MaskCol[pixel]");
                // Mask Index찾기 : Image Scale
                SearchIndex(delimiterCharC, mintMaskLogIndex, 2, "MaskScale");
                // Mask Index찾기 : Image Score
                SearchIndex(delimiterCharC, mintMaskLogIndex, 3, "MaskScore");

                // Glass Index찾기 : Image X Pos
                SearchIndex(delimiterCharC, mintGlassLogIndex, 0, "GlassRow[pixel]");
                // Glass Index찾기 : Image Y Pos
                SearchIndex(delimiterCharC, mintGlassLogIndex, 1, "GlassCol[pixel]");
                // Glass Index찾기 : Image Scale
                SearchIndex(delimiterCharC, mintGlassLogIndex, 2, "GlassScale");
                // Glass Index찾기 : Image Score
                SearchIndex(delimiterCharC, mintGlassLogIndex, 3, "GlassScore");

                // Glass Index찾기 : Image X Pos 
                SearchIndex(delimiterCharC, mintDisplayLogIndex, 0, "TimeMeasure[msec]");
                SearchIndex(delimiterCharC, mintDisplayLogIndex, 1, "InTencity");


                for (int i = 1; i < rows.Length; i++)
                {
                    string[] items = rows[i].Split(",".ToCharArray());

                    ListViewItem lvi = new ListViewItem(items);

                    lvLogList.Items.Add(lvi);
                }
                sr.Close();
                lvLogList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            }
            catch(Exception exp)
            {
                //fAlarm.pfAlarm.SaveAlarm("Select item Csv File Read Error", "Please Log File Check", exp.ToString().Replace("\r\n ", "").Replace(",", ""), ALARM_TYPE.WARNING);
            }
        }

        private void SearchIndex(string[] source, int[,] resultIndex, int saveIndex, string parse)
        {
            int cnt = 0;
            string strparse = "Cam1";
            if (lvLogList.Items.Count <= 0)
            {
                for (int i = 0; i < source.Length; i++)
                {
                    if (source[i].Contains(strparse + parse))
                    {
                        resultIndex[cnt++, saveIndex] = i;
                        strparse = "Cam2";
                    }
                }
            }
        }

        private void lvLogFileList_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
        {
            e.NewWidth = lvAlignLogFileList.Columns[e.ColumnIndex].Width;
            e.Cancel = true;
        }

        private void lvLogFileList_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                this.lvAlignLogFileList.Items.Clear();
                string searchPatterns = "*.csv|";
                string[] files = searchPatterns.
                    Split('|').
                    SelectMany(searchPattern => Directory.GetFiles(LOG_PATH, searchPattern)).ToArray();
                for (int i = 0; i < files.Length; i++)
                {
                    FileInfo fileInfo = new FileInfo(files[i]);
                    ListViewItem item = new ListViewItem(fileInfo.Name, 0);
                    item.SubItems.Add(fileInfo.DirectoryName.ToString());
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString()); // 파일 마지막 수정날짜
                    this.lvAlignLogFileList.Items.Add(item);
                }
            }
            catch
            { }
        }

        private void btnLogFolderOpen_Click(object sender, EventArgs e)
        {
            string path = CVar.PathVariable.LogRootPath;
            System.Diagnostics.Process.Start(path);
        }

        
    }
}
