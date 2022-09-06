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
    public class CamTruen : CameraBase
    {
        public CamTruen() : base()
        {
            Maker = CameraMaker.Truen;
        }

        public override void Start()
        {

        }

        public override void Stop()
        {

        }

        public override String GetSnapshotUrl()
        {
            return $"http://{IP}:{Port}/capture/ch1.jpg?quality=100";
        }
        public override void GetSnapshot(string filepath)
        {
        }
        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {   
            if(sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{StreamPort}/video1";
            }
            else if(sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{StreamPort}/video1s";
            }

            return "";
        }

        public override string GetPTZPosition()
        {
            string Ret = String.Empty;
            try
            {
                string strUri = $@"http://{IP}";
                strUri += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_GETPOSITION=0");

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

                        int pan  = Int32.Parse(spliter[0]);  
                        int tilt = Int32.Parse(spliter[1]);
                        int zoom = Int32.Parse(spliter[2]);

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

        public override string DoReboot()
        {
            string Ret = String.Empty;
            try
            {
                string strUri = $@"http://{IP}";
                strUri += String.Format("/httpapi/WriteParam?action=writeparam&SYS_REBOOT=0");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strUri);
                request.Credentials = new NetworkCredential(UserID, UserPwd);
                request.Timeout = 1000;
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                response.Close();
                response.Dispose();
                Ret = "Success";
            }
            catch (Exception ex)
            {
                LogFile.WriteLog("[DoReboot] Exception ==> " + ex.Message);
                Ret = "fail";
                return Ret;
            }

            return Ret;
        }

        public override string MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6)
        {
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
                            panSpeed = nV1 / 10;
                            tiltSpeed = nV2 / 10;

                            // 대각 방향
                            if (panSpeed < 0)
                                strDir = "left";
                            else
                                strDir = "right";

                            if (tiltSpeed < 0)
                                strDir += "down";
                            else
                                strDir += "up";

                            strPanTiltCmd = String.Format("&PTZ_MOVE={0},{1},{2}", strDir, Math.Abs(panSpeed), Math.Abs(tiltSpeed));
                        }
                        else if (nV1 != 0)
                        {
                            // Pan Move
                            panSpeed = nV1 / 10;

                            if (panSpeed < 0)
                                strDir = "left";
                            else
                                strDir = "right";

                            strPanTiltCmd = String.Format("&PTZ_MOVE={0},{1}", strDir, Math.Abs(panSpeed));
                        }
                        else if (nV2 != 0)
                        {
                            // Tilt Move
                            tiltSpeed = nV2 / 10;

                            if (tiltSpeed < 0)
                                strDir = "down";
                            else
                                strDir = "up";

                            strPanTiltCmd = String.Format("&PTZ_MOVE={0},{1}", strDir, Math.Abs(tiltSpeed));
                        }

                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_TIMEOUT=3000{0}{1}", strPanTiltCmd, strZoomCmd);
                    }
                    break;
                case PTZCommand.PTZ_ZoomIn:
                case PTZCommand.PTZ_ZoomOut:
                    {
                        if (nV1 != 0)
                        {
                            // Zoom Move
                            zoomSpeed = nV1 / 10;

                            if (zoomSpeed < 0)
                                strDir = "zoomout";
                            else
                                strDir = "zoomin";

                            strPanTiltCmd = String.Format("&PTZ_MOVE={0},{1}", strDir, Math.Abs(zoomSpeed));
                        }

                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_TIMEOUT=3000{0}{1}", strPanTiltCmd, strZoomCmd);
                    }
                    break;
                case PTZCommand.PTZ_PresetGo:
                    {
                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_PRESETGOTO={0}", nV1);
                    }
                    break;
                case PTZCommand.PTZ_PresetSet:
                    {
                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_PRESETSET={0}", nV1);
                    }
                    break;
                case PTZCommand.PTZ_PresetClear:
                    {
                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_PRESETCLR={0}", nV1);
                    }
                    break;
                case PTZCommand.PTZ_FocusFar:                    
                case PTZCommand.PTZ_FocusNear:
                    {
                        if (nV1 != 0)
                        {
                            // Focus Move
                            focusSpeed = nV1 / 10;

                            if (focusSpeed < 0)
                                strDir = "focusfar";
                            else
                                strDir = "focusnear";

                            strPanTiltCmd = String.Format("&PTZ_MOVE={0},{1}", strDir, Math.Abs(focusSpeed));
                        }

                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_TIMEOUT=3000{0}{1}", strPanTiltCmd, strZoomCmd);
                    }
                    break;

                case PTZCommand.PTZ_AreaZoom:
                    {
                        // 드래그줌
                        int rl = GetCenter(nV1, nV3);
                        int rt = GetCenter(nV2, nV4);
                        int rr = GetCenter(nV1, nV5);
                        int rb = GetCenter(nV2, nV6);

                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_DRAGZOOM={0},{1},{2},{3}", rl, rt, rr, rb);
                    }
                    break;
                case PTZCommand.PTZ_Centering:
                    {
                        // 센터링
                        int nX = GetCenter(nV1, nV3);
                        int nY = GetCenter(nV2, nV4);

                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_CENTERING={0},{1}", nX, nY);
                    }
                    break;
                case PTZCommand.PTZ_AbsoluteMove:
                    {
                        // 절대값 이동
                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_ABSOLUTEPOSITION={0},{1},{2},-1", nV1, nV2, nV3);
                    }
                    break;
                case PTZCommand.PTZ_Stop:                    
                default:
                    {
                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_TIMEOUT=3000&PTZ_MOVE=stop");
                    }
                    break;
            }

            /*if (bSecurity)
            {               
                int nIndex = strRet.IndexOf("&PTZ_CENTERING");

                if (nIndex > 0)
                {
                    // 센터링이냐?
                    // PTZ_KEY이 마지막 명령 전에 와야됨
                    // string strLeft  = strRet.Left(nIndex);
                    // string strRight = strRet.Mid(nIndex);
                    string strLeft = GetLeft(strRet, nIndex);
                    string strRight = GetMid(strRet, nIndex, strRet.Length - nIndex);

                    strRet = String.Format("{0}&PTZ_KEY={1}{2}", strLeft, nPTZKey, strRight);
                }
                else
                {
                    nIndex = strRet.IndexOf("&PTZ_DRAGZOOM");

                    if (nIndex > 0)
                    {
                        // 드래그줌이냐?
                        // PTZ_KEY이 마지막 명령 전에 와야됨
                        // string strLeft = strRet.Left(nIndex);
                        // string strRight = strRet.Mid(nIndex);
                        string strLeft = GetLeft(strRet, nIndex);
                        string strRight = GetMid(strRet, nIndex, strRet.Length - nIndex);

                        strRet = String.Format("{0}&PTZ_KEY={1}{2}", strLeft, nPTZKey, strRight);
                    }
                    else
                    {
                        string strPTZKey = String.Format("&PTZ_KEY={0}", nPTZKey);
                        strRet += strPTZKey;
                    }
                }               
            }*/

            return strRet;
        }

        private int GetCenter(int nWidth, int nX)
        {
            return (1000 * nX) / nWidth;
        }
    }
}
