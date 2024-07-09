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
    public class CamTechwin6037 : CameraBase
    {
        public CamTechwin6037() : base()
        {
            Maker = CameraMaker.Techwin6037;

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
            try
            {
                string strUri = $@"http://{IP}";
                strUri += String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=query&action=view&Channel=0&Query=Pan,Tilt,Zoom");

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strUri);
                CredentialCache authcache = new CredentialCache();

                authcache.Add(new Uri(strUri), "Digest", new NetworkCredential(UserID, UserPwd, strUri));

                request.Credentials = authcache;

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    using (var streamReader = new StreamReader(response.GetResponseStream()))
                    {
                        string Result = streamReader.ReadToEnd();
                        string[] splitrn = new string[] { "\r\n" };

                        string[] newline = Result.Split(splitrn, StringSplitOptions.None);
                        string[] spliter = newline[0].ToString().Split('=');
                        string[] strpan = newline[0].Split('=');
                        string[] strtilt = newline[1].Split('=');
                        string[] strzoom = newline[2].Split('=');

                        double a = double.Parse(strpan[1]) * 10000;
                        double b = double.Parse(strtilt[1]) * 10000;
                        double c = double.Parse(strzoom[1]) * 10000;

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
        public override string DoReboot()
        {
            string Ret = String.Empty;
            try
            {
                string strUri = $@"http://{IP}";
                strUri += String.Format("/stw-cgi/system.cgi?msubmenu=power&action=control&Type=Restart&SunapiSeqId=27");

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
            int panSpeed = 0, tiltSpeed = 0, zoomSpeed = 0;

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
                        if (nV1 != 0 || nV2 != 0)
                        {
                            float fp = (float)nV1;
                            float ft = (float)nV2;
                            float fz = (float)nV3;

                            strPanTiltCmd = String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=continuous&action=control&NormalizedSpeed=True&Pan={0}&Tilt={1}&Zoom={2}", fp, ft, fz);
                        }

                        strRet += strPanTiltCmd;

                    }
                    break;
                case PTZCommand.PTZ_ZoomIn:
                case PTZCommand.PTZ_ZoomOut:
                    {
                        //if (nV1 != 0)
                        //{
                        //    // Zoom Move
                        //    zoomSpeed = nV1 / 10;

                        //    int nZ = 0;
                        //    if (zoomSpeed < 0)
                        //        nZ = 33;
                        //    else
                        //        nZ = 32;

                        //    strPanTiltCmd = $"&ptz_cmd={nZ}";
                        //}

                        //strRet += $"/cgi-bin/viewer/viewer.cgi?action=ptz.control{strPanTiltCmd}";
                        float fp = (float)nV1;

                        strPanTiltCmd = String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=continuous&action=control&NormalizedSpeed=True&Pan=0&Tilt=0&Zoom={0}", fp);
                        strRet += strPanTiltCmd;
                    }
                    break;

                case PTZCommand.PTZ_AreaZoom:
                    {
                        // 드래그줌
                        int rl = GetCenter(nV1, nV3);
                        int rt = GetCenter(nV2, nV4);
                        int rr = GetCenter(nV1, nV5);
                        int rb = GetCenter(nV2, nV6);

                        strRet += String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=areazoom&action=control&X1={0}&X2={1}&Y1={2}&Y2={3}", rl, rr, rt, rb);
                    }
                    break;
                case PTZCommand.PTZ_Centering:
                    {
                        // 센터링
                        int nX = GetCenter(nV1, nV3);
                        int nY = GetCenter(nV2, nV4);

                        strRet += String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=areazoom&action=control&X1={0}&X2={1}&Y1={2}&Y2={3}", nX, nX, nY, nY);
                    }
                    break;
                case PTZCommand.PTZ_AbsoluteMove:
                    {
                        // 절대값 이동
                        float fp = (float)nV1 / 10000.0f;
                        float ft = (float)nV2 / 10000.0f;
                        float fz = (float)nV3 / 10000.0f;

                        strRet += String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=absolute&action=control&Pan={0}&Tilt={1}&Zoom={2}", fp, ft, fz);
                    }
                    break;
                case PTZCommand.PTZ_Stop:
                default:
                    {
                        strRet += "/stw-cgi/ptzcontrol.cgi?msubmenu=stop&action=control&OperationType=All";
                    }
                    break;
            }

            return strRet;
        }

        public override String GetSnapshotUrl()
        {
            return $"http://{IP}:{Port}/stw-cgi/video.cgi?msubmenu=snapshot&action=view";
        }
        public override void GetSnapshot(string filepath)
        {
        }
        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{StreamPort}/profile2/media.smp";
            }
            else if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{StreamPort}/profile2/media.smp";
            }

            return "";
        }

        private int GetCenter(int nWidth, int nX)
        {
            return (10000 * nX) / nWidth;
        }
    }
}
