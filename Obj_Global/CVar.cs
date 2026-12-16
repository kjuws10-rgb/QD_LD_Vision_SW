using System;
using HalconDotNet;
using System.Collections.Generic;

namespace Obj_Global
{
    public class  CStruct
    {
        public struct MInfo
        {
            public int No;
            public CEnum.M_InOut InOut;
            public CEnum.M_Type Type;
            public string Address;
            public string IOName;
            public int Index;
            public short Size;
            public short SubIndex1;
            public short SubIndex2;
            public object Value;
        }
        public struct AlignParam
        {
            public int StageNo;
            public CEnum.eSTAGETYPE StageType;
            public double StageRadius;
            public List<double> StagePos;
            public List<double> StageDir;
            public string Weight;
            public double CalLimitXY;
            public double CalLimitTH;
            public int CalNumXY;
            public int CalNumTH;
            public int CameraCount;
            public int ViewCount;
            public string TargetPos;
            public string[] CameraPos;
            public string[] CameraRes;
            public string AlignCamIndex;
            public string AlignTargetIndex;
            public string CurrentImageData;
            public int FindCamera;
            public List<List<double>> CalStageCmd;
            public List<List<double>> CalImageData;
            public List<double> AutoOffsetData;
            public List<double> AlignCmdData;
            public List<double> FwdAlignData;
        }
        public struct MatchResult
        {
            public double Angle;
            public double Row;
            public double Col;
            public double Scale;
            public int Score;
            public int FindMark;
        }
        public struct ModelDrawing
        {
            // Circle(Mask)
            public double Radius;
            // Cross(Glass)
            public double SizeX;
            public double SizeY;
            public double Depth;
            // 공통
            public double Boader;
            public double PixelResolution;
            public int ModelingCount;
            public int Ratio;
        }
        public struct ModelFinding
        {
            // 공통
            public double MinScore;
            public double MaxOverlap;
            public int NumLevels;
            public string SubPixel;  // Gray, Shape사용법이 다름
            // NCC만
            public double Mult;
            public bool MultOption;
            // Shape만
            public double Greediness;
        }
        public struct ModelParam
        {
            public ModelDrawing ModelDrawing;
            public ModelFinding ModelFinding;
            public CEnum.eMATCHTYPE MatchType;
            public double MinAngle;
            public double MaxAngle;
            public double MinScale;
            public double MaxScale;
            public HTuple Constrat;
            public HTuple ConstratMin;
            public bool ContrastAuto;
            public bool ContrastMinAuto;
            public string Metric;  // Gray, Shape사용법이 다름
            public CEnum.eBACKGROUND BackImage;
        }
        public struct ModelList
        {
            public string ModelName;
            public string ModelPath;
            public MatchResult MatchResult;
            public ModelParam ModelParam;
        }
        public struct AlignTeachInfo
        {
            public int AlignCameraCount;
            public int MarkCountInCamera;
            public CEnum.eALIGNMODELTYPE TargetInfo;
            public CEnum.eALIGNMODELTYPE AlignMarkType;
            public CEnum.eALIGNMETHOD AlignMethod;
        }

        public struct SafetyAlarmInfo
        {
            public string AlarmName;
            public int AlarmNo;
            public bool AlarmDetect;
        }

        public struct AlarmInfo
        {
            public int No;                  // Alarm 번호
            public string AlarmName;        // Alarm 이름
            public CEnum.M_AlarmType Type;  // Alarm Type : 0 : WARING(경알람), 1: ABOART(중알람)
            public string Detail;           // Alarm 내용 상세 설명
            public string Solution;      // Alarm 대응 방법
        }



    }

