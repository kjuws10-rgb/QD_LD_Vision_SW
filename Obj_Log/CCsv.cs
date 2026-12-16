using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Globalization;
using System.IO;
using Obj_Global;

namespace Obj_Log
{
    public enum LOG_CSV { AlarmLog = 0,  }

    public class CCsv
    {
        private string mstrDirectory;
        private string mstrFilePath;
        private string mstrHeader;

        public CCsv(LOG_CSV type, string DirectPath, string header)
        {
            int a = CVar.ALIGN_CAMERA_COUNT;
            string str = CVar.strLogPath;

            if (CVar.strLogPath == "")      return;

            mstrDirectory = CVar.PathVariable.LogRootPath + DirectPath + "\\";
            //mstrDirectory = str + DirectPath + "\\";
            mstrFilePath = mstrDirectory + DateTime.Now.ToString("yyMMdd") + "_" + type.ToString() + ".csv";
            mstrHeader = header;
        }

        public void DataSet(LOG_CSV type, object data, bool line)
        {
            string d = DateTime.Now.ToString("yyMMdd");
            if (!Directory.Exists(mstrDirectory))
            {
                Directory.CreateDirectory(mstrDirectory);
            }
            mstrFilePath = mstrDirectory + DateTime.Now.ToString("yyMMdd") + "_" + type.ToString() + ".csv";
            if (!File.Exists(mstrFilePath))
            {
                SaveByStreamWriter(mstrHeader, true);
            }
            SaveByStreamWriter(data, line);
        }

        private void SaveByFileStream(object data)
        {
            try
            {
                FileStream fs = new FileStream(mstrFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                object obj = DateTime.Now + "\t" + data;
                byte[] by = (byte[])obj;
                fs.Write(by, 0, by.Length);
                fs.Close();
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("csv파일이 열려있습니다.");
            }
        }

        private void SaveByStreamWriter(object data, bool line)
        {
            try
            {
                FileStream fs = new FileStream(mstrFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                StreamWriter sw = new StreamWriter(fs, Encoding.GetEncoding("euc-kr"));
                if (line)
                {
                    sw.WriteLine(data);
                }
                else
                {
                    sw.Write(data);
                    sw.Write(',');
                }
                sw.Close();
                fs.Close();
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("csv파일이 열려있습니다.");
            }
        }
    }
}
