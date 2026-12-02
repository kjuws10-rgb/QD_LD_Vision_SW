using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Obj_Log;

namespace FORM_FOLDER_MANAGE
{
    public partial class FORM_FOLDER_MANAGE : Form
    {
        const int MF_BYPOSITION = 0x400;
        [DllImport("User32")]
        private static extern int RemoveMenu(IntPtr hMenu, int nPosition, int wFlags);
        [DllImport("User32")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("User32")]
        private static extern int GetMenuItemCount(IntPtr hWnd);

        private CIni cFileIni;

        private readonly string FODERMANAGE_INI;				    // INI파일명
        private string[] MainFolderPath = new string[3];
        public CFolderMonitor cFolderMonitor;
        private readonly string CAMERA_INI;						    //INI파일명
        private int mintFilePeriodDay;
        private string mstrDefaultLogPath = "D:\\Log\\";
        public FORM_FOLDER_MANAGE()
        {
            InitializeComponent();
            cFileIni = new CIni("FileMange");

            CAMERA_INI = Application.StartupPath + "\\Camera\\Camera.ini";
            mintFilePeriodDay = Int32.Parse(cFileIni.Get("COMMON", "FilePeriodDay", CAMERA_INI).ToString());
            numPeriod.Text = mintFilePeriodDay.ToString();
            try
            {
                mstrDefaultLogPath = "D:\\Log\\";
            }
            catch (Exception)
            {
                mstrDefaultLogPath = "D:\\Log\\";
            }
            

            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            int menuItemCount = GetMenuItemCount(hMenu);
            RemoveMenu(hMenu, menuItemCount - 1, MF_BYPOSITION);
            RemoveMenu(hMenu, menuItemCount - 3, MF_BYPOSITION);

            int count = 0;
            foreach (Process process in Process.GetProcesses())
            {
                if (process.ProcessName.StartsWith("FolderManagement"))
                {
                    count += 1;
                }
            }
            if(count > 1)
                Environment.Exit(0);

            FODERMANAGE_INI = Application.StartupPath;
            for (int i = 0; i < MainFolderPath.Length; i++)
            {
                MainFolderPath[i] = FODERMANAGE_INI + "\\Chamber" + (i + 1) + "\\Chamber" + (i + 1) + "Log";
            }
            this.Initialize();
            WindowState = FormWindowState.Minimized;
        }
        public void Initialize()
        {
            cFolderMonitor = new CFolderMonitor(this);
            cFolderMonitor.eProc = PROC.MNT_START;
            cFolderMonitor.Start(100, "Folder Monitor");
        }
        private string[] GetDirectory(string path)
        {
            string[] dirs;
            return dirs = Directory.GetDirectories(path);
        }

        public void GetFileSearch()
        {
            //for (int i = 0; i < MainFolderPath.Length; i++)
            //{
            //    // Main Folder내에 하부 폴더 검색
            //    FolderMonitor(MainFolderPath[i]);
            //}

            FolderMonitor(mstrDefaultLogPath);
        }
        public void GetDriveCheck()
        {
            Invoke((MethodInvoker)delegate ()
            {
                DriveInfo info = new DriveInfo("D");
                tbFreeSpace.Text = (info.AvailableFreeSpace / 1000000000).ToString("") + " GB";
            });
            
        }
        private void FileMonitor(string file)
        {
            FileInfo info = new FileInfo(file);
            DateTime time = info.LastWriteTime.Date;
            int day;

            day = DateTime.Now.DayOfYear - time.Date.DayOfYear;
            
            if(DateTime.Now.Year == time.Date.Year && day > mintFilePeriodDay)
            {
                info.Delete();
            }
            else if (DateTime.Now.Year != time.Date.Year)
            {
                if(DateTime.Now.Year > time.Date.Year)
                {
                    int sumday = 0;
                    for (int i = 0; i < 12; i++)
                    {
                        // 해당 년도의 일수 합산
                        sumday += DateTime.DaysInMonth(time.Date.Year, i + 1);
                    }

                    day = DateTime.Now.DayOfYear + (sumday - time.Date.DayOfYear);

                    if (day > (int)numPeriod.Value)
                    {
                        info.Delete();
                    }

                }
            }
        }
        private bool FileExist(string path)
        {
            bool bReturn = false;
            try
            {
                string[] files = Directory.GetFiles(path, $"*.*");
                foreach (string f in files)
                {
                    // File의 조건에 따라 제거 또는 생존
                    FileMonitor(f);
                }
                bReturn = true;
                return bReturn;
            }
            catch
            {
                bReturn = false;
                return bReturn;
            }

            
        }
        private void FolderMonitor(string folder)
        {
            if (!FileExist(folder))         // Folder가 존재하지 않으면 작업없이 return
                return;
            string[] temp1 = GetDirectory(folder);
            for (int i = 0; i < temp1.Length; i++)
            {
                FileExist(temp1[i]);
                string[] temp2 = GetDirectory(temp1[i]);
                if (temp2.Length > 0)
                {
                    for (int j = 0; j < temp2.Length; j++)
                    {
                        FolderMonitor(temp2[j]);
                    }
                }
            }
        }
        private void numPeriod_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown obj = (NumericUpDown)sender;
            mintFilePeriodDay = (int)obj.Value;
            cFileIni.Set("COMMON", "FilePeriodDay", mintFilePeriodDay.ToString(), CAMERA_INI, false);
        }
        private void frmFolderManagement_FormClosing(object sender, FormClosingEventArgs e)
        {
            cFolderMonitor.eProc = PROC.END;
            cFolderMonitor.Stop();
        }

        private void notifyIcon_MouseClick(object sender, MouseEventArgs e)
        {
            //UseTray();
        }
        public void UseTray()
        {
            notifyIcon.BalloonTipText = "Folder Management Program입니다.";
            notifyIcon.BalloonTipTitle = "Folder Monitoring";
            notifyIcon.ShowBalloonTip(3000);
        }

        private void frmFolderManagement_Resize(object sender, EventArgs e)
        {
            if (FormWindowState.Minimized == WindowState)
            {
                notifyIcon.Visible = true;
                this.Hide();
                UseTray();
            }
            else if (FormWindowState.Normal == WindowState)
            {
                notifyIcon.Visible = false;
                this.ShowInTaskbar = true;
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Visible = true;
            this.ShowInTaskbar = true;
            this.WindowState = FormWindowState.Normal;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            Application.Exit();
        }

        
    }
}