    public partial class CVar
    {
        public static int PROCESS_THREAD_TIMER = 100;   // ms
        public static int SAFETY_THREAD_TIMER = 200;       // ms
        public static int MELSEC_THREAD_TIMER = 10;       // ms
        public static int CAMERA_THREAD_TIMER = 1;       // ms
        public static int ALIGN_CAMERA_COUNT = 4;
        public static int REVIEW_CAMERA_COUNT = 1;
        public static int ALIGN_MARK_COUNT = 2;
        public static int REVIEW_MARK_COUNT = 3;
        public static int CAM1 = 0;
        public static int CAM2 = 1;
        public static int CAM3 = 2;
        public static int CAM4 = 3;
        public static int STAGE_MOTOR_RESOLUTION = 10000;
        public static int MELSEC_DATA_RESOLUTION = 10000;
        public static int STAGE_MOVE_CMD_DELAY = 100;
        public static int CALIBRATION_STAGE_MOVE_DONE_DELAY = 1000;
        public static int MOVE_TIME_OUT = 100;     // 10에 1초
        public static int INTERFACE_TIME_OUT = 100;     // 10에 1초

        public static string strLogPath;

        public static double VirtualOriginX1 = 0;
        public static double VirtualOriginX2 = 0;
        public static double VirtualOriginY1 = 0;
        public static double VirtualOriginY2 = 0;

        public static string LIGHT_CONTROL_IP_0 = "192.168.0.150";
        public static int LIGHT_CONTROL_PORT_0 = 4470;
        public static string LIGHT_CONTROL_IP_1 = "192.168.0.160";
        public static int LIGHT_CONTROL_PORT_1 = 4480;


        public class PathVariable
        {
            public static bool SimulationMode = false;

            public static string LogRootPath
            {
                get
                {
                    return SimulationMode
                        ? System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SimulationLog") + "\\"
                        : "D:\\Wonik\\Log\\";
                }
            }

            public static string AlignLogRootPath
            {
                get { return SimulationMode ? LogRootPath : "D:\\Log\\"; }
            }

            public static string ALIGN_PATH;
            public static string CAMERA_PATH;
            public static string CAMERA_INI;
            public static string REVIEW_INI;
            public static string REVIEW_IMAGE_PROCESS_INI;
            public static string ALIGN_INI;
            public static string MELSEC_INI;
            public static string ALARMLIST_INI;
        }

        public class ProcessVariable
        {
            // Process 관련 변수
            public static CEnum.eEQSTATUS EQ_STATUS;
            public static CEnum.ePROCCTRL EQ_PROCCTRL;
            public static CEnum.eALNCTRL EQ_ALNCTRL;
            public static CEnum.eALARMNUM EQ_ALARM_NO;
        }

        public class MelsecVariable
        {
            // Melsec 전역변수
            public static short DEV_CH_NO;
            public static int NETWORK_NO;
            public static short MODE;       // Loop to Loop일 경우 -1로 설정
            public static short DEV_TYPE;
            public static int STATION_NO;

            public static int START_IN_BIT;
            public static int START_IN_WORD;
            public static int START_OUT_BIT;
            public static int START_OUT_WORD;

            public static int READ_BIT_SIZE;        // 0~65536
            public static int READ_WORD_SIZE;    // 사용할 범위 사이즈에 x2만큼 사이즈가 필요 Read Size가 Byte임
            public static int WRITE_BIT_SIZE;
            public static int WRITE_WORD_SIZE;
            public static int TOTAL_IN_COUNT;
            public static int TOTAL_OUT_COUNT;

            public static short[] mReadBitData;           // 0~65536
            public static short[] mReadWordData;    // 사용할 범위 사이즈에 x2만큼 사이즈가 필요 Read Size가 Byte임
            public static short[] mWriteBitData;
            public static short[] mWriteWordData;

            public static object mobjLock = new object();
            public static CStruct.MInfo MIO = new CStruct.MInfo();
            public static bool mblnPlcCommStatus;
        }

        public class AlarmVariable
        {
            // Melsec 전역변수
            public static short DEV_CH_NO;
            public static int NETWORK_NO;
            public static short MODE;       // Loop to Loop일 경우 -1로 설정
            public static short DEV_TYPE;
            public static int STATION_NO;

            public static int START_IN_BIT;
            public static int START_IN_WORD;
            public static int START_OUT_BIT;
            public static int START_OUT_WORD;

