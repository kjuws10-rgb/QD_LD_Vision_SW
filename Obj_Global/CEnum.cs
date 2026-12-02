using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obj_Global
{
    public class CEnum
    {
        public enum eMENU { VISION = 0, REVIEW, MOTION, IO, SETTING, UVWTSTAGE, REPEAT }
        public enum eALIGNMODELTYPE { GLASS = 0, FOV, NONE }
        public enum eMATCHTYPE { GRAY = 0, SHAPE, NONE }
        public enum eMODELCREATETYPE { ROI = 0, DRAW }
        public enum eBACKGROUND { BLACK = 0, WHITE }
        public enum eALIGNMARKTYPE { ALIGNMARK = 0, TARGET }
        public enum eCAMMODE { ALIGN = 0, REVIEW }
        public enum eCAMCTRL { NONE = 0, LIVE, READY, STOP, SNAP, GRAB, TEACHING }
        // 이미지 프로세싱 : 얼라인방법에 따라 티칭(카메라 개수, 카메라당 찾아야할 마크개수 및 종류, 타겟정보, 이미지정보, 얼라인방법)
        public enum eALIGNMETHOD { CENTER = 0, SHIFT, POINT_4 }
        public enum ePROCCTRL
        {
            READY                   = 0 ,
            AUTO_NORMAL_ALIGN           ,   // 일반 2점 얼라인
            AUTO_CREATE_MODEL           ,   // Mask교체시 자동 모델등록
            AUTO_FIRST_JUDGE            ,
            AUTO_STAGE_MOVE             ,   // PLC터치에서 진행
            AUTO_REVIEW                 ,   // PLC터치에서 진행
            MANUAL_CALIBRATION          ,    // PC에서 진행
            MANUAL_STAGE_XYT_MOVE       ,
            MANUAL_STAGE_ORIGIN_MOVE    ,
            MANUAL_STAGE_ALN_MOVE       ,
            PLC_ALARM_RESET
        }

        public enum eSTAGETYPE { XYT = 0, UVW }
        public enum eDUMDATASET { NONE = 0, X_P, X_M, Y_P, Y_M }
        public enum eDUMCALTYPE { NONE = 0, CW_Y_P, CW_Y_M, CW_X_P, CW_X_M, CCW_Y_P, CCW_Y_M, CCW_X_P, CCW_X_M }
        public enum eALNCTRL { READY = 0, MEASURE, CALCULRATION, ALARM }
        public enum eALNTEACHTYPE { NORMAL_ALN = 0, CALIBRATION, NONE }
        public enum eLIGHT { READ = 0, WRITE, EXIT }
        public enum eREVIEW { DATAUPDATE = 0, ATF_ON, ATF_OFF, LLC_OPERATION, MOTOR_Z_OPERATION, LED_CONTROL, LASER_ON, MAKE_0, SENSOR_RST, EXIT }
        public enum eREVIEWINSPTYPE { AUTO_REVIEW, SEMI_AUTO, MARK_FIND, DOE_SPOT, DOE_MARK_SPOT, LINE_MEASURE, MARK_TO_POINT, NONE }
        public enum eREVIEWTEACHTYPE { AUTO_REVIEW, MARK_FIND, DOE_SPOT, DOE_MARK_SPOT }        // Teaching 작업시 해당 타입에 따라 계측방법 변환
        public enum eLLCOPER { LENS_CHANGE = 0, ABS_MOVE, HOME, RESET_LLC, STOP }
        public enum eLENSTYPE { X2 = 0, X10, X20 }
        public enum eMOTORZOPER { ABS_MOVE = 0, JOG_MOVE_PLUS, JOG_MOVE_MINUS, HOME, POS_CLEAR, STOP }
        public enum eJUDGE { NG = 0, OK }
        public enum eEQSTATUS { MANUAL = 0, AUTO }
        public enum eALIGNRESULT { MIN = 0, ABS, XY, THETA }
        
        public enum eMANUALMODE { NONE = 0, ONLY_XYT_MOVE, ALIGN_MOVE, ORIGIN_MOVE }
        public enum M_InOut { In = 0, Out }
        public enum M_Type { Bit = 0, Word }
        public enum DATATYPE { DOUBLE = 0, INT, SHORT, STRING, BIT }

        // [AlarmList] 추가
        public enum M_AlarmType { WARING = 0, ABOART }

        public enum eCommandType
        {
            Read,
            Write
        }

		public enum eREVIEWFLOWSTEP { WAIT = 0, ATF, IMG_PROC, INSPECTION, REVIEW_COMP }
        public enum eSOCKETBODYTYPE
        {
            NONE = 0,
            SDC_SEND_INFO,
            SDC_START_REQ,
            SDC_SEND_RESULT,
            SDC_COMPLETE,
            SDC_FIND_REQ,
            SDC_STAGE_MOVE,
            PH_MARK_FIND,
            PH_DOE_SPOT_FIND,
            PH_DOE_SPOT_MARK_FIND
        }
        public enum eMOUSELEFTBUTTONSTATE { UP = 0, DOWN, DRAG }
        public enum eMOUSERIGHTBUTTONSTATE { UP = 0, DOWN, DRAG }



        //[Alarm List] 추가 
        public enum eALARMNUM
        {
            NO_ALARM = 0,
            MASK_ALIGN_RETRY_ERR,
            NORMAL_ALIGN_RETRY_ERR,
            CAM_ERR,
            LIGHT_ERR,
            STAGE_MOVE_ERR,
            MARK_TEACH_ERR,
            GLASS_DIRECTION_ERR,
            CONTACT_RETRY_ERR       = 1001,
            CAMERA_CONNECT_FAIL     = 1002,
            INTERFACE_TIMEOUT       = 1003,
            STAGE_MOVE_LIMIT_ERR    = 1004,
            PLC_ALARM               = 1005,



            MAX_ALARM_LIST          = 50000

        }





    }
}
