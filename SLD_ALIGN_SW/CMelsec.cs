using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using Obj_Thread;
using Obj_Global;

namespace SLD_ALIGN_SW
{
    public class CMelsec : CtrlThread
    {
        [DllImport("MdFunc32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern short mdOpen(int Chan, int Mode, ref int Path);

        [DllImport("MdFunc32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern short mdClose(int PathAs);

        [DllImport("MdFunc32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern short mdSendEx(int Path, int nNetNo, int Stno, int Devtyp, int devno, ref int size, short[] buf);

        [DllImport("MdFunc32.dll", CallingConvention = CallingConvention.StdCall)]
        private static extern short mdReceiveEx(int Path, int nNetNo, int Stno, int Devtyp, int devno, ref int size, short[] buf);


        private enum eDevType
        {
            eBit = 23,
            eWord = 24
        }

        //private short nChNo = 151;
        //private int nNetWorkNo = 101;
        //private short nMode = 255;
        //private short nDevType = 0;
        //private int nStationNo = 1;


        // 자기자신의 장치로만 진행할 경우
        //private short nChNo = 151;
        //private int nNetWorkNo = 0;
        //private short nMode = 255;       // Loop to Loop일 경우 -1로 설정
        //private short nDevType = 0;
        //private int nStationNo = 255;

        private const int BIT = 8;
        private const int WORD = 16;
        private object objLock = new object();

        private int nRtn = 0;
        private int lpath = 0;
        private List<CStruct.MInfo> mMelData = new List<CStruct.MInfo>();
        private CStruct.MInfo MelUpdateData = new CStruct.MInfo();
        private bool bMelsecWriteEventFlag = false;
        //private bool blnThreadStatus = true;
        public MainControl pMain;
        public List<CStruct.MInfo> MelData { get { return mMelData; } set { mMelData = value; } }

        public CMelsec(MainControl mc)
        {
            CVar.PathVariable.MELSEC_INI = Application.StartupPath + "\\Melsec.csv";
            pMain = mc;
            Initialize();
        }

        private bool IsSimulationMode()
        {
            return pMain != null && pMain.fMain != null &&
                pMain.fMain.fInitSetting != null && pMain.fMain.fInitSetting.SimMode;
        }

        private void Initialize()
        {
            // Melsec관련 파라미터를 먼저 읽고 정의한 후 통신연결해야함
            ReadParam();
            MelsecOpen();
            this.Start(CVar.MELSEC_THREAD_TIMER, "Melsec Display Scanning");
        }
        public void DeInitialize()
        {
            MelsecClose();
            this.Stop();
        }
        private void ReadParam()
        {
            using (var sr = new StreamReader(CVar.PathVariable.MELSEC_INI))
            {
                CStruct.MInfo mdata = new CStruct.MInfo();
                string[] data;
                string line;

                // Index이름 읽기
                line = sr.ReadLine();
                // Melsec System정보 읽기
                line = sr.ReadLine();
                data = line.Split(',');
                CVar.MelsecVariable.DEV_CH_NO = short.Parse(data[0]);
                CVar.MelsecVariable.NETWORK_NO = int.Parse(data[1]);
                CVar.MelsecVariable.MODE = short.Parse(data[2]);
                CVar.MelsecVariable.DEV_TYPE = short.Parse(data[3]);
                CVar.MelsecVariable.STATION_NO = int.Parse(data[4]);

                line = sr.ReadLine();
                line = sr.ReadLine();
                line = sr.ReadLine();
                data = line.Split(',');
                CVar.MelsecVariable.START_IN_BIT = int.Parse(data[0], System.Globalization.NumberStyles.HexNumber);
                CVar.MelsecVariable.START_IN_WORD = int.Parse(data[1], System.Globalization.NumberStyles.HexNumber);
                CVar.MelsecVariable.START_OUT_BIT = int.Parse(data[2], System.Globalization.NumberStyles.HexNumber);
                CVar.MelsecVariable.START_OUT_WORD = int.Parse(data[3], System.Globalization.NumberStyles.HexNumber);

                line = sr.ReadLine();
                line = sr.ReadLine();
                line = sr.ReadLine();
                data = line.Split(',');
                CVar.MelsecVariable.READ_BIT_SIZE = int.Parse(data[0]);
                CVar.MelsecVariable.READ_WORD_SIZE = int.Parse(data[1]);
                CVar.MelsecVariable.WRITE_BIT_SIZE = int.Parse(data[2]);
                CVar.MelsecVariable.WRITE_WORD_SIZE = int.Parse(data[3]);
                CVar.MelsecVariable.TOTAL_IN_COUNT = int.Parse(data[4]);
                CVar.MelsecVariable.TOTAL_OUT_COUNT = int.Parse(data[5]);

                // 선언된 사이즈 만큼 Read, Write할 변수값에 배열 선언
                CVar.MelsecVariable.mReadBitData = new short[CVar.MelsecVariable.READ_BIT_SIZE];
                CVar.MelsecVariable.mReadWordData = new short[CVar.MelsecVariable.READ_WORD_SIZE];
                CVar.MelsecVariable.mWriteBitData = new short[CVar.MelsecVariable.WRITE_BIT_SIZE];
                CVar.MelsecVariable.mWriteWordData = new short[CVar.MelsecVariable.WRITE_WORD_SIZE];

                line = sr.ReadLine();
                line = sr.ReadLine();

                // 스트림의 끝까지 읽기
                while (!sr.EndOfStream)
                {
                    // 한 줄씩 읽어온다. 
                    line = sr.ReadLine();
                    
                    // 쉼표( , )를 기준으로 데이터를 분리한다. 
                    data = line.Split(',');

                    mdata.No = int.Parse(data[0]);
                    if (mdata.No != mMelData.Count)
                        throw new InvalidDataException("Melsec.csv의 I/O 번호가 연속되지 않습니다. " + mdata.No);
                    mdata.IOName = data[1];
                    if (data[2] == "I")
                        mdata.InOut = CEnum.M_InOut.In;
                    else
                        mdata.InOut = CEnum.M_InOut.Out;
                    if (data[3] == "B")
                        mdata.Type = CEnum.M_Type.Bit;
                    else
                        mdata.Type = CEnum.M_Type.Word;
                    mdata.Address = data[4];
                    mdata.Index = int.Parse(data[5]);
                    mdata.Size = short.Parse(data[6]);
                    mdata.SubIndex1 = short.Parse(data[7]);
                    mdata.SubIndex2 = short.Parse(data[8]);
                    mMelData.Add(mdata);
                }
            }

            if (mMelData.Count < Enum.GetValues(typeof(M_ID)).Length)
                throw new InvalidDataException("Melsec.csv에 필요한 I/O 항목이 누락되었습니다.");
        }

        public override void Run()
        {
            lock(CVar.MelsecVariable.mobjLock)
            {
                // 읽고 쓰기 진행
                //if (bMelsecWriteEventFlag)
                //{
                //    bMelsecWriteEventFlag = false;
                //    BitMelsecWrite();
                //    WordMelsecWrite();
                //}
                //else

                if (bMelsecWriteEventFlag)
                    return;

                BitMelsecRead();
                WordMelsecRead();

                // 사용할 Melsec주소들에 대한 정리
                for (int i = 0; i < mMelData.Count; i++)
                {
                    MelsecDataProcess(
                        mMelData[i].No,
                        mMelData[i].InOut,
                        mMelData[i].Type,
                        mMelData[i].Address,
                        mMelData[i].IOName,
                        mMelData[i].Index,
                        mMelData[i].Size,
                        mMelData[i].SubIndex1,
                        mMelData[i].SubIndex2
                        );
                }
            }
            
        }

        //public void DoWrtieEvent()
        //{
        //    lock (CVar.MelsecVariable.mobjLock)
        //    {
        //        // 해당 Flag를 활성화시켜 Run함수에서 Write이벤트를 동작시킴
        //        bMelsecWriteEventFlag = true;
        //    }
        //}
        // 외부에서 값을 업데이트하면 진행가능
        public void SetData(M_ID id, string value)
        {
            switch (pMain.cMelec.MelData[(int)id].Type)
            {
                case CEnum.M_Type.Bit:
                    pMain.cMelec.WrtieParamSet(pMain.cMelec.MelData[(int)id], value);
                    break;

                case CEnum.M_Type.Word:
                    //pMain.cMelec.WrtieParamSet(pMain.cMelec.MelData[(int)id], (double.Parse(value) * CVar.MELSEC_DATA_RESOLUTION).ToString());
                    pMain.cMelec.WrtieParamSet(pMain.cMelec.MelData[(int)id], (double.Parse(value)).ToString());
                    break;
            }
            
        }
        public object GetData(M_ID id, CEnum.DATATYPE type, int digit)
        {
            object data = new object();
            string digitsize = "f" + digit.ToString();
            switch (type)
            {
                case CEnum.DATATYPE.DOUBLE:
                     data = double.Parse((double.Parse(pMain.cMelec.MelData[(int)id].Value.ToString()) / CVar.MELSEC_DATA_RESOLUTION).ToString(digitsize));
                    break;

                case CEnum.DATATYPE.INT:
                    //data = int.Parse((int.Parse(pMain.cMelec.MelData[(int)id].Value.ToString()) / CVar.MELSEC_DATA_RESOLUTION).ToString(digitsize));
                    data = int.Parse((int.Parse(pMain.cMelec.MelData[(int)id].Value.ToString())).ToString(digitsize));
                    break;

                case CEnum.DATATYPE.SHORT:
                    data = short.Parse((short.Parse(pMain.cMelec.MelData[(int)id].Value.ToString()) / CVar.MELSEC_DATA_RESOLUTION).ToString(digitsize));
                    break;

                case CEnum.DATATYPE.STRING:
                    data = pMain.cMelec.MelData[(int)id].Value;
                    break;

                case CEnum.DATATYPE.BIT:
                    data = pMain.cMelec.MelData[(int)id].Value;
                    break;
            }
            return data;
        }
        public CStruct.MInfo GetIOInfo(int id)
        {
            CStruct.MInfo res = new CStruct.MInfo();
            res.No = pMain.cMelec.MelData[id].No;
            res.Type = pMain.cMelec.MelData[id].Type;
            res.Index = pMain.cMelec.MelData[id].Index;
            res.InOut = pMain.cMelec.MelData[id].InOut;
            res.Address = pMain.cMelec.MelData[id].Address;
            res.IOName = pMain.cMelec.MelData[id].IOName;
            res.Size = pMain.cMelec.MelData[id].Size;
            res.SubIndex1 = pMain.cMelec.MelData[id].SubIndex1;
            res.SubIndex2 = pMain.cMelec.MelData[id].SubIndex2;
            return res;
        }
        public void WrtieParamSet(CStruct.MInfo io, string value)
        {
            bMelsecWriteEventFlag = true;
            try
            {
                // type(Bit / Word)에 따라 Merge작업을 나눠서 처리
                switch (io.Type)
                {
                    case CEnum.M_Type.Bit:
                        switch (value)
                        {
                            case "0":
                                CVar.MelsecVariable.mWriteBitData[io.Index] = SUBSETBIT(CVar.MelsecVariable.mReadBitData[io.SubIndex2], io.SubIndex1);
                                // 업데이트된 값을 다시 읽기 값에 저장해줌
                                CVar.MelsecVariable.mReadBitData[io.SubIndex2] = CVar.MelsecVariable.mWriteBitData[io.Index];
                                break;
                            case "1":
                                CVar.MelsecVariable.mWriteBitData[io.Index] = ADDSETBIT(CVar.MelsecVariable.mReadBitData[io.SubIndex2], io.SubIndex1);
                                // 업데이트된 값을 다시 읽기 값에 저장해줌
                                CVar.MelsecVariable.mReadBitData[io.SubIndex2] = CVar.MelsecVariable.mWriteBitData[io.Index];
                                break;
                        }
                        break;

                    case CEnum.M_Type.Word:
                        switch (io.Size)
                        {
                            case 1:
                                CVar.MelsecVariable.mWriteWordData[io.Index] = WordToData1(Int16.Parse(value));
                                break;

                            case 2:
                                short[] val = WordToData2(Int32.Parse(value));
                                CVar.MelsecVariable.mWriteWordData[io.Index] = val[0];
                                CVar.MelsecVariable.mWriteWordData[io.Index + 1] = val[1];
                                break;
                        }
                        List<short> wordData = new List<short>();
                        break;
                }

                // 해당 Flag를 활성화시켜 Run함수에서 Write이벤트를 동작시킴
                switch (io.Type)
                {
                    case CEnum.M_Type.Bit:
                        BitMelsecWrite();
                        System.Threading.Thread.Sleep(30);
                        break;

                    case CEnum.M_Type.Word:
                        WordMelsecWrite();
                        System.Threading.Thread.Sleep(30);
                        break;
                }
                bMelsecWriteEventFlag = false;
            }
            catch
            { }
        }
        //Open
        private void MelsecOpen()
        {
            if (IsSimulationMode())
            {
                CVar.MelsecVariable.mblnPlcCommStatus = false;
                return;
            }

            try
            {
                nRtn = mdOpen(CVar.MelsecVariable.DEV_CH_NO, CVar.MelsecVariable.MODE, ref lpath);
                if (nRtn == 0)
                    CVar.MelsecVariable.mblnPlcCommStatus = true;
                else
                    CVar.MelsecVariable.mblnPlcCommStatus = false;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is BadImageFormatException ||
                                       ex is EntryPointNotFoundException)
            {
                throw new InvalidOperationException("MELSEC x64 드라이버(MdFunc32.dll)를 확인하세요. " + ex.Message, ex);
            }
        }

        //Close
        private void MelsecClose()
        {
            if (IsSimulationMode() || !CVar.MelsecVariable.mblnPlcCommStatus) return;
            nRtn = mdClose(lpath);
        }


        //Bit Read
        private void BitMelsecRead()
        {
            if (IsSimulationMode() || !CVar.MelsecVariable.mblnPlcCommStatus) return;

            lock (CVar.MelsecVariable.mobjLock)
                nRtn = mdReceiveEx(lpath, CVar.MelsecVariable.NETWORK_NO, CVar.MelsecVariable.STATION_NO, (int)eDevType.eBit, 0, ref CVar.MelsecVariable.READ_BIT_SIZE, CVar.MelsecVariable.mReadBitData);
        }

        //Word Read
        private void WordMelsecRead()
        {
            if (IsSimulationMode() || !CVar.MelsecVariable.mblnPlcCommStatus) return;

            lock (CVar.MelsecVariable.mobjLock)
                nRtn = mdReceiveEx(lpath, CVar.MelsecVariable.NETWORK_NO, CVar.MelsecVariable.STATION_NO, (int)eDevType.eWord, 0, ref CVar.MelsecVariable.READ_WORD_SIZE, CVar.MelsecVariable.mReadWordData);
        }

        //Bit Write
        private void BitMelsecWrite()
        {
            if (IsSimulationMode() || !CVar.MelsecVariable.mblnPlcCommStatus) return;

            lock (CVar.MelsecVariable.mobjLock)
                nRtn = mdSendEx(lpath, CVar.MelsecVariable.NETWORK_NO, CVar.MelsecVariable.STATION_NO, (int)eDevType.eBit, CVar.MelsecVariable.START_OUT_BIT, ref CVar.MelsecVariable.WRITE_BIT_SIZE, CVar.MelsecVariable.mWriteBitData);
        }

        //Word Write
        private void WordMelsecWrite()
        {
            if (IsSimulationMode() || !CVar.MelsecVariable.mblnPlcCommStatus) return;

            lock (CVar.MelsecVariable.mobjLock)
                nRtn = mdSendEx(lpath, CVar.MelsecVariable.NETWORK_NO, CVar.MelsecVariable.STATION_NO, (int)eDevType.eWord, CVar.MelsecVariable.START_OUT_WORD, ref CVar.MelsecVariable.WRITE_WORD_SIZE, CVar.MelsecVariable.mWriteWordData);
        }

        // mMelData[x][0] : Read / Write
        // mMelData[x][1] : Type Bit / Word
        // mMelData[x][2] : Name 각각의 주소이름 ex B101 W200
        // mMelData[x][3] : Index 해당영역의 주소가 속한 데이터 위치 ex B5 이면 0   B8 이면 1
        // mMelData[x][4] : Size
        // mMelData[x][5] : Bit안에서 해당값이 위치한 Index  ex B5 이면 6   B3 이면 4
        private object MelsecDataProcess(int no, CEnum.M_InOut io, CEnum.M_Type type, string address, string ioname, int index, short size, short subindex1, short subindex2)
        {
            object res = 0;
            // Read / Write
            switch (type)
            {
                case CEnum.M_Type.Bit:
                    switch(io)
                    {
                        case CEnum.M_InOut.In:
                            res = GETBIT(CVar.MelsecVariable.mReadBitData[index], subindex1);  break;
                        case CEnum.M_InOut.Out:
                            res = GETBIT(CVar.MelsecVariable.mReadBitData[subindex2], subindex1);  break;
                    }
                    
                    MelUpdateData.No = no;
                    MelUpdateData.InOut = io;
                    MelUpdateData.Type = type;
                    MelUpdateData.Address = address;
                    MelUpdateData.IOName = ioname;
                    MelUpdateData.Index = index;
                    MelUpdateData.Size = size;
                    MelUpdateData.SubIndex1 = subindex1;
                    MelUpdateData.SubIndex2 = subindex2;
                    MelUpdateData.Value = res;
                    mMelData[no] = MelUpdateData;
                    break;

                case CEnum.M_Type.Word:
                    if (size == 2)
                    {
                        // 2Word일 경우
                        res = IntTo2Word(CVar.MelsecVariable.mReadWordData[index], CVar.MelsecVariable.mReadWordData[index + 1]);
                        MelUpdateData.No = no;
                        MelUpdateData.InOut = io;
                        MelUpdateData.Type = type;
                        MelUpdateData.Address = address;
                        MelUpdateData.IOName = ioname;
                        MelUpdateData.Index = index;
                        MelUpdateData.Size = size;
                        MelUpdateData.SubIndex1 = subindex1;
                        MelUpdateData.SubIndex2 = subindex2;
                        MelUpdateData.Value = res;
                        mMelData[no] = MelUpdateData;
                    }
                    else if (size == 1)
                    {
                        // 1Word일 경우
                        res = IntTo1Word(CVar.MelsecVariable.mReadWordData[index]);
                        MelUpdateData.No = no;
                        MelUpdateData.InOut = io;
                        MelUpdateData.Type = type;
                        MelUpdateData.Address = address;
                        MelUpdateData.IOName = ioname;
                        MelUpdateData.Index = index;
                        MelUpdateData.Size = size;
                        MelUpdateData.SubIndex1 = subindex1;
                        MelUpdateData.SubIndex2 = subindex2;
                        MelUpdateData.Value = res;
                        mMelData[no] = MelUpdateData;
                    }
                    break;
            }

            return res;
        }
        
        private int GETBIT(short data, int index)
        {
            int res = (data & (1 << index)) >> index;
            return res;
        }
        private short ADDSETBIT(int data, int index)
        {
            short res;
            return res = (short)(data | (1 << index));
        }

        private short SUBSETBIT(int data, int index)
        {
            short res;
            return res = (short)(data &~ (1 << index));
        }
        private short WordToData1(short data)
        {
            byte[] d = BitConverter.GetBytes(data);
            return BitConverter.ToInt16(new byte[] { d[0], d[1] }, 0);
        }
        private short[] WordToData2(int data)
        {
            byte[] d = BitConverter.GetBytes(data);
            short[] resData = new short[2];
            if (d.Length == 4)
            {
                resData = new short[]
                { BitConverter.ToInt16(new byte[] { d[0], d[1] }, 0), BitConverter.ToInt16(new byte[] { d[2], d[3] }, 0) };
            }
            else if (d.Length == 2)
            {
                resData = new short[]
                { BitConverter.ToInt16(new byte[] { d[0], d[1] }, 0), BitConverter.ToInt16(new byte[]{ 0, 0 }, 0) };
            }
            return resData;
        }
        private object IntTo1Word(short data)
        {
            int iReturn = 0;
            try
            {
                return iReturn = Convert.ToInt16(data);
            }
            catch
            {
                return 0;
            }
        }
        private object WordToString(short data)
        {
            int iReturn = 0;
            try
            {
                return iReturn = Convert.ToInt16(data);
            }
            catch
            {
                return 0;
            }
        }
        private object IntTo2Word(short data1, short data2)
        {
            int iReturn = 0;
            try
            {
                byte[] d1 = BitConverter.GetBytes(data1);
                byte[] d2 = BitConverter.GetBytes(data2);

                return iReturn = BitConverter.ToInt32(new byte[4] { d1[0], d1[1], d2[0], d2[1] }, 0);
            }
            catch
            {
                return 0;
            }
        }
        //Bit 쪼개기
        private void Conv16Bit(short[] sData)
        {
            int nData = 0;
            int nDataFinal = 0;

            for (int i = 0; i < 16; i++)
            {
                nData = (1 & sData[0] >> i);

                nDataFinal = nData;
            }

        }


        //int String 변환
        private static string ConverToString(string strData)
        {
            string strTemp, strTemp2, strRtn = "";
            int nTemp;

            strTemp = string.Format("{0:X}", Convert.ToInt32(strData));
            if (strTemp.Length % 4 != 0)
            {
                nTemp = strTemp.Length / 4;
                nTemp = nTemp + 1;

                strTemp = strTemp.PadLeft(nTemp * 4, '0');
            }

            for (int i = strTemp.Length; i > 0; i = i - 2)
            {
                string Char = Convert.ToString(strTemp.Substring(i - 2, 2));
                nTemp = Convert.ToInt32(Char, 16);
                byte d = Convert.ToByte(nTemp);
                if (d == 0) { strTemp2 = ""; }
                else { strTemp2 = Convert.ToString(Convert.ToChar(d)); }

                strRtn += strTemp2;
            }

            return strRtn;
        }
        





    }
}