            public static int READ_BIT_SIZE;        // 0~65536
            public static int READ_WORD_SIZE;    // 사용할 범위 사이즈에 x2만큼 사이즈가 필요 Read Size가 Byte임
            public static int WRITE_BIT_SIZE;
            public static int WRITE_WORD_SIZE;
            public static int TOTAL_IN_COUNT;
            public static int TOTAL_OUT_COUNT;

            public static short[] mReadBitData;           // 0~65536
            public static short[] mReadWordData;    // 사용할 범위 사이즈에 x2만큼 사이즈가 필요 Read Size가 Byte임
            public static short[] mWriteBitData;
            public static short[] mWriteWordData;

            public static object mobjLock = new object();
            public static CStruct.MInfo MIO = new CStruct.MInfo();
            public static bool mblnPlcCommStatus;
        }

        public class McProtocolVariable
        {
            public static string McProtocolIp;
            public static int McProtocolPort;
        }

        // =================================================================================================
        // Align Light 설정 파일 경로
        // =================================================================================================
        public static string LIGHT_PARAM_PATH = "";
        public static string LIGHT_PARAM_INI = "";

        // =================================================================================================
        // Align Light Controller 기본 통신 설정
        // =================================================================================================
        public static bool LIGHT_CONTROL_ENABLE = true;                 // 조명 컨트롤러 사용 여부
        public static bool LIGHT_APPLY_SAVED_PARAM_ON_INIT = true;      // 프로그램 시작 시 저장값을 실제 컨트롤러에 Apply
        public static bool LIGHT_PARAM_MIRROR_CAMERA_INI = true;        // Light.ini 저장 시 Camera.ini에도 같이 저장
        public static bool LIGHT_PARAM_AUTO_SAVE_ON_SET = true;         // 조명 Set / OnOff 동작 시 Light.ini 자동 저장

        public static int LIGHT_CONTROL_COUNT = 2;                      // 조명 컨트롤러 개수
        public static int LIGHT_CONTROL_CHANNEL_PER_CONTROLLER = 4;     // 컨트롤러당 채널 수

        public static int LIGHT_CONTROL_VALUE_MIN = 0;                  // 조명 최소값
        public static int LIGHT_CONTROL_VALUE_MAX = 255;                // 조명 최대값

        public static int LIGHT_CONTROL_RECV_BUFFER_SIZE = 256;         // 수신 버퍼 크기
        public static int LIGHT_CONTROL_PACKET_BUFFER_SIZE = 512;       // 누적 패킷 버퍼 크기

        public static int LIGHT_CONTROL_RECONNECT_INTERVAL_MS = 1000;   // 재접속 최소 간격
        public static int LIGHT_CONTROL_CONNECT_TIMEOUT_MS = 1500;      // Connect Timeout
        public static int LIGHT_CONTROL_RECEIVE_TIMEOUT_MS = 500;       // Receive Timeout
        public static int LIGHT_CONTROL_SEND_TIMEOUT_MS = 1000;         // Send Timeout

        // =================================================================================================
        // Align Camera 별 조명 컨트롤러 / 채널 매핑
        // 설명 :
        // index 0은 미사용
        // Camera No를 그대로 index로 사용
        //
        // Camera 1 : Controller 0, Spot CH1, Ring CH2
        // Camera 2 : Controller 1, Spot CH1, Ring CH2
        // Camera 3 : Controller 0, Spot CH3, Ring CH4
        // Camera 4 : Controller 1, Spot CH3, Ring CH4
        // =================================================================================================
        public static int[] ALIGN_CAM_LIGHT_CONTROLLER_INDEX = new int[] { -1, 0, 1, 0, 1 };
        public static int[] ALIGN_CAM_SPOT_LIGHT_CHANNEL = new int[] { -1, 1, 1, 3, 3 };
        public static int[] ALIGN_CAM_RING_LIGHT_CHANNEL = new int[] { -1, 2, 2, 4, 4 };

