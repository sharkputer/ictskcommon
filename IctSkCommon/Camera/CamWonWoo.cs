using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Camera
{
    public class CamWonWoo : CameraBase
    {
        public CamWonWoo() : base()
        {
            Maker = CameraMaker.WonWoo;
        }

        public override void Start()
        {

        }

        public override void Stop()
        {

        }

        public override String GetSnapshotUrl()
        {
            return $"http://{IP}:{Port}/cgi-bin/GetImage.cgi?USER={UserID}&PWD={UserPwd}&InputNumber=1";
        }
        public override void GetSnapshot(string filepath)
        {
        }
        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            //if (sType == VideoStreamType.MainStream)
            //{
            //    return $"rtsp://{IP}:{StreamPort}/stream1";
            //}
            //else if (sType == VideoStreamType.SubStream)
            //{
            //    return $"rtsp://{IP}:{StreamPort}/stream2";
            //}
            //return "";

            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{StreamPort}/AVStream1_1";
            }
            else if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{StreamPort}/AVStream1_2";
            }
            return "";
        }
        public override string GetPTZPosition(bool bSecurity, string nPTZKey)
        {
            //결과 파싱 부분 확인 필요
            string Ret = String.Empty;
            try
            {
                string strUri = $@"http://{IP}";
                strUri += String.Format("/api/ptz.cgi?PTZNumber=1&GetPTZPosition=do");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strUri);
                request.Credentials = new NetworkCredential(UserID, UserPwd);

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        string Result = streamReader.ReadToEnd();

                        string[] spliter = Result.ToString().Split('=');
                        spliter = spliter[1].Split(',');
                        double a = double.Parse(spliter[0]) * 10000;
                        double b = double.Parse(spliter[1]) * 10000;
                        double c = double.Parse(spliter[2]) * 10000;

                        int pan = (int)a, tilt = (int)b, zoom = (int)c;

                        Ret = String.Format("{0},{1},{2}", pan, tilt, zoom);
                    }
                }

                response.Close();
                response.Dispose();
            }
            catch (Exception ex)
            {
                LogFile.WriteLog("[SendPtzCommand] Exception ==> " + ex.Message);
                return Ret;
            }

            return Ret;
        }
        public override string MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6, bool bSecurity, string nPTZKey)
        {
            //전체 다 수정 필요
            string strRet = $@"http://{IP}";
            string strPanTiltCmd = "";
            string strDir = String.Empty;
            string strZoomCmd = String.Empty;

            int panSpeed = 0, tiltSpeed = 0, zoomSpeed = 0, focusSpeed = 0;


            switch (cmd)
            {
                case PTZCommand.PTZ_LeftUp:
                case PTZCommand.PTZ_Up:
                case PTZCommand.PTZ_RightUp:
                case PTZCommand.PTZ_Left:
                case PTZCommand.PTZ_Right:
                case PTZCommand.PTZ_LeftDown:
                case PTZCommand.PTZ_Down:
                case PTZCommand.PTZ_RightDown:
                    {
                        if (nV1 != 0 && nV2 != 0)
                        {
                            //both
                            panSpeed = nV1;
                            tiltSpeed = nV2;
                            strPanTiltCmd = String.Format("&TiltSpeed={0}&PanSpeed={1}", -panSpeed, -tiltSpeed);
                        }
                        else if (nV1 != 0)
                        {
                            // Pan Move
                            panSpeed = nV1;
                            strPanTiltCmd = String.Format("&PanSpeed={0}", panSpeed);
                        }
                        else if (nV2 != 0)
                        {
                            // Tilt Move
                            tiltSpeed = nV2;
                            strPanTiltCmd = String.Format("&TiltSpeed={0}", tiltSpeed);
                        }

                        strRet += String.Format("/api/ptz.cgi?PTZNumber=1{0}{1}", strPanTiltCmd, strZoomCmd);
                    }
                    break;
                case PTZCommand.PTZ_ZoomIn:
                case PTZCommand.PTZ_ZoomOut:
                    {
                        if (nV1 != 0)
                        {
                            // Zoom Move
                            zoomSpeed = nV1;
                            strPanTiltCmd = String.Format("&ZoomSpeed={0}", zoomSpeed);
                        }

                        strRet += String.Format("/api/ptz.cgi?PTZNumber=1{0}{1}", strPanTiltCmd, strZoomCmd);
                    }
                    break;
                case PTZCommand.PTZ_PresetGo:
                    {
                        //strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_PRESETGOTO={0}", nV1);
                    }
                    break;
                case PTZCommand.PTZ_PresetSet:
                    {
                        //strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_PRESETSET={0}", nV1);
                    }
                    break;
                case PTZCommand.PTZ_PresetClear:
                    {
                        //strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_PRESETCLR={0}", nV1);
                    }
                    break;
                case PTZCommand.PTZ_FocusFar:
                case PTZCommand.PTZ_FocusNear:
                    {
                        //if (nV1 != 0)
                        //{
                        //    // Focus Move
                        //    focusSpeed = nV1 / 10;

                        //    if (focusSpeed < 0)
                        //        strDir = "focusfar";
                        //    else
                        //        strDir = "focusnear";

                        //    strPanTiltCmd = String.Format("&PTZ_MOVE={0},{1}", strDir, Math.Abs(focusSpeed));
                        //}

                        //strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_TIMEOUT=3000{0}{1}", strPanTiltCmd, strZoomCmd);
                    }
                    break;

                case PTZCommand.PTZ_AreaZoom:
                    {
                        // 드래그줌
                        int rl = GetCenter(nV1, nV3);
                        int rt = GetCenter(nV2, nV4);
                        int rr = GetCenter(nV1, nV5) - rl;
                        int rb = GetCenter(nV2, nV6) - rt;

                        strRet += String.Format("/api/ptz.cgi?PTZNumber=1&ZoomBox={0},{1},{2},{3}", rl, rt, rr, rb);
                    }
                    break;
                case PTZCommand.PTZ_Centering:
                    {
                        // 센터링
                        int nX = GetCenter(nV1, nV3);
                        int nY = GetCenter(nV2, nV4);

                        strRet += String.Format("/api/ptz.cgi?PTZNumber=1&CenterOnClick={0},{1}", nX, nY);
                    }
                    break;
                case PTZCommand.PTZ_AbsoluteMove:
                    {

                        // 절대값 이동
                        float fp = (float)nV1 / 10000.0f;
                        float ft = (float)nV2 / 10000.0f;
                        float fz = (float)nV3 / 10000.0f;
                        strRet += String.Format("/api/ptz.cgi?PTZNumber=2&GotoAbsolutePosition={0},{1},{2}", fp, ft, fz);
                    }
                    break;
                case PTZCommand.PTZ_Stop:
                default:
                    {
                        strRet += String.Format("/api/ptz.cgi?PTZNumber=1&PanSpeed=0&TiltSpeed=0&ZoomSpeed=0");
                    }
                    break;
            }
            return strRet;
        }
        private int GetCenter(int nWidth, int nX)
        {
            return (100 * nX) / nWidth;
        }
    }
}
