using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.Http.Headers;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace IctSkCommon.Camera
{
    class CamHoneywell : CameraBase
    {
        public CamHoneywell() : base()
        {
            Maker = CameraMaker.Honeywell;
            System.Net.ServicePointManager.Expect100Continue = false;
        }

        public override void Start()
        {
        }

        public override void Stop()
        {

        }

        public override string GetPTZPosition()
        {
            string Ret = String.Empty;
            return Ret;
        }

        public void login()
        {
        }
        public void logout()
        {
            //if (m_lUserID >= 0)
            //{
            //    CHCNetSDK.NET_DVR_Logout(m_lUserID);
            //    m_lUserID = -1;
            //}
        }

        public override async void SendPtzCommand(PTZCommand cmd,
            int nV1 = 0, int nV2 = 0, int nV3 = 0, int nV4 = 0, int nV5 = 0, int nV6 = 0)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    byte[] data = MakePtzUri(cmd, nV1, nV2, nV3, nV4, nV5, nV6);
                    String strUri = $"http://{IP}/cgi-bin/uartctrl";
                    // ByteArrayContent를 사용하여 HTTP 본문에 바이너리 데이터 포함
                    using (var content = new ByteArrayContent(data))
                    {
                        // 'Content-Type' 헤더를 'application/octet-stream'으로 설정
                        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                        // POST 요청 보내기
                        var response = await client.PostAsync(strUri, content);

                        // 응답 상태 코드와 내용 출력
                        Console.WriteLine($"Status Code: {response.StatusCode}");
                        Console.WriteLine($"Response: {await response.Content.ReadAsStringAsync()}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.WriteLog("[SendPtzCommand] Exception ==> " + ex.Message);
                return;
            }

            return;
        }

        const byte MAX_SPEED = 0x3F;
        float speedPercent = MAX_SPEED / 70f;

        public new byte[] MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6)
        {
            //nv1 = 이동속도 = 30~100
            //카메라 이동속도 = 0~63(0x3F)

            byte[] data = null;
            int PanSpeed, TiltSpeed, cs;
            switch (cmd)
            {
                case PTZCommand.PTZ_Up:
                    //0x10, 0xFF, 0x01, 0x00, 0x08, 0x00, SPEED, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x08, 0x00, 0, 0 };

                    //속도
                    TiltSpeed = (int)((nV2 - 30) * speedPercent);
                    data[6] = Convert.ToByte(TiltSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_Down:
                    //0x10, 0xFF, 0x01, 0x00, 0x10, 0x00, SPEED, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x10, 0x00, 0, 0 };

                    //속도
                    TiltSpeed = (int)((-nV2 - 30) * speedPercent);
                    data[6] = Convert.ToByte(TiltSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_Left:
                    //0x10, 0xFF, 0x01, 0x00, 0x04, SPEED, 0x00, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x04, 0, 0x00, 0 };

                    //속도
                    PanSpeed = (int)((-nV1 - 30) * speedPercent);
                    data[5] = Convert.ToByte(PanSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_Right:
                    //0x10, 0xFF, 0x01, 0x00, 0x02, SPEED, 0x00, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x02, 0, 0x00, 0 };

                    //속도
                    PanSpeed = (int)((nV1 - 30) * speedPercent);
                    data[5] = Convert.ToByte(PanSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;

                case PTZCommand.PTZ_Stop:
                    //0x10, 0xFF, 0x01, 0x00, 0x00, 0x00, 0x00, CS 
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x00, 0x00, 0x00, 0x01 };
                    break;

                case PTZCommand.PTZ_LeftUp:
                    //0x10, 0xFF, 0x01, 0x00, 0x0C, PAN SPEED, TILT SPEED, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x0C, 0, 0, 0 };

                    //속도
                    PanSpeed = (int)((-nV1 - 30) * speedPercent);
                    data[5] = Convert.ToByte(PanSpeed.ToString("X"), 16);
                    TiltSpeed = (int)((nV2 - 30) * speedPercent);
                    data[6] = Convert.ToByte(TiltSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_RightUp:
                    //0x10, 0xFF, 0x01, 0x00, 0x0A, PAN SPEED, TILT SPEED, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x0A, 0, 0, 0 };

                    //속도
                    PanSpeed = (int)((nV1 - 30) * speedPercent);
                    data[5] = Convert.ToByte(PanSpeed.ToString("X"), 16);
                    TiltSpeed = (int)((nV2 - 30) * speedPercent);
                    data[6] = Convert.ToByte(TiltSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_LeftDown:
                    //0x10, 0xFF, 0x01, 0x00, 0x14, PAN SPEED, TILT SPEED, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x14, 0, 0, 0 };

                    //속도
                    PanSpeed = (int)((-nV1 - 30) * speedPercent);
                    data[5] = Convert.ToByte(PanSpeed.ToString("X"), 16);
                    TiltSpeed = (int)((-nV2 - 30) * speedPercent);
                    data[6] = Convert.ToByte(TiltSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_RightDown:
                    //0x10, 0xFF, 0x01, 0x00, 0x12, PAN SPEED, TILT SPEED, CS
                    data = new byte[] { 0x10, 0xFF, 0x01, 0x00, 0x12, 0, 0, 0 };

                    //속도
                    PanSpeed = (int)((nV1 - 30) * speedPercent);
                    data[5] = Convert.ToByte(PanSpeed.ToString("X"), 16);
                    TiltSpeed = (int)((-nV2 - 30) * speedPercent);
                    data[6] = Convert.ToByte(TiltSpeed.ToString("X"), 16);

                    //CheckSum
                    cs = Calc_CheckSum(data);
                    data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    break;

                case PTZCommand.PTZ_ZoomIn:
                    //0x50, 0xFF, 0x01, 0x00, 0x20, 0x00, 0xFF, CS
                    data = new byte[] { 0x50, 0xFF, 0x01, 0x00, 0x20, 0x00, 0x2e, 0x00 };

                    //CheckSum
                    //data[6] = Convert.ToByte(nV2.ToString("X"), 16);
                    //cs = Calc_CheckSum(data);
                    //data[7] = Convert.ToByte(cs.ToString("X"), 16);
                    //data[7] = (byte)(cs & 0xFF);
                    //data[7] = (byte)(cs);
                    break;
                case PTZCommand.PTZ_ZoomOut:
                    //0x50, 0xFF, 0x01, 0x00, 0x40, 0x00, 0xFF, CS
                    data = new byte[] { 0x50, 0xFF, 0x01, 0x00, 0x40, 0x00, 0x2e, 0 };
                    //data[7] = Convert.ToByte(nV2.ToString("X"), 16);
                    break;
                case PTZCommand.PTZ_Focus:
                    break;
                case PTZCommand.PTZ_FocusNear:
                    break;
                case PTZCommand.PTZ_FocusFar:
                    break;
                case PTZCommand.PTZ_PresetGo:
                    break;
                case PTZCommand.PTZ_PresetSet:
                    break;
                case PTZCommand.PTZ_PresetClear:
                    break;
                case PTZCommand.PTZ_Centering:
                    //0x4D, 0xFF, 0x01, X좌표(HIGH), X좌표(LOW), Y좌표(HIGH), Y좌표(LOW), SPEED(HIGH), SPEED(LOW)
                    data = new byte[] { 0x4D, 0xFF, 0x01, 0, 0, 0, 0, 0, 0 };

                    data[3] = Convert.ToByte(((char)GetCenter(nV1, nV2) & 0xFF00) >> 8);
                    data[4] = Convert.ToByte(((char)GetCenter(nV1, nV2) & 0x00FF) >> 0);
                    data[5] = Convert.ToByte(((char)GetCenter(nV2, nV4) & 0xFF00) >> 8);
                    data[6] = Convert.ToByte(((char)GetCenter(nV2, nV4) & 0x00FF) >> 0);

                    data[7] = Convert.ToByte(((char)MAX_SPEED & 0xFF00) >> 8);
                    data[8] = Convert.ToByte(((char)MAX_SPEED & 0x00FF) >> 0);
                    break;
                case PTZCommand.PTZ_AreaZoom:
                    data = new byte[] { 0x4F, 0xFF, 0x01, //0x4F, 0xFF, 0x01,
                        0, 0, 0, 0, //중심X좌표(HIGH), 중심X좌표(LOW), 중심Y좌표(HIGH), 중심Y좌표(LOW), 
                        0, 0, //SPEED(HIGH), SPEED(LOW),
                        0, 0, 0, 0,//가로비율(TOP), 가로비율(HIGH), 가로비율(MIDDLE), 가로비율(LOW), 
                        0, 0, 0, 0//세로비율(TOP), 세로비율(HIGH), 세로비율(MIDDLE), 세로비율(LOW)
                    };

                    //(nV3 + ((nV5 - nV3) / 2f)) = (left + ((right - left) / 2f)) = 영역의 중앙 X 좌표
                    //(int)(((left + ((right - left) / 2f)) / (float)nV1) * 100);
                    int CenX = (int)(((nV3 + ((nV5 - nV3) / 2f)) / (float)nV1) * 100);
                    int CenY = (int)(((nV4 + ((nV6 - nV4) / 2f)) / (float)nV2) * 100);

                    data[3] = Convert.ToByte(((char)CenX & 0xFF00) >> 8);
                    data[4] = Convert.ToByte(((char)CenX & 0x00FF) >> 0);
                    data[5] = Convert.ToByte(((char)CenY & 0xFF00) >> 8);
                    data[6] = Convert.ToByte(((char)CenY & 0x00FF) >> 0);

                    data[7] = Convert.ToByte(((char)MAX_SPEED & 0xFF00) >> 8);
                    data[8] = Convert.ToByte(((char)MAX_SPEED & 0x00FF) >> 0);

                    float dZoomX = (nV5 - nV3) / (float)nV1;
                    float dZoomY = (nV6 - nV4) / (float)nV2;
                    Buffer.BlockCopy(BitConverter.GetBytes(dZoomX), 0, data, 9, sizeof(float));
                    Buffer.BlockCopy(BitConverter.GetBytes(dZoomY), 0, data, 13, sizeof(float));
                    break;
                case PTZCommand.PTZ_AbsoluteMove:
                    break;
                case PTZCommand.PTZ_Position:
                    break;
                case PTZCommand.PTZ_Iris:
                    break;
            }

            return data;
        }

        public int Calc_CheckSum(byte[] data, int start = 3, int end = 7)
        {
            if (start >= end || data.Length < end)
                return 0;

            int cs = 0;
            for (int i = start - 1; i < end; i++)
            {
                cs += data[i];
            }
            return (cs & 0xFF);
        }

        private int GetCenter(int nWidth, int nPos)
        {
            return (int)(nPos / (nWidth / 100f));
        }

        public override String GetSnapshotUrl()
        {
            return $"hik";
        }
        public override void GetSnapshot(string filepath) { }
        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:554/live1.sdp";
            }
            else if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:554/live2.sdp";
            }

            return "";
        }

    }
}