        public static string GetLightControlIP(int nControllerNo)
        {
            switch (nControllerNo)
            {
                case 0:
                    return LIGHT_CONTROL_IP_0;

                case 1:
                    return LIGHT_CONTROL_IP_1;

                default:
                    return LIGHT_CONTROL_IP_0;
            }
        }

        public static int GetLightControlPort(int nControllerNo)
        {
            switch (nControllerNo)
            {
                case 0:
                    return LIGHT_CONTROL_PORT_0;

                case 1:
                    return LIGHT_CONTROL_PORT_1;

                default:
                    return LIGHT_CONTROL_PORT_0;
            }
        }

        public static void SetLightControlIP(int nControllerNo, string strIP)
        {
            switch (nControllerNo)
            {
                case 0:
                    LIGHT_CONTROL_IP_0 = strIP;
                    break;

                case 1:
                    LIGHT_CONTROL_IP_1 = strIP;
                    break;
            }
        }

        public static void SetLightControlPort(int nControllerNo, int nPort)
        {
            switch (nControllerNo)
            {
                case 0:
                    LIGHT_CONTROL_PORT_0 = nPort;
                    break;

                case 1:
                    LIGHT_CONTROL_PORT_1 = nPort;
                    break;
            }
        }

        public static bool GetAlignCameraLightMap(int nCamNo, out int nControllerIndex, out int nSpotChannel, out int nRingChannel)
        {
            nControllerIndex = -1;
            nSpotChannel = -1;
            nRingChannel = -1;

            if (nCamNo <= 0) return false;
            if (ALIGN_CAM_LIGHT_CONTROLLER_INDEX == null) return false;
            if (ALIGN_CAM_SPOT_LIGHT_CHANNEL == null) return false;
            if (ALIGN_CAM_RING_LIGHT_CHANNEL == null) return false;

            if (nCamNo >= ALIGN_CAM_LIGHT_CONTROLLER_INDEX.Length) return false;
            if (nCamNo >= ALIGN_CAM_SPOT_LIGHT_CHANNEL.Length) return false;
            if (nCamNo >= ALIGN_CAM_RING_LIGHT_CHANNEL.Length) return false;

            nControllerIndex = ALIGN_CAM_LIGHT_CONTROLLER_INDEX[nCamNo];
            nSpotChannel = ALIGN_CAM_SPOT_LIGHT_CHANNEL[nCamNo];
            nRingChannel = ALIGN_CAM_RING_LIGHT_CHANNEL[nCamNo];

            if (nControllerIndex < 0) return false;
            if (nSpotChannel <= 0) return false;
            if (nRingChannel <= 0) return false;

            return true;
        }

        public static int LimitLightValue(int nValue)
        {
            if (nValue < LIGHT_CONTROL_VALUE_MIN) return LIGHT_CONTROL_VALUE_MIN;
            if (nValue > LIGHT_CONTROL_VALUE_MAX) return LIGHT_CONTROL_VALUE_MAX;

            return nValue;
        }
    }


