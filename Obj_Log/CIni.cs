using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Obj_Log
{
    public class CIni
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileSection(string lpAppName, byte[] lpszReturnBuffer, int nSize, string lpFileName);
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string data, string path);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder data, int size, string patth);


        private string mstrParent;

        public CIni(string strParent)
        {
            mstrParent = strParent;
        }

        public void Finalization()
        {

        }

        #region 메서드
        /// Ini 파일에 쓰기
        public bool CreateIniFile(string strFileName)
        {
            bool bReturn;
            FileInfo file = new FileInfo(strFileName);
            try
            {
                if (!file.Exists)
                {
                    FileStream fs = file.Create();
                    fs.Close();
                    bReturn = true;
                }
                else
                {
                    bReturn = false;
                }
                return bReturn;    
            }
            catch
            {
                bReturn = false;
                return bReturn;    
            }
        }

        public void Set(string sec, string key, string data, string strFileName, bool endline)
        {
            FileInfo file = new FileInfo(strFileName);
            if (!file.Exists)
            {
                FileStream fs = file.Create();
                fs.Close();
            }
            if (!endline)
            {
                WritePrivateProfileString(sec, key, data, strFileName);
            }
            else
            {
                data += Environment.NewLine;
                WritePrivateProfileString(sec, key, data, strFileName);
            }
        }
        /// <summary>
        /// Ini 파일 읽기
        public string Get(string sec, string key, string strFileName)
        {
            StringBuilder res = new StringBuilder();
            GetPrivateProfileString(sec, key, "-999", res, 32, strFileName).ToString();
            string str = res.ToString();
            if (str == "-999")
            {
                str = null;
                return key + " can not read.";
            }
            return str;
        }
        public string Get(string sec, string key, string def, string strFileName)
        {
            StringBuilder res = new StringBuilder();
            GetPrivateProfileString(sec, key, def, res, 32, strFileName).ToString();
            string str = res.ToString();
           
            return str;
        }
        #endregion

    }
}
