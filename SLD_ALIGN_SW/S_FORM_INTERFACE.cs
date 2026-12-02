using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Obj_Global;

namespace SLD_ALIGN_SW
{
    public partial class S_FORM_INTERFACE : Form
    {
        public MainControl pMain;

        private List<CStruct.MInfo> MelReadTableData = new List<CStruct.MInfo>();
        private List<CStruct.MInfo> MelWriteTableData = new List<CStruct.MInfo>();
        private BindingSource MelReadTableBindingSource = new BindingSource();
        private BindingSource MelWriteTableBindingSource = new BindingSource();

        public S_FORM_INTERFACE(MainControl mc)
        {
            InitializeComponent();
            pMain = mc;
            Initialize();
        }

        private void Initialize()
        {
            // Melsec데이터 테이블 작업을 위한 변수 선언
            for (int i = 0; i < CVar.MelsecVariable.TOTAL_IN_COUNT- CVar.MelsecVariable.TOTAL_OUT_COUNT; i++)
                MelReadTableData.Add(pMain.cMelec.GetIOInfo(i));
            int offsetReadOnly = CVar.MelsecVariable.TOTAL_IN_COUNT - CVar.MelsecVariable.TOTAL_OUT_COUNT;
            for (int i = 0; i < CVar.MelsecVariable.TOTAL_OUT_COUNT; i++)
                MelWriteTableData.Add(pMain.cMelec.GetIOInfo(offsetReadOnly + i));

            MelReadTableBindingSource.DataSource = MelReadTableData;
            this.dgvRecv.DataSource = MelReadTableBindingSource;
            MelWriteTableBindingSource.DataSource = MelWriteTableData;
            this.dgvSend.DataSource = MelWriteTableBindingSource;


            for (int i = 0; i < dgvRecv.Rows.Count; i++)
            {
                // Recv
                this.dgvRecv.Rows[i].Cells[0].Value = MelReadTableData[i].No;
                this.dgvRecv.Rows[i].Cells[1].Value = MelReadTableData[i].IOName;
                this.dgvRecv.Rows[i].Cells[2].Value = MelReadTableData[i].Type;
                this.dgvRecv.Rows[i].Cells[3].Value = MelReadTableData[i].Address;
            }

            for (int i = 0; i < dgvSend.Rows.Count; i++)
            {
                // Send
                this.dgvSend.Rows[i].Cells[0].Value = MelWriteTableData[i].No;
                this.dgvSend.Rows[i].Cells[1].Value = MelWriteTableData[i].IOName;
                this.dgvSend.Rows[i].Cells[2].Value = MelWriteTableData[i].Type;
                this.dgvSend.Rows[i].Cells[3].Value = MelWriteTableData[i].Address;
            }
        }