    public enum INTERFACE_TYPE { ON, OFF, PASS_ON, PASS_OFF }
    public enum M_ID
    {
        RECV_B_PLC_EQ_ALIVE                                     ,
        RECV_B_PLC_EQ_ALARM                                     ,
        RECV_B_PLC_EQ_AUTO                                      ,
        RECV_B_PLC_EQ_SEMI_AUTO                                 ,
        RECV_B_PLC_EQ_PAUSE                                     ,
        RECV_B_PLC_EQ_MAINT                                     ,
        RECV_B_PLC_EQ_AUTO_CYC_STOP                             ,
        RECV_B_PLC_ALN_STG_ALL_BUSY                             ,
        RECV_B_PLC_ALN_STG_X1_BUSY                              ,
        RECV_B_PLC_ALN_STG_X2_BUSY                              ,
        RECV_B_PLC_ALN_STG_Y1_BUSY                              ,
        RECV_B_PLC_ALN_STG_Y2_BUSY                              ,
        RECV_B_PLC_ALN_STG_POS_DONE                             ,
        RECV_B_PLC_ALN_STG_X1_ENABLE                            ,
        RECV_B_PLC_ALN_STG_X2_ENABLE                            ,
        RECV_B_PLC_ALN_STG_Y1_ENABLE                            ,
        RECV_B_PLC_ALN_STG_Y2_ENABLE                            ,
        RECV_B_PLC_ALN_STG_ALL_ENABLE                           ,
        RECV_W_PLC_ALN_STG_X1_POS                               ,
        RECV_W_PLC_ALN_STG_X2_POS                               ,
        RECV_W_PLC_ALN_STG_Y1_POS                               ,
        RECV_W_PLC_ALN_STG_Y2_POS                               ,
        RECV_B_STG_ALL_STOP                                     ,
        RECV_B_STG_MAIN_Y_BUSY                                  ,
        RECV_B_STG_REVIEW_X_BUSY                                ,
        RECV_B_STG_ALN_ABLE                                     ,
        RECV_B_STG_ALN_START                                    ,
        RECV_B_STG_ALN_COMPLETE                                 ,
        RECV_B_STG_ALN_STOP                                     ,
        RECV_B_STG_REVIEW_ABLE                                  ,
        RECV_B_STG_REVIEW_START                                 ,
        RECV_B_STG_REVIEW_COMPLETE                              ,
        RECV_B_STG_REVIEW_STOP                                  ,
        RECV_B_STG_REVIEW_MOVING_X                              ,
        RECV_B_STG_REVIEW_MOVING_Y                              ,
        RECV_B_STG_REVIEW_MOV_COMPLETE_X                        ,
        RECV_B_STG_REVIEW_MOV_COMPLETE_Y                        ,
        RECV_B_STG_REVIEW_SEQ_ALL_COMPLETE                      ,
        RECV_B_STG_REVIEW_START_RECV                            ,
        RECV_B_STG_ORG_ABLE                                     ,
        RECV_W_STG_MAIN_Y_POS                                   ,
        RECV_W_STG_REVIEW_X_POS                                 ,
        SEND_B_VISION_ALIVE_RO                                  ,
        SEND_B_VISION_READY_RO                                  ,
        SEND_B_VISION_ALARM_RO                                  ,
        SEND_B_VISION_CANCEL_RO                                 ,
        SEND_W_VISION_ALARM_NO_RO                               ,
        SEND_W_VISION_ANG_RETRY_CUR_CNT_RO                      ,
        SEND_W_VISION_RETRY_SET_CNT_RO                          ,
        SEND_B_VISION_AUTO_RO                                   ,
        SEND_B_VISION_MANUAL_RO                                 ,
        SEND_B_VISION_AUTO_ALN_ABLE_RO                          ,
        SEND_B_VISION_AUTO_ALN_START_RO                         ,
        SEND_B_VISION_AUTO_ALN_COMPLETE_RO                      ,
        SEND_B_VISION_AUTO_ALN_SPEC_OK_RO                       ,
        SEND_B_VISION_AUTO_ALN_SPEC_NG_RO                       ,
        SEND_W_VISION_AUTO_ALN_TACT_TIME_RO                     ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_X_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_Y_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_SCORE_RO        ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_X_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_Y_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_SCORE_RO       ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_X_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_Y_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_SCORE_RO        ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_X_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_Y_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_SCORE_RO       ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_X_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_Y_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_SCORE_RO        ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_X_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_Y_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_SCORE_RO       ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_X_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_Y_RO            ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_SCORE_RO        ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_X_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_Y_RO           ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_SCORE_RO       ,
        SEND_B_VISION_ALN_STG_MOVE_ALL_REQ_RO                   ,
        SEND_B_VISION_ALN_STG_MOVE_X1_REQ_RO                    ,
        SEND_B_VISION_ALN_STG_MOVE_X2_REQ_RO                    ,
        SEND_B_VISION_ALN_STG_MOVE_Y1_REQ_RO                    ,
        SEND_B_VISION_ALN_STG_MOVE_Y2_REQ_RO                    ,
        SEND_W_VISION_ALN_STG_X1_SET_POS_RO                     ,
        SEND_W_VISION_ALN_STG_X1_SET_SPEED_RO                   ,
        SEND_W_VISION_ALN_STG_X1_SET_ACC_RO                     ,
        SEND_W_VISION_ALN_STG_X2_SET_POS_RO                     ,
        SEND_W_VISION_ALN_STG_X2_SET_SPEED_RO                   ,
        SEND_W_VISION_ALN_STG_X2_SET_ACC_RO                     ,
        SEND_W_VISION_ALN_STG_Y1_SET_POS_RO                     ,
        SEND_W_VISION_ALN_STG_Y1_SET_SPEED_RO                   ,
        SEND_W_VISION_ALN_STG_Y1_SET_ACC_RO                     ,
        SEND_W_VISION_ALN_STG_Y2_SET_POS_RO                     ,
        SEND_W_VISION_ALN_STG_Y2_SET_SPEED_RO                   ,
        SEND_W_VISION_ALN_STG_Y2_SET_ACC_RO                     ,
        SEND_W_VISION_REVIEW_CMD_POS_X_RO                       ,
        SEND_W_VISION_REVIEW_CMD_POS_Y_RO                       ,
        SEND_W_VISION_REVIEW_CMD_SPEED_X_RO                     ,
        SEND_W_VISION_REVIEW_CMD_SPEED_Y_RO                     ,
        SEND_B_VISION_REVIEW_MOVE_COMPLETE_CHK_RO               ,
        SEND_B_VISION_REVIEW_ABLE_RO                            ,
        SEND_B_VISION_REVIEW_START_RO                           ,
        SEND_B_VISION_REVIEW_COMPLETE_RO                        ,
        SEND_B_VISION_REVIEW_SPEC_OK_RO                         ,
        SEND_B_VISION_REVIEW_SPEC_NG_RO                         ,
        SEND_B_VISION_REVIEW_MOVE_START_RO                      ,
        SEND_B_VISION_REVIEW_SEQ_ALL_COMPLETE_RO                ,
        SEND_B_VISION_ALN_STG_ORG_MOVE_COMPLETE_RO              ,
        SEND_W_VISION_REVIEW_AUTO_FOCUS_POS_MNT_RO              ,
        SEND_W_VISION_ALN_CAM_1_LOCAL_IMG_X_RO                  ,
        SEND_W_VISION_ALN_CAM_1_LOCAL_IMG_Y_RO                  ,
        SEND_W_VISION_ALN_CAM_2_LOCAL_IMG_X_RO                  ,
        SEND_W_VISION_ALN_CAM_2_LOCAL_IMG_Y_RO                  ,
        SEND_W_VISION_ALN_CAM_3_LOCAL_IMG_X_RO                  ,
        SEND_W_VISION_ALN_CAM_3_LOCAL_IMG_Y_RO                  ,
        SEND_W_VISION_ALN_CAM_4_LOCAL_IMG_X_RO                  ,
        SEND_W_VISION_ALN_CAM_4_LOCAL_IMG_Y_RO                  ,
        SEND_W_VISION_ALN_FINAL_ERR_X_RO                        ,
        SEND_W_VISION_ALN_FINAL_ERR_Y_RO                        ,
        SEND_W_VISION_ALN_FINAL_ERR_T_RO                        ,
        SEND_B_VISION_ALIVE                                     ,
        SEND_B_VISION_READY                                     ,
        SEND_B_VISION_ALARM                                     ,
        SEND_B_VISION_CANCEL                                    ,
        SEND_W_VISION_ALARM_NO                                  ,
        SEND_W_VISION_ANG_RETRY_CUR_CNT                         ,
        SEND_W_VISION_RETRY_SET_CNT                             ,
        SEND_B_VISION_AUTO                                      ,
        SEND_B_VISION_MANUAL                                    ,
        SEND_B_VISION_AUTO_ALN_ABLE                             ,
        SEND_B_VISION_AUTO_ALN_START                            ,
        SEND_B_VISION_AUTO_ALN_COMPLETE                         ,
        SEND_B_VISION_AUTO_ALN_SPEC_OK                          ,
        SEND_B_VISION_AUTO_ALN_SPEC_NG                          ,
        SEND_W_VISION_AUTO_ALN_TACT_TIME                        ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_X               ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_Y               ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_SCORE           ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_X              ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_Y              ,
        SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_SCORE          ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_X               ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_Y               ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_SCORE           ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_X              ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_Y              ,
        SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_SCORE          ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_X               ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_Y               ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_SCORE           ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_X              ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_Y              ,
        SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_SCORE          ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_X               ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_Y               ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_SCORE           ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_X              ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_Y              ,
        SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_SCORE          ,
        SEND_B_VISION_ALN_STG_MOVE_ALL_REQ                      ,
        SEND_B_VISION_ALN_STG_MOVE_X1_REQ                       ,
        SEND_B_VISION_ALN_STG_MOVE_X2_REQ                       ,
        SEND_B_VISION_ALN_STG_MOVE_Y1_REQ                       ,
        SEND_B_VISION_ALN_STG_MOVE_Y2_REQ                       ,
        SEND_W_VISION_ALN_STG_X1_SET_POS                        ,
        SEND_W_VISION_ALN_STG_X1_SET_SPEED                      ,
        SEND_W_VISION_ALN_STG_X1_SET_ACC                        ,
        SEND_W_VISION_ALN_STG_X2_SET_POS                        ,
        SEND_W_VISION_ALN_STG_X2_SET_SPEED                      ,
        SEND_W_VISION_ALN_STG_X2_SET_ACC                        ,
        SEND_W_VISION_ALN_STG_Y1_SET_POS                        ,
        SEND_W_VISION_ALN_STG_Y1_SET_SPEED                      ,
        SEND_W_VISION_ALN_STG_Y1_SET_ACC                        ,
        SEND_W_VISION_ALN_STG_Y2_SET_POS                        ,
        SEND_W_VISION_ALN_STG_Y2_SET_SPEED                      ,
        SEND_W_VISION_ALN_STG_Y2_SET_ACC                        ,
        SEND_W_VISION_REVIEW_CMD_POS_X                          ,
        SEND_W_VISION_REVIEW_CMD_POS_Y                          ,
        SEND_W_VISION_REVIEW_CMD_SPEED_X                        ,
        SEND_W_VISION_REVIEW_CMD_SPEED_Y                        ,
        SEND_B_VISION_REVIEW_MOVE_COMPLETE_CHK                  ,
        SEND_B_VISION_REVIEW_ABLE                               ,
        SEND_B_VISION_REVIEW_START                              ,
        SEND_B_VISION_REVIEW_COMPLETE                           ,
        SEND_B_VISION_REVIEW_SPEC_OK                            ,
        SEND_B_VISION_REVIEW_SPEC_NG                            ,
        SEND_B_VISION_REVIEW_MOVE_START                         ,
        SEND_B_VISION_REVIEW_SEQ_ALL_COMPLETE                   ,
        SEND_B_VISION_ALN_STG_ORG_MOVE_COMPLETE                 ,
        SEND_W_VISION_REVIEW_AUTO_FOCUS_POS_MNT                 ,
        SEND_W_VISION_ALN_CAM_1_LOCAL_IMG_X                     ,
        SEND_W_VISION_ALN_CAM_1_LOCAL_IMG_Y                     ,
        SEND_W_VISION_ALN_CAM_2_LOCAL_IMG_X                     ,
        SEND_W_VISION_ALN_CAM_2_LOCAL_IMG_Y                     ,
        SEND_W_VISION_ALN_CAM_3_LOCAL_IMG_X                     ,
        SEND_W_VISION_ALN_CAM_3_LOCAL_IMG_Y                     ,
        SEND_W_VISION_ALN_CAM_4_LOCAL_IMG_X                     ,
        SEND_W_VISION_ALN_CAM_4_LOCAL_IMG_Y                     ,
        SEND_W_VISION_ALN_FINAL_ERR_X                           ,
        SEND_W_VISION_ALN_FINAL_ERR_Y                           ,
        SEND_W_VISION_ALN_FINAL_ERR_T

























    }
}
