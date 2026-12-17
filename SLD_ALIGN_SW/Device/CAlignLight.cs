using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Obj_Global;
using Obj_Log;
using Obj_SubGUI;
using System.Diagnostics;
using System.Drawing;
using Obj_Thread;
using System.Threading;

namespace SLD_ALIGN_SW
{
    public class CAlignLight : CtrlThread
    {
        public MainControl pMain;

        private Socket sockAlignLight;

        private int nControllerNum = 0;
        private string strController_IP = "";
        private int nController_PORT = 0;

        private string strSTX = "02";
        private string strETX = "03";
        private string m_strSend = "";

        private byte[] receiveBytes = new byte[CVar.LIGHT_CONTROL_RECV_BUFFER_SIZE];
        private List<byte> m_lstRecvBuffer = new List<byte>(CVar.LIGHT_CONTROL_PACKET_BUFFER_SIZE);
        private readonly object m_objRecvLock = new object();

        private int nSetChannel = 0;
        private int nSetLightValue = 0;

        private int[] nSetLightAll = new int[CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER + 1];

        private int[] nGetLightValue = new int[CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER + 1];
        private bool[] mblnGetLightOnOff = new bool[CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER + 1];

        private bool mblnCommStatus = false;
        public bool CommStatus { get { return mblnCommStatus; } }

        private readonly object m_objDiagLock = new object();

        private string mstrLastTxHex = "";
        private string mstrLastRxHex = "";
        private string mstrLastTxAscii = "";
        private string mstrLastRxAscii = "";

        private string mstrLastAckNak = "-";
        private string mstrLastPacketType = "-";
        private string mstrLastFrameState = "-";
        private string mstrProtocolChecksumInfo = "N/A(SPEC)";

        private string mstrLastTxDbgXor = "00";
        private string mstrLastRxDbgXor = "00";
        private string mstrLastSocketError = "";

        private readonly object m_objSocketLock = new object();
        private bool mblnDisposing = false;
        private bool mblnConnecting = false;

        private DateTime mdtLastReconnectTry = DateTime.MinValue;
        private int mintReconnectIntervalMs = CVar.LIGHT_CONTROL_RECONNECT_INTERVAL_MS;
        private int mintConnectTimeoutMs = CVar.LIGHT_CONTROL_CONNECT_TIMEOUT_MS;
        private int mintReceiveTimeoutMs = CVar.LIGHT_CONTROL_RECEIVE_TIMEOUT_MS;
        private int mintSendTimeoutMs = CVar.LIGHT_CONTROL_SEND_TIMEOUT_MS;

        public CAlignLight(MainControl mc, int nNum)
        {
            pMain = mc;
            nControllerNum = nNum;
            Initialize();
        }

        private bool IsSimulationMode()
        {
            return pMain != null && pMain.fMain != null &&
                pMain.fMain.fInitSetting != null && pMain.fMain.fInitSetting.SimMode;
        }

        private void Initialize()
        {
            Array.Clear(receiveBytes, 0x0, receiveBytes.Length);
            Array.Clear(nSetLightAll, 0x0, nSetLightAll.Length);
            Array.Clear(nGetLightValue, 0x0, nGetLightValue.Length);
            Array.Clear(mblnGetLightOnOff, 0x0, mblnGetLightOnOff.Length);

            lock (m_objRecvLock)
            {
                m_lstRecvBuffer.Clear();
            }

            IPSetting(nControllerNum);

            mblnDisposing = false;

            Connection();
        }

        private void IPSetting(int nNum)
        {
            strController_IP = CVar.GetLightControlIP(nNum);
            nController_PORT = CVar.GetLightControlPort(nNum);
        }

        public void DeInitialize()
        {
            try
            {
                mblnDisposing = true;
                this.Stop();

                lock (m_objSocketLock)
                {
                    SafeCloseSocket_NoLock();
                }
            }
            catch
            {
            }
        }

        private void SafeCloseSocket_NoLock()
        {
            try
            {
                if (sockAlignLight != null)
                {
                    try
                    {
                        if (sockAlignLight.Connected)
                            sockAlignLight.Shutdown(SocketShutdown.Both);
                    }
                    catch
                    {
                    }

                    try { sockAlignLight.Close(); }
                    catch { }

                    try { sockAlignLight.Dispose(); }
                    catch { }

                    sockAlignLight = null;
                }
            }
            catch
            {
            }

            mblnCommStatus = false;
        }

        private void CreateSocket_NoLock()
        {
            SafeCloseSocket_NoLock();

            sockAlignLight = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sockAlignLight.ReceiveTimeout = mintReceiveTimeoutMs;
            sockAlignLight.SendTimeout = mintSendTimeoutMs;
            sockAlignLight.NoDelay = true;
            sockAlignLight.LingerState = new LingerOption(false, 0);
            sockAlignLight.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
        }

        private void SetLastSocketError(string strWhere, Exception ex)
        {
            try
            {
                mstrLastSocketError = String.Format("[{0}] {1}", strWhere, ex.Message);
            }
            catch
            {
                mstrLastSocketError = strWhere;
            }
        }

        public string GetLastSocketError()
        {
            return mstrLastSocketError;
        }

        private bool TryConnect_NoLock()
        {
            try
            {
                CreateSocket_NoLock();

                IPEndPoint ep = new IPEndPoint(IPAddress.Parse(strController_IP), nController_PORT);

                IAsyncResult ar = sockAlignLight.BeginConnect(ep, null, null);
                bool bConnected = ar.AsyncWaitHandle.WaitOne(mintConnectTimeoutMs, true);

                if (!bConnected)
                {
                    try { sockAlignLight.Close(); }
                    catch { }

                    sockAlignLight = null;
                    mblnCommStatus = false;
                    return false;
                }

                sockAlignLight.EndConnect(ar);

                mblnCommStatus = (sockAlignLight != null && sockAlignLight.Connected);

                return mblnCommStatus;
            }
            catch (Exception ex)
            {
                SetLastSocketError("TryConnect_NoLock", ex);
                SafeCloseSocket_NoLock();
                return false;
            }
        }

        public bool Connection()
        {
            if (IsSimulationMode())
            {
                mblnCommStatus = false;
                return false;
            }

            if (!CVar.LIGHT_CONTROL_ENABLE)
            {
                mblnCommStatus = false;
                return false;
            }

            if (mblnDisposing)
                return false;

            lock (m_objSocketLock)
            {
                try
                {
                    if (sockAlignLight != null && sockAlignLight.Connected)
                    {
                        mblnCommStatus = true;
                        return true;
                    }

                    DateTime dtNow = DateTime.Now;
                    if ((dtNow - mdtLastReconnectTry).TotalMilliseconds < mintReconnectIntervalMs)
                        return false;

                    if (mblnConnecting)
                        return false;

                    mblnConnecting = true;
                    mdtLastReconnectTry = dtNow;

                    bool bRet = TryConnect_NoLock();

                    //mblnConnecting = false;

                    return bRet;
                }
                catch (Exception ex)
                {
                    mblnConnecting = false;
                    SetLastSocketError("Connection", ex);
                    SafeCloseSocket_NoLock();
                    return false;
                }
            }
        }

        public void Reconnection()
        {
            Connection();
        }

        private bool EnsureConnected()
        {
            if (IsSimulationMode())
            {
                mblnCommStatus = false;
                return false;
            }

            lock (m_objSocketLock)
            {
                if (sockAlignLight != null && sockAlignLight.Connected)
                {
                    mblnCommStatus = true;
                    return true;
                }
            }

            return Connection();
        }

