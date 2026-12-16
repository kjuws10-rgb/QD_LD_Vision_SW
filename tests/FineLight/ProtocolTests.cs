using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Obj_Global;
using SLD_ALIGN_SW;

// 빌드된 실제 클래스를 검사하며 프로그램 Main과 UI 생성자는 호출하지 않는다.
internal static class ProtocolTests
{
    private static int checks;
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        checks++;
    }

    private static byte[] Frame(string body)
    {
        return Encoding.ASCII.GetBytes("\x02" + body + "\x03");
    }

    private static void Expect(NetworkStream stream, byte[] expected, string name)
    {
        byte[] actual = new byte[expected.Length];
        int offset = 0;
        while (offset < actual.Length)
        {
            int count = stream.Read(actual, offset, actual.Length - offset);
            if (count == 0) throw new Exception(name + ": socket closed");
            offset += count;
        }
        Check(BitConverter.ToString(actual) == BitConverter.ToString(expected),
            name + ": expected " + BitConverter.ToString(expected) + ", got " + BitConverter.ToString(actual));
        Thread.Sleep(15);
        Check(!stream.DataAvailable, name + ": unexpected extra bytes");
    }

    private static void Pump(CAlignLight light, int milliseconds)
    {
        Stopwatch watch = Stopwatch.StartNew();
        do { light.Run(); Thread.Sleep(5); } while (watch.ElapsedMilliseconds < milliseconds);
    }

    private static void Receive(CAlignLight light, NetworkStream stream, byte[] bytes)
    {
        stream.Write(bytes, 0, bytes.Length);
        Pump(light, 100);
    }

    private static void Configure(int port)
    {
        CVar.LIGHT_CONTROL_IP_0 = "127.0.0.1";
        CVar.LIGHT_CONTROL_IP_1 = "127.0.0.1";
        CVar.LIGHT_CONTROL_PORT_0 = port;
        CVar.LIGHT_CONTROL_PORT_1 = port;
        CVar.LIGHT_CONTROL_COUNT = 2;
        CVar.LIGHT_CONTROL_CHANNEL_PER_CONTROLLER = 4;
        CVar.LIGHT_CONTROL_VALUE_MIN = 0;
        CVar.LIGHT_CONTROL_VALUE_MAX = 255;
        CVar.LIGHT_CONTROL_ENABLE = true;
        CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET = false;
        CVar.LIGHT_PARAM_MIRROR_CAMERA_INI = false;
        CVar.LIGHT_PARAM_PATH = AppDomain.CurrentDomain.BaseDirectory;
        CVar.LIGHT_PARAM_INI = Path.Combine(CVar.LIGHT_PARAM_PATH, "test-only.ini");
        CVar.PathVariable.SimulationMode = false;
    }

    private static void CheckSettings(CAlignLight light, NetworkStream stream)
    {
        // 저장값이 다른 현장 설정을 임시 폴더 안에서만 재현한다.
        string path = CVar.LIGHT_PARAM_INI;
        Check(!File.Exists(path), "protocol-only operations should not write settings");
        File.WriteAllText(path,
            "[CONTROLLER0]\r\nCH1_VALUE=21\r\nCH1_ONOFF=False\r\n" +
            "[CAMERA1]\r\nSpotLight=98\r\nSpotLightOn=True\r\n", Encoding.ASCII);
        var main = new MainControl(null);
        var store = new CLightParameterStore();
        main.cLightParam = store;
        main.cAlignLight[0] = light;
        light.pMain = main;
        CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET = true;

        Check(light.SetLightValue(1, 81), "manual brightness");
        Expect(stream, Frame("1081"), "QD value argument order");
        int value, ring;
        bool on, ringOn;
        Check(store.ReadCameraLight(1, out value, out on, out ring, out ringOn)
            && value == 81 && on, "camera power must survive a brightness edit");
        Check(store.ReadControllerChannel(0, 1, out value, out on)
            && value == 81 && !on, "controller power must survive a brightness edit");

        Receive(light, stream, Frame("1175"));
        Check(light.SetLightOnOff(true, 1), "manual ON");
        Expect(stream, Frame("11ON"), "manual ON");
        Check(store.ReadControllerChannel(0, 1, out value, out on)
            && value == 81 && on, "ON must not save the reported brightness");
        string saved = File.ReadAllText(path);
        Check(light.SetLightOnOffNoSave(false, 1), "transient OFF");
        Expect(stream, Frame("1OFF"), "transient OFF");
        Receive(light, stream, Frame("11OF"));
        Check(!light.GetCachedLightOnOff(1) && File.ReadAllText(path) == saved,
            "temporary OFF and return frames must not change saved power");
        CVar.LIGHT_PARAM_AUTO_SAVE_ON_SET = false;
    }

    private static void ConnectedTests(TcpListener listener)
    {
        CAlignLight light = new CAlignLight(null, 0);
        try
        {
            Check(listener.Pending(), "loopback connection");
            using (TcpClient peer = listener.AcceptTcpClient())
            using (NetworkStream stream = peer.GetStream())
            {
                peer.NoDelay = true;
                stream.ReadTimeout = 3000;
                stream.WriteTimeout = 3000;
                Check(light.CommStatus, "connected status");
                int[] values = { -7, 0, 1, 9, 10, 99, 100, 255, 999 };
                foreach (int value in values)
                {
                    Check(light.SetLightData(value, 1), "value send");
                    int clamped = Math.Max(0, Math.Min(255, value));
                    Expect(stream, Frame("1" + clamped.ToString("D3")), "value " + value);
                    Check(light.nChLightValue(1) == clamped, "value cache " + value);
                    Check(!light.bChLightOnOff(1), "brightness must preserve OFF");
                }
                Check(light.SetLightOnOff(true, 1), "ON send");
                Expect(stream, Frame("11ON"), "ON");
                Check(light.SetLightValueNoSave(1, 0), "NoSave value send");
                Expect(stream, Frame("1000"), "NoSave zero");
                Check(light.bChLightOnOff(1), "zero brightness must preserve ON");
                Check(light.SetLightOnOffNoSave(false, 1), "OFF send");
                Expect(stream, Frame("1OFF"), "OFF");
                Check(!light.bChLightOnOff(1), "OFF cache");
                Check(light.GetLightData(1), "RET send");
                Expect(stream, Frame("1RET"), "RET");
                Check(light.GetLightOnOffData(1), "nRT send");
                Expect(stream, Frame("11RT"), "nRT");

                bool[] states = { true, false, true, false };
                Check(light.SetLightOnOffAllCh(states), "B send");
                Expect(stream, Frame("B1ON,2OF,3ON,4OF"), "B");
                int[] bulk = { 0, 1, 127, 255 };
                int[] priorValues = new int[4];
                for (int i = 0; i < 4; i++) priorValues[i] = light.nChLightValue(i + 1);
                for (int i = 0; i < 4; i++) light.SetLightAllChData(bulk[i], i + 1);
                Check(light.SetLightAllCh(), "A send");
                Expect(stream, Frame("A000,001,127,255"), "A");
                for (int i = 0; i < 4; i++)
                {
                    // A 송신은 요청만 전송하며 밝기 캐시는 장치 응답으로 갱신한다.
                    Check(light.nChLightValue(i + 1) == priorValues[i], "A send must preserve reported brightness");
                    Check(light.bChLightOnOff(i + 1) == states[i], "A must preserve ON/OFF");
                }
                foreach (int ch in new int[] { -1, 0, 5 })
                {
                    Check(!light.SetLightData(100, ch), "invalid value channel");
                    Check(!light.SetLightOnOff(true, ch), "invalid ON channel");
                    Check(!light.GetLightData(ch), "invalid RET channel");
                    Check(!light.GetLightOnOffData(ch), "invalid nRT channel");
                }
                Thread.Sleep(100);
                Check(!stream.DataAvailable, "invalid channels must not transmit");

                Receive(light, stream, new byte[] { 2, 6, 3 });
                Check(light.GetLastAckNak() == "ACK", "ACK parse");
                Receive(light, stream, new byte[] { 2, 21, 3 });
                Check(light.GetLastAckNak() == "NAK", "NAK parse");
                int prior = light.nChLightValue(2);
                Receive(light, stream, new byte[] { 2, (byte)'2', (byte)'1' });
                Check(light.nChLightValue(2) == prior, "partial packet must wait");
                Receive(light, stream, new byte[] { (byte)'2', (byte)'3', 3 });
                Check(light.nChLightValue(2) == 123, "split RX reassembly");
                Receive(light, stream, Encoding.ASCII.GetBytes("\x02" + "3007" + "\x03\x02" + "44ON" + "\x03"));
                Check(light.nChLightValue(3) == 7 && light.bChLightOnOff(4), "coalesced RX packets");
                Receive(light, stream, Frame("A011,022,033,044"));
                for (int i = 1; i <= 4; i++) Check(light.nChLightValue(i) == i * 11, "A RX cache");
                Receive(light, stream, Frame("B1OF,2ON,3OF,4ON"));
                for (int i = 1; i <= 4; i++) Check(light.bChLightOnOff(i) == (i % 2 == 0), "B RX cache");
                Receive(light, stream, Encoding.ASCII.GetBytes("noise\x02" + "5123" + "\x03\x02" + "1009" + "\x03"));
                Check(light.nChLightValue(1) == 9, "invalid RX channel and noise recovery");
                Receive(light, stream, Frame("1999"));
                Check(light.nChLightValue(1) == 9, "ignore out-of-range brightness");
                CheckSettings(light, stream);
            }
        }
        finally { light.DeInitialize(); }
    }

    private static void NoCommunication(TcpListener listener, bool simulation)
    {
        CVar.PathVariable.SimulationMode = simulation;
        CVar.LIGHT_CONTROL_ENABLE = simulation;
        CAlignLight light = new CAlignLight(null, 0);
        try
        {
            light.Connection(); light.SetLightData(42, 1); light.SetLightOnOff(true, 1);
            light.GetLightData(1); light.GetLightOnOffData(1); light.SetLightAllCh(); light.Run();
            Thread.Sleep(100);
            Check(!listener.Pending(), simulation ? "Simulation must never connect" : "disabled must never connect");
            Check(!light.CommStatus, "offline status");
        }
        finally { light.DeInitialize(); }
    }

    public static int Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        try
        {
            listener.Start();
            Configure(((IPEndPoint)listener.LocalEndpoint).Port);
            ConnectedTests(listener);
            NoCommunication(listener, true);
            NoCommunication(listener, false);
            Console.WriteLine("PASS: " + checks + " loopback checks; application Main never invoked.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine("FAIL: " + ex); return 1; }
        finally { listener.Stop(); }
    }
}
