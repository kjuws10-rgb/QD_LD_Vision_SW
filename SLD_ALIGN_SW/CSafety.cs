using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Obj_Global;
using Obj_Thread;

namespace SLD_ALIGN_SW
{
    public class CSafety : CtrlThread
    {
        private List<CStruct.SafetyAlarmInfo> SafetyList = new List<CStruct.SafetyAlarmInfo>();

        public MainControl pMain;
        public static bool AlarmDetect = false;
        public static bool ProcessAbortAlarmDetect = false;     // Abort버튼 누를 시 강제 프로세스 종료 및 알람 발생 버튼
        public CSafety(MainControl mc)
        {
            pMain = mc;
            Initialize();
        }

        private CStruct.SafetyAlarmInfo tempdata = new CStruct.SafetyAlarmInfo();
        private int AlarmCount = 0;
        public override void Run()
        {
            //if (fAlarm.pfAlarm.AlarmCheckRetry)
            //{
            //    AlarmCount = 0;
            //    if (ProcessAbortAlarmDetect == true)
            //    {
            //        tempdata.AlarmDetect = true;    tempdata.AlarmName = SafetyList[0].AlarmName;   tempdata.AlarmNo = SafetyList[0].AlarmNo;
            //        SafetyList[0] = tempdata;
            //    }
            //    else
            //    {
            //        tempdata.AlarmDetect = false;   tempdata.AlarmName = SafetyList[0].AlarmName;   tempdata.AlarmNo = SafetyList[0].AlarmNo;
            //        SafetyList[0] = tempdata;
            //    }
            //
            //    if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALARM, CEnum.DATATYPE.INT, 0).ToString() == "1")
            //    {
            //        tempdata.AlarmDetect = true; tempdata.AlarmName = SafetyList[1].AlarmName; tempdata.AlarmNo = SafetyList[1].AlarmNo;
            //        SafetyList[1] = tempdata;
            //    }
            //    else
            //    {
            //        tempdata.AlarmDetect = false; tempdata.AlarmName = SafetyList[1].AlarmName; tempdata.AlarmNo = SafetyList[1].AlarmNo;
            //        SafetyList[1] = tempdata;
            //    }
            //    
            //    if (pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALARM_RO, CEnum.DATATYPE.INT, 0).ToString() == "1")
            //    {
            //        tempdata.AlarmDetect = true; tempdata.AlarmName = SafetyList[2].AlarmName; tempdata.AlarmNo = SafetyList[2].AlarmNo;
            //        SafetyList[2] = tempdata;
            //    }
            //    else
            //    {
            //        tempdata.AlarmDetect = false; tempdata.AlarmName = SafetyList[2].AlarmName; tempdata.AlarmNo = SafetyList[2].AlarmNo;
            //        SafetyList[2] = tempdata;
            //    }
            //
            //    // 등록된 Safety List에 대한 값을 업데이트한 후 한개라도 알람이 발생할 경우 대표 변수값을 업데이트 함
            //    for (int i = 0; i < SafetyList.Count; i++)
            //    {
            //        if (SafetyList[i].AlarmDetect == true)
            //        {
            //            AlarmCount++;
            //            //fAlarm.pfAlarm.SaveAlarm("Alarm No : " + SafetyList[i].AlarmNo, SafetyList[i].AlarmName, "", ALARM_TYPE.ABORT);
            //        }
            //    }
            //
            //    if (AlarmCount > 0)
            //    {
            //        AlarmDetect = true;
            //        //fAlarm.pfAlarm.AlarmCheckRetry = false;
            //        //System.Threading.Thread.Sleep(500);
            //    }
            //    else
            //    {
            //        AlarmDetect = false;
            //        //fAlarm.pfAlarm.AlarmCheckRetry = true;
            //    }
            //
            //}
        }
        private void Initialize()
        {
            CStruct.SafetyAlarmInfo data = new CStruct.SafetyAlarmInfo();
            data.AlarmDetect = false;
            data.AlarmName = "프로세스 강제 종료 알람 발생";
            data.AlarmNo = 1000;
            SafetyList.Add(data);

            data.AlarmDetect = false;
            data.AlarmName = "PLC 알람 발생";
            data.AlarmNo = 1001;
            SafetyList.Add(data);

            data.AlarmDetect = false;
            data.AlarmName = "Vision 알람 발생";
            data.AlarmNo = 1002;
            SafetyList.Add(data);

            //this.Start(CVar.SAFETY_THREAD_TIMER, "Safety Display Scanning");
        }
        public void DeInitialize()
        {
            this.Stop();
        }
    }
}