        public bool GetLightData(int ch)
        {
            if (!EnsureConnected()) return false;

            if (!IsValidProtocolChannel(ch))
            {
                SetLocalInvalidChannelDiag("GET VALUE", ch);
                return false;
            }

            int nRet = 0;
            string strComWriteString = "";
            string strCh = "";

            strComWriteString = strSTX;

            strCh = ChannelChecked(ch);
            strComWriteString += strCh;
            strComWriteString += str2hex("RET");
            strComWriteString += strETX;

            nRet = nMakeHexData(strComWriteString);

            if (nRet == 0) return true;
            else return false;
        }

        public bool GetLightOnOffData(int ch)
        {
            if (!EnsureConnected()) return false;

            if (!IsValidProtocolChannel(ch))
            {
                SetLocalInvalidChannelDiag("GET ONOFF", ch);
                return false;
            }

            int nRet = 0;
            string strComWriteString = "";
            string strCh = "";
            string strRt = "";

            strComWriteString = strSTX;

            strCh = ChannelChecked(ch);
            strComWriteString += strCh;

            strRt = String.Format("{0}RT", ch);
            strComWriteString += str2hex(strRt);

            strComWriteString += strETX;

            nRet = nMakeHexData(strComWriteString);

            if (nRet == 0) return true;
            else return false;
        }

        public bool SetLightData(int nValue, int ch)
        {
            return SetLightDataInternal(nValue, ch, true);
        }

        public bool SetLightValue(int nChannel, int nValue)
        {
            return SetLightData(nValue, nChannel);
        }

        public bool SetLightValueNoSave(int nChannel, int nValue)
        {
            return SetLightDataInternal(nValue, nChannel, false);
        }

        private bool SetLightDataInternal(int nValue, int ch, bool bSaveIni)
        {
            if (!EnsureConnected()) return false;

            if (!IsValidProtocolChannel(ch))
            {
                SetLocalInvalidChannelDiag("SET VALUE", ch);
                return false;
            }

            string strCh = "";
            int nRet = 0;

            nSetChannel = ch;
            nSetLightValue = LimitLightValue(nValue);

            strCh = ChannelChecked(nSetChannel);

            m_strSend = func_GetComString(nSetLightValue, strCh);
            nRet = nMakeHexData(m_strSend);

            if (nRet == 0)
            {
                if (bSaveIni)
                {
                    SetCachedLightValue(ch, nSetLightValue);
                    SetCachedLightOnOff(ch, nSetLightValue > 0);
                }
                else
                {
                    SetCachedLightValueNoSave(ch, nSetLightValue);
                    SetCachedLightOnOffNoSave(ch, nSetLightValue > 0);
                }

                return true;
            }
            else return false;
        }

        public bool SetLightOnOff(bool bonoff, int ch)
        {
            return SetLightOnOffInternal(bonoff, ch, true);
        }

        public bool SetLightOnOffNoSave(bool bonoff, int ch)
        {
            return SetLightOnOffInternal(bonoff, ch, false);
        }

        private bool SetLightOnOffInternal(bool bonoff, int ch, bool bSaveIni)
        {
            if (!EnsureConnected()) return false;

            if (!IsValidProtocolChannel(ch))
            {
                SetLocalInvalidChannelDiag("SET ONOFF", ch);
                return false;
            }

            string strCh = "";
            string strOnOff = "";
            string strComWriteString = "";
            int nRet = 0;

            strComWriteString = strSTX;

            nSetChannel = ch;
            strCh = ChannelChecked(nSetChannel);
            strComWriteString += strCh;

            if (true == bonoff) strOnOff = String.Format("{0}ON", ch);
            else strOnOff = "OFF";

            strComWriteString += str2hex(strOnOff);
            strComWriteString += strETX;

            nRet = nMakeHexData(strComWriteString);

            if (nRet == 0)
            {
                if (bSaveIni)
                    SetCachedLightOnOff(ch, bonoff);
                else
                    SetCachedLightOnOffNoSave(ch, bonoff);

                return true;
            }
            else return false;
        }

        public void SetLightAllChData(int nValue, int ch)
        {
            if (ch <= 0) return;
            if (ch > CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER) return;

            int nIndex = ch - 1;

            if (nIndex < 0) return;
            if (nIndex >= nSetLightAll.Length) return;

            nSetLightAll[nIndex] = LimitLightValue(nValue);
        }

        public bool SetLightAllCh()
        {
            if (!EnsureConnected()) return false;

            string strCh = "";
            int nRet = 0;

            strCh = str2hex("A");
            m_strSend = func_GetAllChComString(strCh);
            nRet = nMakeHexData(m_strSend);

            if (nRet == 0)
            {
                for (int ch = 1; ch <= CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; ch++)
                {
                    int nIndex = ch - 1;

                    if (nIndex >= 0 && nIndex < nSetLightAll.Length)
                    {
                        SetCachedLightValue(ch, nSetLightAll[nIndex]);
                        SetCachedLightOnOff(ch, nSetLightAll[nIndex] > 0);
                    }
                }

                return true;
            }
            else return false;
        }

        public bool SetLightOnOffAllCh()
        {
            bool[] arrOnOff = new bool[CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER];

            for (int i = 0; i < arrOnOff.Length; i++)
                arrOnOff[i] = true;

            return SetLightOnOffAllCh(arrOnOff);
        }

        public bool SetLightOnOffAllCh(bool[] arrOnOff)
        {
            return SetLightOnOffAllChInternal(arrOnOff, true);
        }

        public bool SetLightOnOffAllChNoSave(bool[] arrOnOff)
        {
            return SetLightOnOffAllChInternal(arrOnOff, false);
        }

        private bool SetLightOnOffAllChInternal(bool[] arrOnOff, bool bSaveIni)
        {
            if (!EnsureConnected()) return false;
            if (arrOnOff == null) return false;
            if (arrOnOff.Length < CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER) return false;

            string strCh = "";
            string strOnOff = "";
            string strComWriteString = "";
            int nRet = 0;

            strComWriteString = strSTX;

            strCh = str2hex("B");
            strComWriteString += strCh;

            for (int i = 0; i < CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; i++)
            {
                if (arrOnOff[i] == true)
                    strOnOff = String.Format("{0}ON", (i + 1));
                else
                    strOnOff = String.Format("{0}OF", (i + 1));

                strComWriteString += str2hex(strOnOff);

                if (i < CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER - 1)
                    strComWriteString += str2hex(",");
            }

            strComWriteString += strETX;

            nRet = nMakeHexData(strComWriteString);

            if (nRet == 0)
            {
                for (int i = 0; i < CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; i++)
                {
                    int nCh = i + 1;

                    if (bSaveIni)
                        SetCachedLightOnOff(nCh, arrOnOff[i]);
                    else
                        SetCachedLightOnOffNoSave(nCh, arrOnOff[i]);
                }

                return true;
            }
            else return false;
        }

        private string ChannelChecked(int ch_value)
        {
            string strch = "";
            string strchNum = ch_value.ToString();

            strch = str2hex(strchNum);

            return strch;
        }

        private string func_GetComString(int nValue, string strChannel)
        {
            string strKnobPos = "";
            string strComWriteString = "";

            strComWriteString = strSTX;
            strComWriteString += strChannel;

            strKnobPos = String.Format("{0}", LimitLightValue(nValue));
            int nLength = strKnobPos.Length;

            if (nLength <= 1) strComWriteString = strComWriteString + str2hex("0") + str2hex("0");
            if (nLength == 2) strComWriteString += str2hex("0");

            strComWriteString += str2hex(strKnobPos);
            strComWriteString += strETX;

            return strComWriteString;
        }

