using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Globalization;
using System.IO;

namespace Obj_Log
{
    public enum LOG_TXT { AlarmLog = 0, EventLog, CalibrationLog, AlignMonitorLog, ReviewMonitorLog, QueueImageProcess }

    public class CTxt
    {
        private string m_strDirectory;
        private string m_strFilePath;

        public CTxt(LOG_TXT type)
        {
            string path = Obj_Global.CVar.PathVariable.LogRootPath + type.ToString() +"\\";
            string d = DateTime.Now.ToString("yyMMdd");
            this.m_strDirectory = String.Format(path);
            this.m_strFilePath = m_strDirectory + "\\" + d + "_" + type.ToString() + ".txt";
        }

        public void LogSet(LOG_TXT type, object data)
        {
            string path = Obj_Global.CVar.PathVariable.LogRootPath + type.ToString() + "\\";
            string d = DateTime.Now.ToString("yyMMdd");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                this.m_strFilePath = m_strDirectory + "\\" + d + "_" + type.ToString() + ".txt";
            }
            else
            {
                this.m_strFilePath = path + "\\" + d + "_" + type.ToString() + ".txt";
            }
            this.SaveByStreamWriter(data);
        }

        private void SaveByFileStream(object data)
        {
            FileStream fs = new FileStream(this.m_strFilePath, FileMode.Append, FileAccess.Write);
            //object obj = DateTime.Now + "\t" + data;
            object obj = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "\t" + data;
            byte[] by = (byte[])obj;
            fs.Write(by, 0, by.Length);
            fs.Close();
        }

        private void SaveByStreamWriter(object data)
        {
            FileStream fs = new FileStream(this.m_strFilePath, FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);
            //object obj = DateTime.Now + "\t" + data;
            object obj = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "\t" + data;
            sw.WriteLine(obj);
            sw.Close();
            fs.Close();
        }
    }
}
