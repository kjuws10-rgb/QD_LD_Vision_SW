using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using Obj_SubGUI;
using Obj_Log;
using Obj_Global;
using Obj_Timer;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_VISION : Form
    {
        public enum REPEAT
        {
            STEP_NONE = 0,
            STEP_INIT = 10,
            STEP_MOVE = 20,
            STEP_INSP = 50,
            STEP_DONE = 100,

        }
        public enum RepeatMode{ ModeNone = 0, ModeInpos, ModeRepeat }

        //변수
        public MainControl pMain;
        private CTimer cTimer;

        private bool m_bFormVisible = false;
        private bool m_bThread  = false;          // thread 상태    
        //Repeat Thread Step
        private REPEAT m_RepeatStep     = REPEAT.STEP_NONE;
        //Repeat Mode
        private RepeatMode m_RepeatMode = RepeatMode.ModeInpos;

        // P1, p2 상태를 확인 (P1 = false, p2 = true)
        private bool        m_bRepeat = false;          
        //측정 Cnt 설정
        private int         nReplyCount = 0 ;
        //Motion의 이동량
        private double      dMoveAmountX = 0;
        private double      dMoveAmountY = 0;
        private double      dMoveAmountT = 0;
        //Position Move     Speed
        private double      dPosSpeed = 0;
        private string      strPosSpeed = "0";
        
        //Position Move Done Delay (Move 이후 Delay 시간 설정)
        private double      dPosDelay = 0;

        // 스테이지 이동완료 타임아웃 
        private const int   MOVE_TIME_OUT = 1000;        

        //thread
        private Thread thVision;
        

        /*
         * 설명 : 생성자
         * 변수 : mc     - [in] Main control
         * 출력 : None
         */
        public S_FORM_VISION(MainControl mc)
        {
            pMain = mc;
            InitializeComponent();
            Initialize();
        }

        /*
         * 설명 : 초기화
         * 변수 : None
         * 출력 : None
         */
        public void Initialize()
        {
            thVision = new Thread(new ThreadStart(this.RepeatVision));
            m_bThread = true;
            thVision.Start();

            cTimer = new CTimer();

        }



















        /*
         * 설명 : Radio btn 설정
         * 변수 : Radio btn Change evnet
         * 출력 : None
         */
        private void VisiRd_Repeat_CheckedChanged(object sender, EventArgs e)
        {
            m_RepeatMode = RepeatMode.ModeInpos;
            return;
        }




        /*
         * 설명 : Btn Run (반복 측정을 Run)
         * 변수 : btn Click evnet
         * 출력 : None
         */
        private void VisiBtnRun_Click(object sender, EventArgs e)
        {
            m_RepeatStep = REPEAT.STEP_INIT;
        }

        /*
         * 설명 : Btn Stop (반복 측정을 Stop)
         * 변수 : btn Click evnet
         * 출력 : None
         */
        private void VisiBtnStop_Click(object sender, EventArgs e)
        {
            m_RepeatStep = REPEAT.STEP_NONE;
        }

        /*
         * 설명 : Btn Close
         * 변수 : btn Click evnet
         * 출력 : None
         */
        private void VisiBtnClose_Click(object sender, EventArgs e)
        {
            m_bFormVisible = false;
            this.Hide();
        }

        /*
         * 설명 : Thread Repeat Vision Position
         * 변수 : None
         * 출력 : None
         */
        private void RepeatVision()
        {
            string  mstrLogMsg = "";
            long    mlngTimeStart = 0;
            int     nCurCnt = 0;
            double  dPosX = 0, dPosY = 0, dPosT = 0;

            while (m_bThread)
            {
                switch (m_RepeatStep)
                {
                    case REPEAT.STEP_NONE:
                        break;

                    //Reply init
                    case REPEAT.STEP_INIT:
                        //측정 cnt 초기화
                        nCurCnt = 0;
                        //측정 reply count 설정
                        nReplyCount = Convert.ToInt32(VisiNumRepeat.Value);
                        //현재 위치를 p1으로 설정
                        m_bRepeat = false;

                        //이동할 위치 변수 초기화
                        dPosX = 0;
                        dPosY = 0;
                        dPosT = 0;
                        
                        //move 이동량 (Repeat 일 경우 Position 2 위치)
                        dMoveAmountX = Convert.ToDouble(VisiNumPos2X.Value);
                        dMoveAmountY = Convert.ToDouble(VisiNumPos2Y.Value);
                        dMoveAmountT = Convert.ToDouble(VisiNumPos2T.Value);
                        //Position Move Speed
                        dPosSpeed = Convert.ToDouble(VisiNumSpeed.Value);
                        //Position Delay
                        dPosDelay = Convert.ToDouble(VisiNumDelay.Value);

                        m_RepeatStep = REPEAT.STEP_MOVE;
                        break;

                    //////////////////////////////////////////////////////////////////////////////////////  Move
                    case REPEAT.STEP_MOVE:
                        //현재 위치에서 계속 측정일 경우
                        if (m_RepeatMode == RepeatMode.ModeInpos)
                        {
                            m_RepeatStep = REPEAT.STEP_INSP;
                        }
                        //P1 <-> P2 (Reply) 측정일 경우
                        else if (m_RepeatMode == RepeatMode.ModeRepeat)
                        {
                            m_RepeatStep++;
                        }

                        break;

                    case REPEAT.STEP_MOVE + 1:
                        if(m_bRepeat)
                        {
                            //현재위치는 P2, P1 으로 이동
                            dPosX = dMoveAmountX;
                            dPosY = dMoveAmountY;
                            dPosT = dMoveAmountT;
                        }
                        else
                        {
                            //현재 위치는 P1, P2 으로 이동
                            dPosX = dMoveAmountX * (-1);
                            dPosY = dMoveAmountY * (-1);
                            dPosT = dMoveAmountT * (-1);
                        }

                        m_RepeatStep++;
                        break;


                    case REPEAT.STEP_MOVE + 2:
                        bool blnCheckMode = false;
                        if (pMain.fMain.fInitSetting.SimMode)
                        {
                            blnCheckMode = true;
                        }
                        else
                        {
                            if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALARM, CEnum.DATATYPE.INT, 0).ToString() == "1")
                                blnCheckMode = false;
                            else
                                blnCheckMode = true;
                        }

                        //UVW 구동이 불가능한 경우(PLC Alarm 일 경우)
                        if (!blnCheckMode)
                        {
                            //fAlarm.pfAlarm.SaveAlarm("btnManualXYTMove_Click Error", "H/W or Motor Interlock", "Check your Interlock I/O and Clear", ALARM_TYPE.ABORT);
                            // Interlock 알람 업데이트
                            pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");
                            //에러시 Step Done
                            m_RepeatStep = REPEAT.STEP_DONE;
                        }

                        m_RepeatStep++;
                        break;

                    case REPEAT.STEP_MOVE + 3:          // PLC에 이동량 Set 이후 이동 명령
                        double[] xyt = new double[3];
                        xyt[0] = dPosX / 1000;
                        xyt[1] = dPosY / 1000;
                        xyt[2] = dPosT / 1000;

                        // 해당 이동량을 UVW 축(X1,X2,Y1,Y2)로 변환
                        List<double> xytData = pMain.cAlignCore.GetInverseStageData(xyt);
                        List<double> resData = xytData;

                        // 모터 이동량 계산 데이터 PLC에 전달하기  (1mm --> 10000count)
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_POS, (resData[0]* 10000).ToString());
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_POS, (resData[1]* 10000).ToString());
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_POS, (resData[2]* 10000).ToString());
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_POS, (resData[3]* 10000).ToString());

                        //position move speed
                        if (dPosSpeed < 0)      strPosSpeed = "100";
                        else                    strPosSpeed = dPosSpeed.ToString("f0");

                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_SPEED, strPosSpeed);
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_SPEED, strPosSpeed);
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_SPEED, strPosSpeed);
                        pMain.cMelec.SetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_SPEED, strPosSpeed);
                        pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "0");

                        //plc에 해당 이동량을 SET
                        

                        mstrLogMsg = "Manual Align Stage Move Start";
                        pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                        mstrLogMsg = String.Format("X1={0:f4} X2={1:f4} Y1={2:f4} Y2={3:f4} [mm]", resData[0], resData[1], resData[2], resData[3]);
                        pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                        // uvw스테이지 구동 요청 명령어 ON
                        pMain.cMelec.SetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ, "1");

                        //plc에 Move 명령
                        

                        //현재 시간 확인(동작 명령에 따른 Timeout)
                        mlngTimeStart = cTimer.GetTimeNow();

                        m_RepeatStep++;
                        break;

                    case REPEAT.STEP_MOVE + 4:      // 동작이 완료 되었는지를 확인
                        //Stage All busy 가 아님 && Stage 가 멈추었다면7
                        if (pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_ALL_BUSY, CEnum.DATATYPE.INT, 0).ToString() == "0" && 
                            pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_POS_DONE, CEnum.DATATYPE.INT, 0).ToString() == "1")
                        {
                            m_RepeatStep = REPEAT.STEP_INSP;
                        }
                        else
                        {
                            //설정한 시간만큼 대기
                            if (cTimer.GetTimeNow() - mlngTimeStart > MOVE_TIME_OUT)
                            {
                                mstrLogMsg = String.Format("TIME OUT (MOTION MOVE)");
                                pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.AlignMonitorLog);

                                m_RepeatStep = REPEAT.STEP_DONE;
                            }
                            else
                            {

                            }
                        }

                        break;

                    //////////////////////////////////////////////////////////////////////////////////////  Inspection
                    case REPEAT.STEP_INSP:
                        //image capture
                        for (int i = 0; i < CVar.ALIGN_CAMERA_COUNT; i++)
                        {
                            pMain.fAlign.Camera[i].ACamera.CamProcessCtrl = CEnum.eCAMCTRL.TEACHING;
                        }
                        CVar.ProcessVariable.EQ_ALNCTRL = CEnum.eALNCTRL.MEASURE;

                        m_RepeatStep++;
                        break;

                    case REPEAT.STEP_INSP + 1:
                        //image 를 다 찍었는지를 판단 (측정완료되길 기다림)
                        if (!(CVar.ProcessVariable.EQ_ALNCTRL == CEnum.eALNCTRL.READY))
                        {
                            m_RepeatStep++;
                        }
                        else
                        {
                            //이미지를 안찍었을 경우에 대한 예외처리해야 함??
                        }

                        break;

                    case REPEAT.STEP_INSP + 2:
                        //score
                        double[] ScoreData = new double[4];
                        // 마크 좌표값 저장
                        double[] ImageData = new double[8];
                        //현재 Position 위치
                        double dPosInfo = 0;

                        //score
                        ScoreData[0] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Score;
                        ScoreData[1] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Score;
                        ScoreData[2] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Score;
                        ScoreData[3] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Score;
                        // 마크 좌표값 저장
                        ScoreData[0] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        ScoreData[1] = pMain.fAlign.Camera[CVar.CAM1].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        ScoreData[2] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        ScoreData[3] = pMain.fAlign.Camera[CVar.CAM2].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        ScoreData[4] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        ScoreData[5] = pMain.fAlign.Camera[CVar.CAM3].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;
                        ScoreData[6] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Col;
                        ScoreData[7] = pMain.fAlign.Camera[CVar.CAM4].MatchDataResult[(int)CEnum.eALIGNMODELTYPE.GLASS].Row;

                        //현재 Position 위치
                        if (m_bRepeat)  dPosInfo = 1;
                        else            dPosInfo = 0;    

                        // Log저장
                        mstrLogMsg = String.Format("Pos,{0:f3}, Cam1(XY_S), {1:f3}, {2:f3}, {3:f3}, Cam2(XY_S), {4:f3}, {5:f3}, {6:f3}, Cam3(XY_S), {7:f3}, {8:f3}, {9:f3}, Cam4(XY_S), {10:f3}, {11:f3}, {12:f3}, {13:f3}/{14:f3}",
                            dPosInfo,
                            ImageData[0], ImageData[1], ScoreData[0],
                            ImageData[2], ImageData[3], ScoreData[1],
                            ImageData[4], ImageData[5], ScoreData[2],
                            ImageData[6], ImageData[7], ScoreData[3],
                            nCurCnt     , nReplyCount
                            );
                        pMain.fAlign.DelLogSet(mstrLogMsg, LOG_TXT.CalibrationLog);

                        //현재 시간 확인
                        mlngTimeStart = cTimer.GetTimeNow();

                        m_RepeatStep++;
                        break;


                    case REPEAT.STEP_INSP + 3:
                        //설정한 시간만큼 대기
                        if(cTimer.GetTimeNow() - mlngTimeStart > dPosDelay)
                        {
                            m_RepeatStep++;
                        }
                        else
                        {

                        }

                        break;

                    case REPEAT.STEP_INSP + 4:
                        //설정한 count 만큰 reply
                        if (nCurCnt >= nReplyCount)
                        {
                            m_RepeatStep = REPEAT.STEP_DONE;        //done
                        }
                        else
                        {
                            //측정 count +1
                            nCurCnt++;
                            m_RepeatStep = REPEAT.STEP_MOVE;        //move

                        }

                        break;
                        
                    //////////////////////////////////////////////////////////////////////////////////////  Done
                    case REPEAT.STEP_DONE:
                        // Log저장
                        mstrLogMsg = String.Format("Repeat Reply Done");

                        nCurCnt     = 0;
                        nReplyCount = 0;
                        //이동할 위치 변수 초기화
                        dPosX =  0;
                        dPosY =  0;
                        dPosT =  0;
                        //이동량 변수 초기화
                        dMoveAmountX = 0;
                        dMoveAmountY = 0;
                        dMoveAmountT = 0;
                        //Position Move Speed 초기화
                        dPosSpeed = 0;
                        //Position Delay 초기화
                        dPosDelay = 0;

                        m_RepeatStep = REPEAT.STEP_NONE;
                        break;
                     
                    default: break;

                }

                Thread.Sleep(100);

            }
            thVision = null;
        }



        public bool FormVisible { get { return m_bFormVisible; } set { m_bFormVisible = value; } }      //  Form control [view / hide]

       
    }
}