        private string func_GetAllChComString(string strChannel)
        {
            string strKnobPos = "";
            string strComWriteString = "";

            strComWriteString = strSTX;
            strComWriteString += strChannel;

            for (int i = 0; i < CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; i++)
            {
                if (nSetLightAll[i] < CVar.LIGHT_CONTROL_VALUE_MIN)
                    nSetLightAll[i] = CVar.LIGHT_CONTROL_VALUE_MIN;

                if (nSetLightAll[i] > CVar.LIGHT_CONTROL_VALUE_MAX)
                    nSetLightAll[i] = CVar.LIGHT_CONTROL_VALUE_MAX;

                strKnobPos = String.Format("{0}", nSetLightAll[i]);
                int nLength = strKnobPos.Length;

                if (nLength <= 1) strComWriteString = strComWriteString + str2hex("0") + str2hex("0");
                if (nLength == 2) strComWriteString += str2hex("0");

                strComWriteString += str2hex(strKnobPos);

                if (i < CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER - 1)
                    strComWriteString += str2hex(",");
            }

            strComWriteString += strETX;

            return strComWriteString;
        }

        public string str2hex(string strData)
        {
            string resultHex = string.Empty;
            byte[] arr_byteStr = Encoding.ASCII.GetBytes(strData);

            foreach (byte byteStr in arr_byteStr)
                resultHex += String.Format("{0:X2}", byteStr);

            return resultHex;
        }

        private string ByteArrayToHexString(byte[] data, int nLen)
        {
            if (data == null || nLen <= 0) return "";

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < nLen; i++)
            {
                if (i > 0) sb.Append(" ");
                sb.Append(data[i].ToString("X2"));
            }

            return sb.ToString();
        }

        private string ByteArrayToAsciiString(byte[] data, int nLen)
        {
            if (data == null || nLen <= 0) return "";

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < nLen; i++)
            {
                byte byData = data[i];

                if (byData == 0x02) sb.Append("<STX>");
                else if (byData == 0x03) sb.Append("<ETX>");
                else if (byData >= 0x20 && byData <= 0x7E) sb.Append((char)byData);
                else sb.AppendFormat("<{0:X2}>", byData);
            }

