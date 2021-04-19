using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Camera
{
    public class CamTechwin : CameraBase
    {
        public CamTechwin() : base()
        {
            Maker = CameraMaker.Techwin;

        }

        public override void Start()
        {

        }

        public override void Stop()
        {

        }

        public override string MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6, bool bSecurity, int nPTZKey)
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
                            float fp = (float)nV1 / 10000.0f;
                            float ft = (float)nV2 / 10000.0f;
                            float fz = (float)nV3 / 10000.0f;

                            strPanTiltCmd = String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=absolute&action=control&Pan={0}&Tilt={1}&Zoom={2}", fp, ft, fz);
                        }

                        strRet += strPanTiltCmd;

                    }
                    break;
                case PTZCommand.PTZ_ZoomIn:
                case PTZCommand.PTZ_ZoomOut:
                    {
                        if (nV1 != 0)
                        {
                            // Zoom Move
                            zoomSpeed = nV1 / 10;

                            int nZ = 0;
                            if (zoomSpeed < 0)
                                nZ = 33;
                            else
                                nZ = 32;

                            strPanTiltCmd = $"&ptz_cmd={nZ}";
                        }

                        strRet += $"/cgi-bin/viewer/viewer.cgi?action=ptz.control{strPanTiltCmd}";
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
                case PTZCommand.PTZ_Position:
                    {
                        // 카메라 위치
                        strRet = String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=query&action=view&Channel=0&Query=Pan,Tilt,Zoom");
                    }
                    break;
                case PTZCommand.PTZ_Stop:
                default:
                    {
                        strRet += "/cgi-bin/viewer/viewer.cgi?action=ptz.control&ptz_cmd=0";
                    }
                    break;
            }

            return strRet;
        }

        public override String GetSnapshotUrl()
        {
            //return $"http://{UserID}:{UserPwd}@{IP}:{Port}//stw-cgi/video.cgi?msubmenu=snapshot&action=view&Profile=1&CodecType=MJPEG";
            return $"http://{IP}:{Port}//stw-cgi/video.cgi?msubmenu=snapshot&action=view"; // default
        }

        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{Port}/profile1/media.smp";
            }
            else if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{Port}/profile2/media.smp";
            }

            return "";
        }

        private int GetCenter(int nWidth, int nX)
        {
            return (10000 * nX) / nWidth;
        }
    }
}
