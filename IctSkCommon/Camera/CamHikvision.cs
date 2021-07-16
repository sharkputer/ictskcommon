using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Camera
{
    public class CamHikvision : CameraBase
    {
        private Int32 m_lUserID = -1;
        private Int32 m_lRealHandle = -1;
        private uint iLastErr = 0;
        private string str;
        public CHCNetSDK.NET_DVR_PTZPOS m_struPtzCfg;
        public CHCNetSDK.NET_DVR_POINT_FRAME m_strPointCfg;
        public CamHikvision() : base()
        {
            Maker = CameraMaker.Hikvision;

        }

        public override void Start()
        {

        }

        public override void Stop()
        {

        }

        public override string GetPTZPosition(bool check, string key)
        {
            string Ret = String.Empty;
            login();
            try
            {
                UInt32 dwReturn = 0;
                Int32 nSize = Marshal.SizeOf(m_struPtzCfg);
                IntPtr ptrPtzCfg = Marshal.AllocHGlobal(nSize);
                Marshal.StructureToPtr(m_struPtzCfg, ptrPtzCfg, false);
                //获取参数失败
                if (!CHCNetSDK.NET_DVR_GetDVRConfig(m_lUserID, CHCNetSDK.NET_DVR_GET_PTZPOS, -1, ptrPtzCfg, (UInt32)nSize, ref dwReturn))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_GetDVRConfig failed, error code= " + iLastErr;
                }
                else
                {
                    m_struPtzCfg = (CHCNetSDK.NET_DVR_PTZPOS)Marshal.PtrToStructure(ptrPtzCfg, typeof(CHCNetSDK.NET_DVR_PTZPOS));
                    //成功获取显示ptz参数
                    ushort wPanPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wPanPos, 16));
                    float WPanPos = wPanPos * 0.1f;
                    ushort wTiltPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wTiltPos, 16));
                    float WTiltPos = wTiltPos * 0.1f;
                    ushort wZoomPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wZoomPos, 16));
                    float WZoomPos = wZoomPos * 0.1f;
                    string pan = ((int)(WPanPos * 10000)).ToString();
                    string tilt = ((int)(WTiltPos * 10000)).ToString();
                    string zoom = ((int)(WZoomPos * 10000)).ToString();
                    Ret = String.Format("{0},{1},{2}", pan, tilt, zoom);
                }
                logout();
            }
            catch (Exception ex)
            {
                logout();
                log.Error("[SendPtzCommand] Exception ==> " + ex.Message);
                return Ret;
            }

            return Ret;
        }
        public void login()
        {

            if (m_lUserID < 0)
            {
                bool m_bInitSDK = CHCNetSDK.NET_DVR_Init();
                CHCNetSDK.NET_DVR_SetLogToFile(3, "C:\\SdkLog\\", true);
                string DVRIPAddress = IP; //구IP뒈囹샀諒堵츰
                Int16 DVRPortNumber = 8000;//구륩蛟똥왯뵀
                string DVRUserName = UserID;//구되쩌痰빵츰
                string DVRPassword = UserPwd;//구되쩌쵱쯤

                CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V30();

                // Login the device
                m_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo);
                if (m_lUserID < 0)
                {
                    return;
                }
                else
                {
                    //되쩌냥묘
                    // MessageBox.Show("Login Success!");
                }
            }
            else
            {
                //鬧饋되쩌 Logout the device
                if (m_lRealHandle >= 0)
                {
                    return;
                }

                if (!CHCNetSDK.NET_DVR_Logout(m_lUserID))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_Logout failed, error code= " + iLastErr;
                    return;
                }
                m_lUserID = -1;
            }
        }
        public void logout()
        {
            if (m_lUserID >= 0)
            {
                CHCNetSDK.NET_DVR_Logout(m_lUserID);
                m_lUserID = -1;
            }
        }
        public override string MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6, bool bSecurity, string nPTZKey)
        {
            try
            {
                login();
                string strRet = String.Empty;

                string strPanTiltCmd = "";
                int panSpeed = 0, tiltSpeed = 0, zoomSpeed = 0;
                uint speed = (uint)Math.Abs(nV1) / 13;
                switch (cmd)
                {
                    case PTZCommand.PTZ_LeftUp:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.UP_LEFT, 0, speed);
                        break;
                    case PTZCommand.PTZ_Up:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.TILT_UP, 0, speed);
                        break;
                    case PTZCommand.PTZ_RightUp:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.UP_RIGHT, 0, speed);
                        break;
                    case PTZCommand.PTZ_Left:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.PAN_LEFT, 0, speed);
                        break;
                    case PTZCommand.PTZ_Right:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.PAN_RIGHT, 0, speed);
                        break;
                    case PTZCommand.PTZ_LeftDown:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.DOWN_LEFT, 0, speed);
                        break;
                    case PTZCommand.PTZ_Down:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.TILT_DOWN, 0, speed);
                        break;
                    case PTZCommand.PTZ_RightDown:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.DOWN_RIGHT, 0, speed);
                        break;
                    case PTZCommand.PTZ_ZoomIn:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.ZOOM_IN, 0, speed);
                        break;
                    case PTZCommand.PTZ_ZoomOut:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.ZOOM_OUT, 0, speed);
                        break;
                    case PTZCommand.PTZ_AreaZoom:
                        {
                            // 드래그줌
                            int rl = GetCenter(nV1, nV3);
                            int rt = GetCenter(nV2, nV4);
                            int rr = GetCenter(nV1, nV5);
                            int rb = GetCenter(nV2, nV6);

                            m_strPointCfg = new CHCNetSDK.NET_DVR_POINT_FRAME();
                            m_strPointCfg.xTop = rl;
                            m_strPointCfg.xBottom = rr;
                            m_strPointCfg.yTop = rt;
                            m_strPointCfg.yBottom = rb;
                            m_strPointCfg.bCounter = 1;
                            CHCNetSDK.NET_DVR_PTZSelZoomIn_EX(m_lUserID, 1, ref m_strPointCfg);
                            //strRet += String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=areazoom&action=control&X1={0}&X2={1}&Y1={2}&Y2={3}", rl, rr, rt, rb);
                        }
                        break;
                    case PTZCommand.PTZ_Centering:
                        {
                            // 센터링
                            int nX = GetCenter(nV1, nV3);
                            int nY = GetCenter(nV2, nV4);

                            m_strPointCfg = new CHCNetSDK.NET_DVR_POINT_FRAME();
                            m_strPointCfg.xTop = nX;
                            m_strPointCfg.yTop = nY;
                            m_strPointCfg.xBottom = nX;
                            m_strPointCfg.yBottom = nY;
                            CHCNetSDK.NET_DVR_PTZSelZoomIn_EX(m_lUserID, 1, ref m_strPointCfg);
                            //strRet += String.Format("/stw-cgi/ptzcontrol.cgi?msubmenu=areazoom&action=control&X1={0}&X2={1}&Y1={2}&Y2={3}", nX, nX, nY, nY);
                        }
                        break;
                    case PTZCommand.PTZ_AbsoluteMove:
                        {
                            for (int i = 0 ; i < 5 ; i++) {
                                // 절대값 이동
                                float fp = (float)nV1 / 10000.0f;
                                float ft = (float)nV2 / 10000.0f;
                                float fz = (float)nV3 / 10000.0f;
                                string str1 = Convert.ToString(fp * 10);
                                m_struPtzCfg.wPanPos = (ushort)(Convert.ToUInt16(str1, 16));
                                string str2 = Convert.ToString(ft * 10);
                                m_struPtzCfg.wTiltPos = (ushort)(Convert.ToUInt16(str2, 16));
                                string str3 = Convert.ToString(fz * 10);
                                m_struPtzCfg.wZoomPos = (ushort)(Convert.ToUInt16(str3, 16));
                                
                                m_struPtzCfg.wAction = 1;

                                Int32 nSize = Marshal.SizeOf(m_struPtzCfg);
                                IntPtr ptrPtzCfg = Marshal.AllocHGlobal(nSize);
                                Marshal.StructureToPtr(m_struPtzCfg, ptrPtzCfg, false);

                                if (!CHCNetSDK.NET_DVR_SetDVRConfig(0, CHCNetSDK.NET_DVR_SET_PTZPOS, 1, ptrPtzCfg, (UInt32)nSize))
                                {
                                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                                    logout();
                                    login();
                                }
                                else
                                {
                                    Marshal.FreeHGlobal(ptrPtzCfg);
                                    break;
                                }
                            }
                        }
                        break;
                    case PTZCommand.PTZ_Stop:
                    default:
                        CHCNetSDK.NET_DVR_PTZControlWithSpeed_Other(m_lUserID, 1, CHCNetSDK.DOWN_RIGHT, 1, speed);
                        break;
                }
                logout();
                return strRet;
            }catch(Exception ex)
            {
                logout();
                return String.Empty;
            }
        }

        public override String GetSnapshotUrl()
        {
            return $"http://{IP}:{Port}//stw-cgi/video.cgi?msubmenu=snapshot&action=view"; 
        }
        public override void GetSnapshot(string filepath)
        {
            login();
            try
            {
                string sJpegPicFileName = filepath;

                int lChannel = 1; //Channel number

                CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                lpJpegPara.wPicQuality = 0; //Image quality
                lpJpegPara.wPicSize = 0xff; // Picture size: 2- 4CIF，0xff- Auto(賈痰뎠품쯤직롸길쪽)，婁暠롸길쪽矜狼구連넣，뫘뜩혤令헝꽝옘SDK匡도

                //JPEG Capture a JPEG picture
                if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_CaptureJPEGPicture failed, error code= " + iLastErr;
                    return;
                }
                else
                {
                    str = "Successful to capture the JPEG file and the saved file is " + sJpegPicFileName;
                }
            }catch(Exception ex)
            {
                logout();
                return;
            }
            logout();
            return;
            
        }
        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{StreamPort}/ISAPI/streaming/channels/101";
            }
            else if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{StreamPort}/ISAPI/streaming/channels/102";
            }

            return "";
        }

        private int GetCenter(int nWidth, int nX)
        {
            return  nX  *  255 / nWidth;
        }
    }
}