            return sb.ToString();
        }

        private string GetDebugXorHex(byte[] data, int nLen)
        {
            byte byXor = 0x00;

            if (data == null || nLen <= 0)
                return "00";

            for (int i = 0; i < nLen; i++)
                byXor ^= data[i];

            return byXor.ToString("X2");
        }

        private void UpdateLastTxInfo(byte[] data, int nLen)
        {
            lock (m_objDiagLock)
            {
                mstrLastTxHex = String.Format("[CTRL_IDX={0}] {1}", nControllerNum, ByteArrayToHexString(data, nLen));
                mstrLastTxAscii = ByteArrayToAsciiString(data, nLen);
                mstrLastTxDbgXor = GetDebugXorHex(data, nLen);
            }
        }

        private void UpdateLastRxInfo(byte[] data, int nLen, string strPacketType, string strAckNak, bool bFrameOk)
        {
            lock (m_objDiagLock)
            {
                mstrLastRxHex = String.Format("[CTRL_IDX={0}] {1}", nControllerNum, ByteArrayToHexString(data, nLen));
                mstrLastRxAscii = ByteArrayToAsciiString(data, nLen);
                mstrLastRxDbgXor = GetDebugXorHex(data, nLen);

                mstrLastPacketType = strPacketType;
                mstrLastAckNak = strAckNak;
                mstrLastFrameState = bFrameOk ? "FRAME OK" : "FRAME NG";
            }
        }

        private int nMakeHexData(string strData)
        {
            if (IsSimulationMode())
            {
                mblnCommStatus = false;
                return 1;
            }

            int nRet = 1;
            int bufPos = 0;
            int datasize = 0;
            int bufsize = 0;
            int i = 0;
            byte[] Send_buff;
            byte byHigh = 0;
            byte byLow = 0;

            string byGetData = strData;
            byGetData = byGetData.Replace(" ", "");
            byGetData = byGetData.Replace("\r", "");
            byGetData = byGetData.Replace("\n", "");

            datasize = byGetData.Length;

            if (datasize % 2 == 0) bufsize = datasize;
            else bufsize = datasize - 1;

            Send_buff = new byte[bufsize / 2];

            char[] charArr = byGetData.ToCharArray();
            byte shift4 = 4;

            for (i = 0; i < bufsize; i += 2)
            {
                byHigh = byCode2AsciiValue(charArr[i]);
                byLow = byCode2AsciiValue(charArr[i + 1]);

                byte data = (byte)((byHigh << shift4) | byLow);
                Send_buff[bufPos++] = data;
            }

            lock (m_objSocketLock)
            {
                try
                {
                    if (sockAlignLight != null && sockAlignLight.Connected)
                    {
                        UpdateLastTxInfo(Send_buff, bufPos);

                        int nSend = sockAlignLight.Send(Send_buff, bufPos, SocketFlags.None);

                        if (nSend == bufPos) nRet = 0;
                        else nRet = 1;
                    }
                    else
                    {
                        nRet = 1;
                        mblnCommStatus = false;
                    }
                }
                catch (Exception ex)
                {
                    SetLastSocketError("nMakeHexData", ex);
                    nRet = 1;
                    SafeCloseSocket_NoLock();
                }
            }

            return nRet;
        }

        private byte byCode2AsciiValue(char cData)
        {
            int value = Convert.ToInt32(cData);
            int sum1 = 0;
            byte byAsciiValue = 0;

            if (('0' <= cData) && (cData <= '9'))
            {
                sum1 = value - '0';
            }
            else if (('A' <= cData) && (cData <= 'F'))
            {
                sum1 = (cData - 'A') + 10;
            }
            else if (('a' <= cData) && (cData <= 'f'))
            {
                sum1 = (cData - 'a') + 10;
            }
            else
            {
                byAsciiValue = 0;
                return byAsciiValue;
            }

            byAsciiValue = Convert.ToByte(sum1);
            return byAsciiValue;
        }

        private int IndexOfByte(List<byte> lst, byte byValue, int nStartIndex)
        {
            if (lst == null) return -1;
            if (nStartIndex < 0) nStartIndex = 0;

            for (int i = nStartIndex; i < lst.Count; i++)
            {
                if (lst[i] == byValue) return i;
            }

            return -1;
        }

        private void RecvDataParsing(byte[] data, int nLength)
        {
            if (data == null || nLength <= 0) return;

            lock (m_objRecvLock)
            {
                for (int i = 0; i < nLength; i++)
                    m_lstRecvBuffer.Add(data[i]);

                while (true)
                {
                    int nStart = IndexOfByte(m_lstRecvBuffer, 0x02, 0);

                    if (nStart < 0)
                    {
                        m_lstRecvBuffer.Clear();
                        break;
                    }

                    if (nStart > 0)
                        m_lstRecvBuffer.RemoveRange(0, nStart);

                    int nEnd = IndexOfByte(m_lstRecvBuffer, 0x03, 1);

                    if (nEnd < 0)
                    {
                        if (m_lstRecvBuffer.Count > CVar.LIGHT_CONTROL_PACKET_BUFFER_SIZE)
                            m_lstRecvBuffer.Clear();

                        break;
                    }

                    byte[] byPacket = m_lstRecvBuffer.GetRange(0, nEnd + 1).ToArray();

                    ParseOnePacket(byPacket);

                    m_lstRecvBuffer.RemoveRange(0, nEnd + 1);
                }
            }
        }

        private void ParseOnePacket(byte[] data)
        {
            if (data == null) return;

            if (data.Length < 3)
            {
                UpdateLastRxInfo(data, data.Length, "UNKNOWN", "-", false);
                return;
            }

            if (data[0] != 0x02 || data[data.Length - 1] != 0x03)
            {
                UpdateLastRxInfo(data, data.Length, "UNKNOWN", "-", false);
                return;
            }

            try
            {
                if (data.Length == 3)
                {
                    if (data[1] == 0x06)
                        UpdateLastRxInfo(data, data.Length, "ACK/NAK", "ACK", true);
                    else if (data[1] == 0x15)
                        UpdateLastRxInfo(data, data.Length, "ACK/NAK", "NAK", true);
                    else
                        UpdateLastRxInfo(data, data.Length, "ACK/NAK", "UNKNOWN", true);

                    return;
                }

                if (data.Length == 6)
                {
                    int nCh = 0;
                    string strCh = Convert.ToString(Convert.ToChar(data[1]));
                    string strData = Encoding.ASCII.GetString(data, 2, 3);

                    UpdateLastRxInfo(data, data.Length, "6BYTE RETURN", "DATA", true);

                    if (!Int32.TryParse(strCh, out nCh))
                        return;

                    if (!IsValidProtocolChannel(nCh))
                        return;

                    int nValue = 0;

                    if (Int32.TryParse(strData, out nValue))
                    {
                        SetCachedLightValue(nCh, nValue);
                        return;
                    }

                    if (strData.EndsWith("ON"))
                    {
                        SetCachedLightOnOff(nCh, true);
                        return;
                    }
                    else if (strData.EndsWith("OF"))
                    {
                        SetCachedLightOnOff(nCh, false);
                        return;
                    }

                    return;
                }

                if (data.Length == 18)
                {
                    string strCmd = Convert.ToString(Convert.ToChar(data[1]));
                    string strData = Encoding.ASCII.GetString(data, 2, 15);

                    UpdateLastRxInfo(data, data.Length, "18BYTE RETURN", "DATA", true);

                    if (strCmd == "A")
                    {
                        string[] arrVal = strData.Split(',');

                        for (int i = 0; i < arrVal.Length; i++)
                        {
                            int nValue = 0;
                            int nCh = i + 1;

                            if (!IsValidProtocolChannel(nCh)) break;

                            if (Int32.TryParse(arrVal[i], out nValue))
                                SetCachedLightValue(nCh, nValue);
                        }
                    }
                    else if (strCmd == "B")
                    {
                        string[] arrVal = strData.Split(',');

                        for (int i = 0; i < arrVal.Length; i++)
                        {
                            string strItem = arrVal[i].Trim();

                            if (strItem.Length < 3) continue;

                            int nCh = 0;

                            if (!Int32.TryParse(strItem.Substring(0, 1), out nCh)) continue;
                            if (!IsValidProtocolChannel(nCh)) continue;

                            if (strItem.EndsWith("ON"))
                                SetCachedLightOnOff(nCh, true);
                            else if (strItem.EndsWith("OF"))
                                SetCachedLightOnOff(nCh, false);
                        }
                    }

                    return;
                }

                UpdateLastRxInfo(data, data.Length, "UNKNOWN", "-", true);
            }
            catch
            {
                UpdateLastRxInfo(data, data.Length, "PARSE EXCEPTION", "-", false);
            }
        }

        public override void Run()
        {
            if (IsSimulationMode())
            {
                mblnCommStatus = false;
                return;
            }

            if (mblnDisposing) return;

            try
            {
                if (!mblnCommStatus)
                {
                    Connection();
                    return;
                }

                byte[] byRecv = null;
                int nRecv = 0;

                lock (m_objSocketLock)
                {
                    if (sockAlignLight == null || !sockAlignLight.Connected)
                    {
                        mblnCommStatus = false;
                        return;
                    }

                    if (sockAlignLight.Available <= 0)
                        return;

                    nRecv = sockAlignLight.Receive(receiveBytes, 0, receiveBytes.Length, SocketFlags.None);

                    if (nRecv > 0)
                    {
                        byRecv = new byte[nRecv];
                        Buffer.BlockCopy(receiveBytes, 0, byRecv, 0, nRecv);
                    }
                    else
                    {
                        SafeCloseSocket_NoLock();
                        return;
                    }
                }

                if (byRecv != null && nRecv > 0)
                {
                    RecvDataParsing(byRecv, nRecv);
                }
            }
            catch (SocketException ex)
            {
                SetLastSocketError("Run-SocketException", ex);

                lock (m_objSocketLock)
                {
                    SafeCloseSocket_NoLock();
                }
            }
            catch (Exception ex)
            {
                SetLastSocketError("Run-Exception", ex);

                lock (m_objSocketLock)
                {
                    SafeCloseSocket_NoLock();
                }
            }
        }

        private bool IsConnectedAviable(Socket s)
        {
            lock (m_objSocketLock)
            {
                try
                {
                    if (s == null) return false;
                    if (!s.Connected) return false;

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        private bool IsValidProtocolChannel(int nCh)
        {
            int nMaxCh = CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER;

            if (nCh < 1) return false;
            if (nCh > nMaxCh) return false;

            return true;
        }

        private void SetLocalInvalidChannelDiag(string strCmd, int nCh)
        {
            lock (m_objDiagLock)
            {
                mstrLastPacketType = strCmd;
                mstrLastAckNak = "INVALID CH";
                mstrLastFrameState = "LOCAL NG";
                mstrLastRxHex = "";
                mstrLastRxAscii = String.Format("Controller={0}, Invalid Channel={1}", nControllerNum, nCh);
                mstrLastRxDbgXor = "00";
            }
        }

        private int LimitLightValue(int nValue)
        {
            return CVar.LimitLightValue(nValue);
        }

        private void SaveChannelStateToIni(int nChannel)
        {
            try
            {
                if (!CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET) return;
                if (pMain == null) return;

                if (pMain.cLightParam == null)
                    pMain.cLightParam = new CLightParameterStore();

                pMain.cLightParam.SaveLightByControllerChannel(
                    pMain,
                    nControllerNum,
                    nChannel,
                    GetCachedLightValue(nChannel),
                    GetCachedLightOnOff(nChannel)
                    );
            }
            catch
            {
            }
        }

        public void SetCachedLightValue(int nChannel, int nValue)
        {
            SetCachedLightValueNoSave(nChannel, nValue);
            SaveChannelStateToIni(nChannel);
        }

        public void SetCachedLightValueNoSave(int nChannel, int nValue)
        {
            try
            {
                if (!IsValidProtocolChannel(nChannel)) return;

                nValue = LimitLightValue(nValue);

                if (nChannel > 0 && nChannel < nGetLightValue.Length)
                    nGetLightValue[nChannel] = nValue;

                int nIndex = nChannel - 1;

                if (nIndex >= 0 && nIndex < nSetLightAll.Length)
                    nSetLightAll[nIndex] = nValue;
            }
            catch
            {
            }
        }

        public void SetCachedLightOnOff(int nChannel, bool bOnOff)
        {
            SetCachedLightOnOffNoSave(nChannel, bOnOff);
            SaveChannelStateToIni(nChannel);
        }

        public void SetCachedLightOnOffNoSave(int nChannel, bool bOnOff)
        {
            try
            {
                if (!IsValidProtocolChannel(nChannel)) return;

                if (nChannel > 0 && nChannel < mblnGetLightOnOff.Length)
                    mblnGetLightOnOff[nChannel] = bOnOff;
            }
            catch
            {
            }
        }

        public bool ApplyCachedLightValue(int nChannel)
        {
            try
            {
                if (!IsValidProtocolChannel(nChannel)) return false;

                return SetLightValue(nChannel, GetCachedLightValue(nChannel));
            }
            catch
            {
                return false;
            }
        }

        public bool ApplyCachedAllLightValue()
        {
            bool bRet = true;

            try
            {
                for (int ch = 1; ch <= CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; ch++)
                {
                    if (!ApplyCachedLightValue(ch))
                        bRet = false;
                }
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        public int nChLightValue(int nch)
        {
            if (nch < 0 || nch >= nGetLightValue.Length) return 0;

            return nGetLightValue[nch];
        }

        public bool bChLightOnOff(int nch)
        {
            if (nch < 0 || nch >= mblnGetLightOnOff.Length) return false;

            return mblnGetLightOnOff[nch];
        }

        public int GetCachedLightValue(int nChannel)
        {
            return nChLightValue(nChannel);
        }

        public bool GetCachedLightOnOff(int nChannel)
        {
            return bChLightOnOff(nChannel);
        }

        public int nCh1LightValue { get { return nChLightValue(1); } }
        public int nCh2LightValue { get { return nChLightValue(2); } }
        public int nCh3LightValue { get { return nChLightValue(3); } }
        public int nCh4LightValue { get { return nChLightValue(4); } }

        public bool bCh1LightOnOff { get { return bChLightOnOff(1); } }
        public bool bCh2LightOnOff { get { return bChLightOnOff(2); } }
        public bool bCh3LightOnOff { get { return bChLightOnOff(3); } }
        public bool bCh4LightOnOff { get { return bChLightOnOff(4); } }

        public string GetLastTxHex()
        {
            lock (m_objDiagLock) { return mstrLastTxHex; }
        }

        public string GetLastRxHex()
        {
            lock (m_objDiagLock) { return mstrLastRxHex; }
        }

        public string GetLastTxAscii()
        {
            lock (m_objDiagLock) { return mstrLastTxAscii; }
        }

        public string GetLastRxAscii()
        {
            lock (m_objDiagLock) { return mstrLastRxAscii; }
        }

        public string GetLastAckNak()
        {
            lock (m_objDiagLock) { return mstrLastAckNak; }
        }

        public string GetLastPacketType()
        {
            lock (m_objDiagLock) { return mstrLastPacketType; }
        }

        public string GetLastFrameState()
        {
            lock (m_objDiagLock) { return mstrLastFrameState; }
        }

        public string GetProtocolChecksumInfo()
        {
            lock (m_objDiagLock) { return mstrProtocolChecksumInfo; }
        }

        public string GetLastTxDbgXor()
        {
            lock (m_objDiagLock) { return mstrLastTxDbgXor; }
        }

        public string GetLastRxDbgXor()
        {
            lock (m_objDiagLock) { return mstrLastRxDbgXor; }
        }
    }

    public class CLightParameterStore
    {
        private CIni cFileIni = null;

        public CLightParameterStore()
        {
            cFileIni = new CIni("Align Light Param");
        }

        private string GetLightIniPath()
        {
            try
            {
                if (String.IsNullOrEmpty(CVar.LIGHT_PARAM_PATH))
                    CVar.LIGHT_PARAM_PATH = Application.StartupPath + "\\Light\\";

                if (!Directory.Exists(CVar.LIGHT_PARAM_PATH))
                    Directory.CreateDirectory(CVar.LIGHT_PARAM_PATH);

                if (String.IsNullOrEmpty(CVar.LIGHT_PARAM_INI))
                    CVar.LIGHT_PARAM_INI = CVar.LIGHT_PARAM_PATH + "Light.ini";

                if (!File.Exists(CVar.LIGHT_PARAM_INI))
                {
                    FileStream fs = File.Create(CVar.LIGHT_PARAM_INI);
                    fs.Close();
                }
            }
            catch
            {
                CVar.LIGHT_PARAM_PATH = Application.StartupPath + "\\Light\\";
                CVar.LIGHT_PARAM_INI = CVar.LIGHT_PARAM_PATH + "Light.ini";

                try
                {
                    if (!Directory.Exists(CVar.LIGHT_PARAM_PATH))
                        Directory.CreateDirectory(CVar.LIGHT_PARAM_PATH);

                    if (!File.Exists(CVar.LIGHT_PARAM_INI))
                    {
                        FileStream fs = File.Create(CVar.LIGHT_PARAM_INI);
                        fs.Close();
                    }
                }
                catch
                {
                }
            }

            return CVar.LIGHT_PARAM_INI;
        }

        private bool IsIniFileEmptyOrBlank()
        {
            bool bRet = true;

            try
            {
                string strPath = GetLightIniPath();

                if (!File.Exists(strPath))
                    return true;

                FileInfo fi = new FileInfo(strPath);

                if (fi.Length <= 0)
                    return true;

                string strText = File.ReadAllText(strPath, Encoding.Default);

                if (String.IsNullOrEmpty(strText))
                    return true;

                if (String.IsNullOrEmpty(strText.Trim()))
                    return true;

                bRet = false;
            }
            catch
            {
                bRet = true;
            }

            return bRet;
        }

        private void WriteString(string strSection, string strKey, string strValue)
        {
            try
            {
                cFileIni.Set(strSection, strKey, strValue, GetLightIniPath(), false);
            }
            catch
            {
            }
        }

        private void WriteInt(string strSection, string strKey, int nValue)
        {
            WriteString(strSection, strKey, nValue.ToString());
        }

        private void WriteBool(string strSection, string strKey, bool bValue)
        {
            WriteString(strSection, strKey, bValue.ToString());
        }

        private string ReadString(string strSection, string strKey, string strDefault)
        {
            string strRet = strDefault;

            try
            {
                object obj = cFileIni.Get(strSection, strKey, GetLightIniPath());

                if (obj == null || String.IsNullOrEmpty(obj.ToString()))
                {
                    WriteString(strSection, strKey, strDefault);
                    return strDefault;
                }

                strRet = obj.ToString();
            }
            catch
            {
                WriteString(strSection, strKey, strDefault);
                strRet = strDefault;
            }

            return strRet;
        }

        private int ReadInt(string strSection, string strKey, int nDefault)
        {
            int nRet = nDefault;
            string strValue = ReadString(strSection, strKey, nDefault.ToString());

            if (!Int32.TryParse(strValue, out nRet))
            {
                nRet = nDefault;
                WriteInt(strSection, strKey, nDefault);
            }

            return nRet;
        }

        private bool ReadBool(string strSection, string strKey, bool bDefault)
        {
            bool bRet = bDefault;
            string strValue = ReadString(strSection, strKey, bDefault.ToString());

            if (!Boolean.TryParse(strValue, out bRet))
            {
                if (strValue == "1") bRet = true;
                else if (strValue == "0") bRet = false;
                else
                {
                    bRet = bDefault;
                    WriteBool(strSection, strKey, bDefault);
                }
            }

            return bRet;
        }

        private void EnsureCameraMapArray(int nCameraCount)
        {
            int nLength = nCameraCount + 1;

            if (CVar.ALIGN_CAM_LIGHT_CONTROLLER_INDEX == null || CVar.ALIGN_CAM_LIGHT_CONTROLLER_INDEX.Length < nLength)
                CVar.ALIGN_CAM_LIGHT_CONTROLLER_INDEX = new int[nLength];

            if (CVar.ALIGN_CAM_SPOT_LIGHT_CHANNEL == null || CVar.ALIGN_CAM_SPOT_LIGHT_CHANNEL.Length < nLength)
                CVar.ALIGN_CAM_SPOT_LIGHT_CHANNEL = new int[nLength];

            if (CVar.ALIGN_CAM_RING_LIGHT_CHANNEL == null || CVar.ALIGN_CAM_RING_LIGHT_CHANNEL.Length < nLength)
                CVar.ALIGN_CAM_RING_LIGHT_CHANNEL = new int[nLength];

            CVar.ALIGN_CAM_LIGHT_CONTROLLER_INDEX[0] = -1;
            CVar.ALIGN_CAM_SPOT_LIGHT_CHANNEL[0] = -1;
            CVar.ALIGN_CAM_RING_LIGHT_CHANNEL[0] = -1;
        }

        private void WriteDefaultLightIniAll()
        {
            string strSection = "";

            try
            {
                GetLightIniPath();

                EnsureCameraMapArray(CVar.ALIGN_CAMERA_COUNT);

                strSection = "COMMON";
                WriteBool(strSection, "LightControlEnable", CVar.LIGHT_CONTROL_ENABLE);
                WriteBool(strSection, "ApplySavedParamOnInit", CVar.LIGHT_APPLY_SAVED_PARAM_ON_INIT);
                WriteBool(strSection, "MirrorCameraIni", CVar.LIGHT_PARAM_MIRROR_CAMERA_INI);
                WriteBool(strSection, "AutoSaveOnSet", CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET);
                WriteInt(strSection, "ControllerCount", CVar.LIGHT_CONTROL_COUNT);
                WriteInt(strSection, "ChannelPerController", CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER);
                WriteInt(strSection, "ValueMin", CVar.LIGHT_CONTROL_VALUE_MIN);
                WriteInt(strSection, "ValueMax", CVar.LIGHT_CONTROL_VALUE_MAX);

                for (int i = 0; i < CVar.LIGHT_CONTROL_COUNT; i++)
                {
                    strSection = String.Format("CONTROLLER{0}", i);

                    WriteString(strSection, "IP", CVar.GetLightControlIP(i));
                    WriteInt(strSection, "PORT", CVar.GetLightControlPort(i));

                    for (int ch = 1; ch <= CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; ch++)
                    {
                        WriteInt(strSection, String.Format("CH{0}_VALUE", ch), 0);
                        WriteBool(strSection, String.Format("CH{0}_ONOFF", ch), false);
                    }
                }

                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nControllerIndex = -1;
                    int nSpotChannel = -1;
                    int nRingChannel = -1;

                    CVar.GetAlignCameraLightMap(cam, out nControllerIndex, out nSpotChannel, out nRingChannel);

                    strSection = String.Format("CAMERA{0}", cam);

                    WriteInt(strSection, "ControllerIndex", nControllerIndex);
                    WriteInt(strSection, "SpotChannel", nSpotChannel);
                    WriteInt(strSection, "RingChannel", nRingChannel);

                    WriteInt(strSection, "SpotLight", 0);
                    WriteBool(strSection, "SpotLightOn", false);

                    WriteInt(strSection, "RingLight", 0);
                    WriteBool(strSection, "RingLightOn", false);
                }
            }
            catch
            {
            }
        }

        private void EnsureMissingDefaultKeys()
        {
            string strSection = "";

            try
            {
                strSection = "COMMON";
                ReadBool(strSection, "LightControlEnable", CVar.LIGHT_CONTROL_ENABLE);
                ReadBool(strSection, "ApplySavedParamOnInit", CVar.LIGHT_APPLY_SAVED_PARAM_ON_INIT);
                ReadBool(strSection, "MirrorCameraIni", CVar.LIGHT_PARAM_MIRROR_CAMERA_INI);
                ReadBool(strSection, "AutoSaveOnSet", CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET);
                ReadInt(strSection, "ControllerCount", CVar.LIGHT_CONTROL_COUNT);
                ReadInt(strSection, "ChannelPerController", CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER);
                ReadInt(strSection, "ValueMin", CVar.LIGHT_CONTROL_VALUE_MIN);
                ReadInt(strSection, "ValueMax", CVar.LIGHT_CONTROL_VALUE_MAX);

                for (int i = 0; i < CVar.LIGHT_CONTROL_COUNT; i++)
                {
                    strSection = String.Format("CONTROLLER{0}", i);

                    ReadString(strSection, "IP", CVar.GetLightControlIP(i));
                    ReadInt(strSection, "PORT", CVar.GetLightControlPort(i));

                    for (int ch = 1; ch <= CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER; ch++)
                    {
                        ReadInt(strSection, String.Format("CH{0}_VALUE", ch), 0);
                        ReadBool(strSection, String.Format("CH{0}_ONOFF", ch), false);
                    }
                }

                EnsureCameraMapArray(CVar.ALIGN_CAMERA_COUNT);

                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nControllerIndex = -1;
                    int nSpotChannel = -1;
                    int nRingChannel = -1;

                    CVar.GetAlignCameraLightMap(cam, out nControllerIndex, out nSpotChannel, out nRingChannel);

                    strSection = String.Format("CAMERA{0}", cam);

                    ReadInt(strSection, "ControllerIndex", nControllerIndex);
                    ReadInt(strSection, "SpotChannel", nSpotChannel);
                    ReadInt(strSection, "RingChannel", nRingChannel);

                    ReadInt(strSection, "SpotLight", 0);
                    ReadBool(strSection, "SpotLightOn", false);

                    ReadInt(strSection, "RingLight", 0);
                    ReadBool(strSection, "RingLightOn", false);
                }
            }
            catch
            {
            }
        }

        public void EnsureDefault()
        {
            try
            {
                GetLightIniPath();

                if (IsIniFileEmptyOrBlank())
                {
                    WriteDefaultLightIniAll();
                }
                else
                {
                    EnsureMissingDefaultKeys();
                }
            }
            catch
            {
                try
                {
                    WriteDefaultLightIniAll();
                }
                catch
                {
                }
            }
        }

        public void LoadSystemSettingFromIni()
        {
            string strSection = "";

            EnsureDefault();

            strSection = "COMMON";
            CVar.LIGHT_CONTROL_ENABLE = ReadBool(strSection, "LightControlEnable", CVar.LIGHT_CONTROL_ENABLE);
            CVar.LIGHT_APPLY_SAVED_PARAM_ON_INIT = ReadBool(strSection, "ApplySavedParamOnInit", CVar.LIGHT_APPLY_SAVED_PARAM_ON_INIT);
            CVar.LIGHT_PARAM_MIRROR_CAMERA_INI = ReadBool(strSection, "MirrorCameraIni", CVar.LIGHT_PARAM_MIRROR_CAMERA_INI);
            CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET = ReadBool(strSection, "AutoSaveOnSet", CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET);

            CVar.LIGHT_CONTROL_COUNT = ReadInt(strSection, "ControllerCount", CVar.LIGHT_CONTROL_COUNT);
            CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER = ReadInt(strSection, "ChannelPerController", CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER);
            CVar.LIGHT_CONTROL_VALUE_MIN = ReadInt(strSection, "ValueMin", CVar.LIGHT_CONTROL_VALUE_MIN);
            CVar.LIGHT_CONTROL_VALUE_MAX = ReadInt(strSection, "ValueMax", CVar.LIGHT_CONTROL_VALUE_MAX);

            for (int i = 0; i < CVar.LIGHT_CONTROL_COUNT; i++)
            {
                strSection = String.Format("CONTROLLER{0}", i);

                CVar.SetLightControlIP(i, ReadString(strSection, "IP", CVar.GetLightControlIP(i)));
                CVar.SetLightControlPort(i, ReadInt(strSection, "PORT", CVar.GetLightControlPort(i)));
            }

            EnsureCameraMapArray(CVar.ALIGN_CAMERA_COUNT);

            for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
            {
                strSection = String.Format("CAMERA{0}", cam);

                CVar.ALIGN_CAM_LIGHT_CONTROLLER_INDEX[cam] = ReadInt(strSection, "ControllerIndex", CVar.ALIGN_CAM_LIGHT_CONTROLLER_INDEX[cam]);
                CVar.ALIGN_CAM_SPOT_LIGHT_CHANNEL[cam] = ReadInt(strSection, "SpotChannel", CVar.ALIGN_CAM_SPOT_LIGHT_CHANNEL[cam]);
                CVar.ALIGN_CAM_RING_LIGHT_CHANNEL[cam] = ReadInt(strSection, "RingChannel", CVar.ALIGN_CAM_RING_LIGHT_CHANNEL[cam]);
            }
        }

        public bool ReadCameraLight(int nCamNo, out int nSpotValue, out int nRingValue)
        {
            bool bSpotOn = false;
            bool bRingOn = false;

            return ReadCameraLight(nCamNo, out nSpotValue, out bSpotOn, out nRingValue, out bRingOn);
        }

        public bool ReadCameraLight(int nCamNo, out int nSpotValue, out bool bSpotOn, out int nRingValue, out bool bRingOn)
        {
            nSpotValue = 0;
            nRingValue = 0;
            bSpotOn = false;
            bRingOn = false;

            try
            {
                EnsureDefault();

                string strSection = String.Format("CAMERA{0}", nCamNo);

                nSpotValue = CVar.LimitLightValue(ReadInt(strSection, "SpotLight", 0));
                bSpotOn = ReadBool(strSection, "SpotLightOn", false);

                nRingValue = CVar.LimitLightValue(ReadInt(strSection, "RingLight", 0));
                bRingOn = ReadBool(strSection, "RingLightOn", false);

                return true;
            }
            catch
            {
                nSpotValue = 0;
                nRingValue = 0;
                bSpotOn = false;
                bRingOn = false;
                return false;
            }
        }

        public bool ReadControllerChannel(int nControllerIndex, int nChannel, out int nValue, out bool bOnOff)
        {
            nValue = 0;
            bOnOff = false;

            try
            {
                EnsureDefault();

                string strSection = String.Format("CONTROLLER{0}", nControllerIndex);

                nValue = CVar.LimitLightValue(ReadInt(strSection, String.Format("CH{0}_VALUE", nChannel), 0));
                bOnOff = ReadBool(strSection, String.Format("CH{0}_ONOFF", nChannel), false);

                return true;
            }
            catch
            {
                nValue = 0;
                bOnOff = false;
                return false;
            }
        }

        public bool SaveControllerChannel(int nControllerIndex, int nChannel, int nValue, bool bOnOff)
        {
            try
            {
                EnsureDefault();

                if (nControllerIndex < 0) return false;
                if (nChannel <= 0) return false;
                if (nChannel > CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER) return false;

                nValue = CVar.LimitLightValue(nValue);

                string strSection = String.Format("CONTROLLER{0}", nControllerIndex);

                WriteString(strSection, "IP", CVar.GetLightControlIP(nControllerIndex));
                WriteInt(strSection, "PORT", CVar.GetLightControlPort(nControllerIndex));

                WriteInt(strSection, String.Format("CH{0}_VALUE", nChannel), nValue);
                WriteBool(strSection, String.Format("CH{0}_ONOFF", nChannel), bOnOff);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SaveLightByControllerChannel(MainControl pMain, int nControllerIndex, int nChannel, int nValue, bool bOnOff)
        {
            bool bRet = true;

            try
            {
                EnsureDefault();

                nValue = CVar.LimitLightValue(nValue);

                if (!SaveControllerChannel(nControllerIndex, nChannel, nValue, bOnOff))
                    bRet = false;

                int nCamNo = -1;
                bool bSpot = false;

                if (GetCameraByControllerChannel(nControllerIndex, nChannel, out nCamNo, out bSpot))
                {
                    int nSpotValue = 0;
                    int nRingValue = 0;
                    bool bSpotOn = false;
                    bool bRingOn = false;

                    ReadCameraLight(nCamNo, out nSpotValue, out bSpotOn, out nRingValue, out bRingOn);

                    if (bSpot)
                    {
                        nSpotValue = nValue;
                        bSpotOn = bOnOff;
                    }
                    else
                    {
                        nRingValue = nValue;
                        bRingOn = bOnOff;
                    }

                    if (!SaveCameraLight(pMain, nCamNo, nSpotValue, bSpotOn, nRingValue, bRingOn, false))
                        bRet = false;
                }
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        private bool GetCameraByControllerChannel(int nControllerIndex, int nChannel, out int nCamNo, out bool bSpot)
        {
            nCamNo = -1;
            bSpot = false;

            try
            {
                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nMapController = -1;
                    int nSpotChannel = -1;
                    int nRingChannel = -1;

                    if (!CVar.GetAlignCameraLightMap(cam, out nMapController, out nSpotChannel, out nRingChannel))
                        continue;

                    if (nMapController != nControllerIndex)
                        continue;

                    if (nSpotChannel == nChannel)
                    {
                        nCamNo = cam;
                        bSpot = true;
                        return true;
                    }

                    if (nRingChannel == nChannel)
                    {
                        nCamNo = cam;
                        bSpot = false;
                        return true;
                    }
                }
            }
            catch
            {
            }

            return false;
        }

        public bool SaveCameraLight(MainControl pMain, int nCamNo, int nSpotValue, int nRingValue)
        {
            bool bSpotOn = nSpotValue > 0;
            bool bRingOn = nRingValue > 0;

            return SaveCameraLight(pMain, nCamNo, nSpotValue, bSpotOn, nRingValue, bRingOn, true);
        }

        public bool SaveCameraLight(MainControl pMain, int nCamNo, int nSpotValue, bool bSpotOn, int nRingValue, bool bRingOn)
        {
            return SaveCameraLight(pMain, nCamNo, nSpotValue, bSpotOn, nRingValue, bRingOn, true);
        }

        public bool SaveCameraLight(MainControl pMain, int nCamNo, int nSpotValue, bool bSpotOn, int nRingValue, bool bRingOn, bool bSaveControllerChannel)
        {
            try
            {
                EnsureDefault();

                int nControllerIndex = -1;
                int nSpotChannel = -1;
                int nRingChannel = -1;
                string strSection = "";

                nSpotValue = CVar.LimitLightValue(nSpotValue);
                nRingValue = CVar.LimitLightValue(nRingValue);

                if (!CVar.GetAlignCameraLightMap(nCamNo, out nControllerIndex, out nSpotChannel, out nRingChannel))
                    return false;

                strSection = String.Format("CAMERA{0}", nCamNo);

                WriteInt(strSection, "ControllerIndex", nControllerIndex);
                WriteInt(strSection, "SpotChannel", nSpotChannel);
                WriteInt(strSection, "RingChannel", nRingChannel);

                WriteInt(strSection, "SpotLight", nSpotValue);
                WriteBool(strSection, "SpotLightOn", bSpotOn);

                WriteInt(strSection, "RingLight", nRingValue);
                WriteBool(strSection, "RingLightOn", bRingOn);

                if (bSaveControllerChannel)
                {
                    SaveControllerChannel(nControllerIndex, nSpotChannel, nSpotValue, bSpotOn);
                    SaveControllerChannel(nControllerIndex, nRingChannel, nRingValue, bRingOn);
                }

                if (pMain != null && pMain.cAlignLight != null)
                {
                    if (nControllerIndex >= 0 && nControllerIndex < pMain.cAlignLight.Length)
                    {
                        if (pMain.cAlignLight[nControllerIndex] != null)
                        {
                            pMain.cAlignLight[nControllerIndex].SetCachedLightValueNoSave(nSpotChannel, nSpotValue);
                            pMain.cAlignLight[nControllerIndex].SetCachedLightValueNoSave(nRingChannel, nRingValue);
                            pMain.cAlignLight[nControllerIndex].SetCachedLightOnOffNoSave(nSpotChannel, bSpotOn);
                            pMain.cAlignLight[nControllerIndex].SetCachedLightOnOffNoSave(nRingChannel, bRingOn);
                        }
                    }
                }

                MirrorCameraIni(nCamNo, nSpotValue, nRingValue);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void MirrorCameraIni(int nCamNo, int nSpotValue, int nRingValue)
        {
            try
            {
                if (!CVar.LIGHT_PARAM_MIRROR_CAMERA_INI) return;
                if (String.IsNullOrEmpty(CVar.PathVariable.CAMERA_INI)) return;

                string strSection = String.Format("CAMERA{0}", nCamNo);

                cFileIni.Set(strSection, "SpotLight", nSpotValue.ToString(), CVar.PathVariable.CAMERA_INI, false);
                cFileIni.Set(strSection, "RingLight", nRingValue.ToString(), CVar.PathVariable.CAMERA_INI, false);
            }
            catch
            {
            }
        }

        public void LoadSavedLightToCameraObject(MainControl pMain)
        {
            try
            {
                EnsureDefault();

                if (pMain == null) return;
                if (pMain.fAlign == null) return;
                if (pMain.fAlign.Camera == null) return;

                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nSpot = 0;
                    int nRing = 0;
                    bool bSpotOn = false;
                    bool bRingOn = false;

                    ReadCameraLight(cam, out nSpot, out bSpotOn, out nRing, out bRingOn);

                    if ((cam - 1) >= 0 && (cam - 1) < pMain.fAlign.Camera.Length)
                    {
                        if (pMain.fAlign.Camera[cam - 1] != null)
                        {
                            pMain.fAlign.Camera[cam - 1].ACamera.SpotLight = nSpot;
                            pMain.fAlign.Camera[cam - 1].ACamera.RingLight = nRing;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        public bool ApplySavedCameraLightToController(MainControl pMain, bool bSendToController)
        {
            bool bRet = true;

            try
            {
                if (pMain == null) return false;
                if (pMain.cAlignLight == null) return false;

                LoadSystemSettingFromIni();

                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nControllerIndex = -1;
                    int nSpotChannel = -1;
                    int nRingChannel = -1;

                    int nSpotValue = 0;
                    int nRingValue = 0;
                    bool bSpotOn = false;
                    bool bRingOn = false;

                    if (!CVar.GetAlignCameraLightMap(cam, out nControllerIndex, out nSpotChannel, out nRingChannel))
                    {
                        bRet = false;
                        continue;
                    }

                    if (nControllerIndex < 0 || nControllerIndex >= pMain.cAlignLight.Length)
                    {
                        bRet = false;
                        continue;
                    }

                    if (pMain.cAlignLight[nControllerIndex] == null)
                    {
                        bRet = false;
                        continue;
                    }

                    ReadCameraLight(cam, out nSpotValue, out bSpotOn, out nRingValue, out bRingOn);

                    pMain.cAlignLight[nControllerIndex].SetCachedLightValueNoSave(nSpotChannel, nSpotValue);
                    pMain.cAlignLight[nControllerIndex].SetCachedLightValueNoSave(nRingChannel, nRingValue);

                    pMain.cAlignLight[nControllerIndex].SetCachedLightOnOffNoSave(nSpotChannel, bSpotOn);
                    pMain.cAlignLight[nControllerIndex].SetCachedLightOnOffNoSave(nRingChannel, bRingOn);

                    if (bSendToController)
                    {
                        if (!pMain.cAlignLight[nControllerIndex].SetLightValue(nSpotChannel, nSpotValue))
                            bRet = false;

                        if (!pMain.cAlignLight[nControllerIndex].SetLightOnOff(bSpotOn, nSpotChannel))
                            bRet = false;

                        if (!pMain.cAlignLight[nControllerIndex].SetLightValue(nRingChannel, nRingValue))
                            bRet = false;

                        if (!pMain.cAlignLight[nControllerIndex].SetLightOnOff(bRingOn, nRingChannel))
                            bRet = false;
                    }
                }
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        public bool ApplySavedCameraLightForAutoProcess(MainControl pMain, bool bLightOn, bool bSendToController)
        {
            bool bRet = true;

            try
            {
                if (pMain == null) return false;
                if (pMain.cAlignLight == null) return false;

                EnsureDefault();

                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nControllerIndex = -1;
                    int nSpotChannel = -1;
                    int nRingChannel = -1;

                    int nSpotValue = 0;
                    int nRingValue = 0;
                    bool bSpotSavedOn = false;
                    bool bRingSavedOn = false;

                    if (!CVar.GetAlignCameraLightMap(cam, out nControllerIndex, out nSpotChannel, out nRingChannel))
                    {
                        bRet = false;
                        continue;
                    }

                    if (nControllerIndex < 0 || nControllerIndex >= pMain.cAlignLight.Length)
                    {
                        bRet = false;
                        continue;
                    }

                    if (pMain.cAlignLight[nControllerIndex] == null)
                    {
                        bRet = false;
                        continue;
                    }

                    ReadCameraLight(cam, out nSpotValue, out bSpotSavedOn, out nRingValue, out bRingSavedOn);

                    if (!ApplyOneChannelForAutoProcess(pMain, nControllerIndex, nSpotChannel, nSpotValue, bSpotSavedOn, bLightOn, bSendToController))
                        bRet = false;

                    if (!ApplyOneChannelForAutoProcess(pMain, nControllerIndex, nRingChannel, nRingValue, bRingSavedOn, bLightOn, bSendToController))
                        bRet = false;
                }
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        private bool ApplyOneChannelForAutoProcess(MainControl pMain, int nControllerIndex, int nChannel, int nValue, bool bSavedOn, bool bLightOn, bool bSendToController)
        {
            bool bRet = true;

            try
            {
                if (pMain == null) return false;
                if (pMain.cAlignLight == null) return false;

                if (nControllerIndex < 0 || nControllerIndex >= pMain.cAlignLight.Length)
                    return false;

                if (pMain.cAlignLight[nControllerIndex] == null)
                    return false;

                if (nChannel <= 0 || nChannel > CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER)
                    return false;

                nValue = CVar.LimitLightValue(nValue);

                bool bRuntimeOn = false;

                if (bLightOn)
                    bRuntimeOn = (bSavedOn && nValue > CVar.LIGHT_CONTROL_VALUE_MIN);
                else
                    bRuntimeOn = false;

                pMain.cAlignLight[nControllerIndex].SetCachedLightValueNoSave(nChannel, nValue);
                pMain.cAlignLight[nControllerIndex].SetCachedLightOnOffNoSave(nChannel, bRuntimeOn);

                if (bSendToController)
                {
                    if (bLightOn)
                    {
                        if (!pMain.cAlignLight[nControllerIndex].SetLightValueNoSave(nChannel, nValue))
                            bRet = false;

                        if (!pMain.cAlignLight[nControllerIndex].SetLightOnOffNoSave(bRuntimeOn, nChannel))
                            bRet = false;
                    }
                    else
                    {
                        if (!pMain.cAlignLight[nControllerIndex].SetLightOnOffNoSave(false, nChannel))
                            bRet = false;
                    }
                }
            }
            catch
            {
                bRet = false;
            }

            return bRet;
        }

        public void SaveAllFromCurrentCache(MainControl pMain)
        {
            try
            {
                EnsureDefault();

                if (pMain == null) return;
                if (pMain.cAlignLight == null) return;

                for (int cam = 1; cam <= CVar.ALIGN_CAMERA_COUNT; cam++)
                {
                    int nControllerIndex = -1;
                    int nSpotChannel = -1;
                    int nRingChannel = -1;

                    if (!CVar.GetAlignCameraLightMap(cam, out nControllerIndex, out nSpotChannel, out nRingChannel))
                        continue;

                    if (nControllerIndex < 0 || nControllerIndex >= pMain.cAlignLight.Length)
                        continue;

                    if (pMain.cAlignLight[nControllerIndex] == null)
                        continue;

                    int nSpotValue = pMain.cAlignLight[nControllerIndex].GetCachedLightValue(nSpotChannel);
                    bool bSpotOn = pMain.cAlignLight[nControllerIndex].GetCachedLightOnOff(nSpotChannel);

                    int nRingValue = pMain.cAlignLight[nControllerIndex].GetCachedLightValue(nRingChannel);
                    bool bRingOn = pMain.cAlignLight[nControllerIndex].GetCachedLightOnOff(nRingChannel);

                    SaveCameraLight(pMain, cam, nSpotValue, bSpotOn, nRingValue, bRingOn, true);
                }
            }
            catch
            {
            }
        }
    }
}