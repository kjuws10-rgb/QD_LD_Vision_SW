using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Obj_Thread;

namespace FORM_FOLDER_MANAGE
{
    public enum PROC { WAIT = 0, MNT_START, END }
    public class CFolderMonitor : CtrlThread
    {
        public FORM_FOLDER_MANAGE fFolderManagement;
        public CFolderMonitor(FORM_FOLDER_MANAGE refFolderManagement)
        {
            fFolderManagement = refFolderManagement;
        }
        public PROC eProc = new PROC();
        public override void Run()
        {
            switch(eProc)
            {
                case PROC.WAIT:

                    break;

                case PROC.MNT_START:
                    fFolderManagement.GetFileSearch();
                    fFolderManagement.GetDriveCheck();
                    break;

                case PROC.END:
                    break;

            }
        }
    }
}
