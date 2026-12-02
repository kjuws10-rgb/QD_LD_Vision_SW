using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FolderManagement
{
    public class CFileIni
    {
        #region 외부함수
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileSection(string lpAppName, byte[] lpszReturnBuffer, int nSize, string lpFileName);
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string data, string path);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder data, int size, string patth);
        #endregion


        #region 멤버변수
        private string mstrParent;
        #endregion


        #region 생성자
        /// <summary>
        /// 생성자
        /// </summary>
        /// 
        //public CFileIni(LOG_INI name, string DirectPath)
        //{
        //    mstrDirectory = Environment.CurrentDirectory + "\\" + DirectPath + "\\";
        //    mstrFilePath = mstrDirectory + name.ToString() + ".ini";
        //}
        //public CFileIni(string name, string DirectPath)
        //{
        //    mstrDirectory = Environment.CurrentDirectory + "\\" + DirectPath + "\\";
        //    mstrFilePath = mstrDirectory + name.ToString() + ".ini";
        //}
        public CFileIni(string strParent)
        {
            mstrParent = strParent;
        }
        #endregion

        #region
        /// <summary>
        /// 소멸자
        /// </summary>
        public void Finalization()
        {

        }
        #endregion

        #region 메서드
        /// <summary>
        /// Ini 파일에 쓰기
        /// </summary>
        /// <param name="strSectionName">섹션</param>
        /// <param name="strEntryName">변수</param>
        /// <param name="strEntryString">값</param>
        /// <param name="strFileName">ini 파일경로</param>
        public bool CreateIniFile(string strFileName)
        {
            bool bReturn;
            FileInfo file = new FileInfo(strFileName);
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
        public void Set(string strSectionName, string strEntryName, string strEntryString, string strFileName)
        {
            long uintReturn;
            //uintReturn = WritePrivateProfileString(strSectionName, strEntryName, strEntryString, Application.StartupPath + "\\" + strFileName);
            uintReturn = WritePrivateProfileString(strSectionName, strEntryName, strEntryString, strFileName);
            // ini파일은 메모리에 캐시 되어 최초의 3개의 인수로 NULL을 지정하면 파일을 플래시합니다.
            uintReturn = WritePrivateProfileString(null, null, null, strFileName);
        }

        /// <summary>
        /// Ini 파일 읽기
        /// </summary>
        /// <param name="strSectionName"></param>
        /// <param name="strEntryName"></param>
        /// <param name="strFileName"></param>
        /// <param name="blnDispMsg"></param>
        /// <returns></returns>
        public StringBuilder Get(string sec, string key, string strFileName)
        {
            StringBuilder res = new StringBuilder();
            try
            {
                //FileInfo file = new FileInfo(mstrFilePath);
                //if (!file.Exists)
                //{
                //    Directory.CreateDirectory(mstrDirectory);
                //    FileStream fs = file.Create();
                //    fs.Close();
                //}
                GetPrivateProfileString(sec, key, "(NONE)", res, 32, strFileName);
            }
            catch
            {
                //fAlarm.pfAlarm.SaveAlarm(mstrParent, "IniFile " + key + " can not be read.", exp.Message, ALARM_TYPE.ABORT);
                MessageBox.Show("IniFile " + key + " can not be read.");
            }
            
            return res;
        }
        public string Get(string strSectionName, string strEntryName, string strFileName, bool blnDispMsg)
        {
            int entryLength;
            string strEntryStringValue;
            System.Text.StringBuilder strEntryString = new System.Text.StringBuilder(256);
            //entryLength = GetPrivateProfileString(strSectionName, strEntryName, "NoEntryName", strEntryString, (uint)(strEntryString.Capacity), Application.StartupPath + "\\" + strFileName);
            //entryLength = GetPrivateProfileString(strSectionName, strEntryName, "-999", strEntryString, (uint)(strEntryString.Capacity), Application.StartupPath + "\\" + strFileName);
            entryLength = GetPrivateProfileString(strSectionName, strEntryName, "-999", strEntryString, (int)(strEntryString.Capacity), strFileName);
            strEntryStringValue = strEntryString.ToString();


            //문자열에 ';' 있으면 ';' 이후 문자는 제거 
            if (strEntryStringValue.Contains(";"))
            {
                strEntryStringValue = strEntryStringValue.Substring(0, strEntryStringValue.IndexOf(';'));
            }
            //문자열에 빈칸 있으면 제거
            strEntryStringValue = strEntryStringValue.Trim();
            strEntryStringValue = strEntryStringValue.Replace(" ", "");

            if (strEntryStringValue == "-999")
            {
                //fAlarm.pfAlarm.SaveAlarm(mstrParent, "IniFile " + strEntryName + " can not be read.", " ", ALARM_TYPE.ABORT);
                MessageBox.Show("IniFile " + strEntryName + " can not be read.");
            }
            return strEntryStringValue;
        }


        //Key 전체 읽기
        public ListViewItem[] GetKeys(string strFileName, string category)
        {
            byte[] buffer = new byte[2048];

            GetPrivateProfileSection(category, buffer, 2048, strFileName);
            String[] tmp = Encoding.ASCII.GetString(buffer).Trim('\0').Split('\0');

            ListViewItem[] result = new ListViewItem[200];
            int i = 0;
            foreach (String entry in tmp)
            {

                result[i] = new ListViewItem();
                result[i].Text = entry.Substring(0, entry.IndexOf("="));
                result[i].SubItems.Add(entry.Substring(entry.IndexOf("=") + 1));
                i++;
            }
            return result;
        }


        public List<string> CountKey(string strFileName, string category)
        {
            byte[] buffer = new byte[2048];

            GetPrivateProfileSection(category, buffer, 2048, strFileName);
            String[] tmp = Encoding.ASCII.GetString(buffer).Trim('\0').Split('\0');

            List<string> result = new List<string>();
            foreach (String entry in tmp)
            {
                result.Add(entry.Substring(0, entry.IndexOf("=")));
            }

            return result;
        }
        #endregion

    }
}