        private void PlcDataUpdate()
        {
            try
            {
                //// dgv 데이터 업데이트
                for (int i = 0; i < dgvRecv.Rows.Count; i++)
                {
                    // Recv
                    this.dgvRecv.Rows[i].Cells[0].Value = MelReadTableData[i].No;
                    this.dgvRecv.Rows[i].Cells[1].Value = MelReadTableData[i].IOName;
                    this.dgvRecv.Rows[i].Cells[2].Value = MelReadTableData[i].Type;
                    this.dgvRecv.Rows[i].Cells[3].Value = MelReadTableData[i].Address;
                }

                for (int i = 0; i < dgvSend.Rows.Count; i++)
                {
                    // Send
                    this.dgvSend.Rows[i].Cells[0].Value = MelWriteTableData[i].No;
                    this.dgvSend.Rows[i].Cells[1].Value = MelWriteTableData[i].IOName;
                    this.dgvSend.Rows[i].Cells[2].Value = MelWriteTableData[i].Type;
                    this.dgvSend.Rows[i].Cells[3].Value = MelWriteTableData[i].Address;
                }

                // Plc Update
                int iIndex = 0;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALIVE                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_ALARM                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_AUTO                                 , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_SEMI_AUTO                            , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_PAUSE                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_MAINT                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_EQ_AUTO_CYC_STOP                        , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_ALL_BUSY                        , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_X1_BUSY                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_X2_BUSY                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_Y1_BUSY                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_Y2_BUSY                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_POS_DONE                        , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_X1_ENABLE                       , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_X2_ENABLE                       , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_Y1_ENABLE                       , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_Y2_ENABLE                       , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_PLC_ALN_STG_ALL_ENABLE                      , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X1_POS                          , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_X2_POS                          , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y1_POS                          , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_W_PLC_ALN_STG_Y2_POS                          , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_ALL_STOP                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_MAIN_Y_BUSY                             , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_X_BUSY                           , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_ALN_ABLE                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_ALN_START                               , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_ALN_COMPLETE                            , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_ALN_STOP                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_ABLE                             , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_START                            , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_COMPLETE                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_STOP                             , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_MOVING_X                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_MOVING_Y                         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_MOV_COMPLETE_X                   , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_MOV_COMPLETE_Y                   , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_SEQ_ALL_COMPLETE                 , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_REVIEW_START_RECV                       , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_B_STG_ORG_ABLE                                , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_W_STG_MAIN_Y_POS                              , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvRecv.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.RECV_W_STG_REVIEW_X_POS                            , CEnum.DATATYPE.DOUBLE, 4); iIndex++;

                // Send                                     
                iIndex = 0;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALIVE_RO                             , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_READY_RO                             , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALARM_RO                             , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_CANCEL_RO                            , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALARM_NO_RO                          , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ANG_RETRY_CUR_CNT_RO                 , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_RETRY_SET_CNT_RO                     , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_AUTO_RO                              , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_MANUAL_RO                            , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_AUTO_ALN_ABLE_RO                     , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_AUTO_ALN_START_RO                    , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_AUTO_ALN_COMPLETE_RO                 , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_OK_RO                  , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_AUTO_ALN_SPEC_NG_RO                  , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_TACT_TIME_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_Y_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_X_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_1_GLS_RESULT_SCORE_RO   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_X_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_Y_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_1_GOAL_RESULT_SCORE_RO  , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_X_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_Y_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_2_GLS_RESULT_SCORE_RO   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_X_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_Y_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_2_GOAL_RESULT_SCORE_RO  , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_X_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_Y_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_3_GLS_RESULT_SCORE_RO   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_X_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_Y_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_3_GOAL_RESULT_SCORE_RO  , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_X_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_Y_RO       , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_4_GLS_RESULT_SCORE_RO   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_X_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_Y_RO      , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_AUTO_ALN_CAM_4_GOAL_RESULT_SCORE_RO  , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_ALL_REQ_RO              , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_X1_REQ_RO               , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_X2_REQ_RO               , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_Y1_REQ_RO               , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALN_STG_MOVE_Y2_REQ_RO               , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_POS_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_SPEED_RO              , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_X1_SET_ACC_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_POS_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_SPEED_RO              , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_X2_SET_ACC_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_POS_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_SPEED_RO              , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_Y1_SET_ACC_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_POS_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_SPEED_RO              , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_STG_Y2_SET_ACC_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_REVIEW_CMD_POS_X_RO                  , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_REVIEW_CMD_POS_Y_RO                  , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_REVIEW_CMD_SPEED_X_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_REVIEW_CMD_SPEED_Y_RO                , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_MOVE_COMPLETE_CHK_RO          , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_ABLE_RO                       , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_START_RO                      , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_COMPLETE_RO                   , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_SPEC_OK_RO                    , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_SPEC_NG_RO                    , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_MOVE_START_RO                 , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_REVIEW_SEQ_ALL_COMPLETE_RO           , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_B_VISION_ALN_STG_ORG_MOVE_COMPLETE_RO         , CEnum.DATATYPE.INT, 0); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_REVIEW_AUTO_FOCUS_POS_MNT_RO         , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_1_LOCAL_IMG_X_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_1_LOCAL_IMG_Y_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_2_LOCAL_IMG_X_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_2_LOCAL_IMG_Y_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_3_LOCAL_IMG_X_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_3_LOCAL_IMG_Y_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_4_LOCAL_IMG_X_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_CAM_4_LOCAL_IMG_Y_RO             , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_X_RO                   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_Y_RO                   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;
                dgvSend.Rows[iIndex].Cells[4].Value = pMain.cMelec.GetData(M_ID.SEND_W_VISION_ALN_FINAL_ERR_T_RO                   , CEnum.DATATYPE.DOUBLE, 4); iIndex++;

            }
            catch { }
        }

        private string ByteToAscii(byte data)
        {
            if (data == 0)
                return "";

            StringBuilder sBuffer = new StringBuilder();
            sBuffer.Append((char)data);
            return sBuffer.ToString();
        }

        // 1Word 16bit 숫자형
        private string ByteToInteger16(byte data1, byte data2)
        {
            string res;
            byte[] byData = { data1, data2 };
            res = BitConverter.ToInt16(byData, 0).ToString("f0");
            return res;
        }

        // 2Word 32bit 숫자형
        private int ByteToInteger32(byte[] data)
        {
            int res;
            res = BitConverter.ToInt32(data, 0);
            //byte[] byData1 = new byte[2] { data[0], data[1] };
            //byte[] byData2 = new byte[2] { data[2], data[3] };
            //res = ((int)BitConverter.ToInt16(byData2, 0)) * (256 * 256) + (BitConverter.ToInt16(byData1, 0));
            return res;
        }

        // 2Word 32bit 숫자형 Single
        private string ByteToSingle(byte[] data)
        {
            string res;
            byte[] byData = { data[0], data[1], data[2], data[3] };
            res = BitConverter.ToSingle(byData, 0).ToString("f4");
            return res;
        }

        private int GETBIT(short data, int index)
        {
            int res = (data & (1 << index)) >> index;
            return res;
        }

        private int HexToInt(string data)
        {
            int res = int.Parse(data, System.Globalization.NumberStyles.HexNumber);
            return res;
        }

        private string IntToHex(int data)
        {
            return data.ToString("X");
        }

        private void timerDataUpdate_Tick(object sender, EventArgs e)
        {
            //해당화면 활성화 되었을때만 돌도록
            PlcDataUpdate();
        }

        private void dgvSend_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Modifiers == Keys.Control)    // Ctrl 키 조합
            //{
            //    switch (e.KeyCode)
            //    {
            //        case Keys.D1:  // 숫자 1키
            //            pMain.fPlcIoTest.Show();
            //            break;
            //    }
            //}
        }
        












    }
}
