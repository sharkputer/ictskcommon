using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using IctSkCommon.Utils;
namespace IctSkCommon.Camera
{
    public enum CameraMaker
    {
        SeoKyung,
        Truen,
        Techwin,
        LiveSecu,
        FS,
        Hikvision,
        WonWoo,
        Novitec,
        B1,
        Techwin6037,
        Honeywell,
        Unknown,
    };

    public enum VideoStreamType
    {
        MainStream = 0,
        SubStream = 1,
        ThirdStream = 2,
    };

    public enum PTZCommand
    {
        PTZ_LeftUp,
        PTZ_Up,
        PTZ_RightUp,
        PTZ_Left,
        PTZ_Right,
        PTZ_LeftDown,
        PTZ_Down,
        PTZ_RightDown,
        PTZ_Stop,

        PTZ_Zoom,
        PTZ_ZoomIn,
        PTZ_ZoomOut,

        PTZ_Focus,
        PTZ_FocusNear,
        PTZ_FocusFar,
        PTZ_PresetGo,
        PTZ_PresetSet,
        PTZ_PresetClear,
        PTZ_Centering,
        PTZ_AreaZoom,
        PTZ_AbsoluteMove,
        PTZ_Position,
        PTZ_Iris
    };

    public abstract class CameraBase
    {
        // Log

        public int Idx { set; get; }
        public string IP { get; set; }
        public int Port { get; set; }
        public string UserID { get; set; }
        public string UserPwd { get; set; }
        public CameraMaker Maker { get; set; }
        public string ModelName { get; set; }
        public string Name { get; set; }
        public int ProxyIdx { get; set; }
        public int GroupIdx { get; set; }
        public string Desc { get; set; }
        public string PTZ_KEY { get; set; }

        // ext property
        public bool IsPtz { set; get; }
        public int StreamNum { set; get; }
        public int StreamPort { set; get; }

        //==============================================================================
        // [2021-02-18, By Pointor] -  Ext
        //==============================================================================
        public DateTime LastRecvTime { set; get; }
        public List<ZoneInfo> EventZones = new List<ZoneInfo>();

        public Object Tag { set; get; }     // Tag
        public Object ExtData { set; get; } // ExtData

        public CameraBase()
        {
            ServicePointManager.Expect100Continue = false;

            this.IP = "127.0.0.1";
            this.Port = 80;
            this.UserID = "admin";
            this.UserPwd = "********";
            this.ModelName = "unknown";
            this.Name = "";

            this.StreamPort = 554;
            this.StreamNum = 1;
        }

        public CameraBase(int idx, string ip, int port, string user_id, string user_pwd, CameraMaker maker, string name, int group_idx, int proxy_idx = 0, string model = "", string desc = "")
            : this()
        {
            this.Idx = idx;
            this.IP = ip;
            this.Port = port;
            this.UserID = user_id;
            this.UserPwd = user_pwd;
            this.Maker = maker;
            this.ModelName = model;
            this.Name = name;
            this.ProxyIdx = proxy_idx;
            this.GroupIdx = group_idx;
            this.Desc = desc;
        }

        public virtual async void SendPtzCommand(PTZCommand cmd,
            int nV1 = 0, int nV2 = 0, int nV3 = 0, int nV4 = 0, int nV5 = 0, int nV6 = 0)
        {
            try
            {
                String strUri = MakePtzUri(cmd, nV1, nV2, nV3, nV4, nV5, nV6);
                if (strUri != "")
                {
                    if (Maker == CameraMaker.Techwin6037)
                    {
                        Uri url = new Uri(strUri);
                        string[] spliter = strUri.Split('/');
                        string merge = string.Empty;
                        int counter = 0;
                        foreach (string s in spliter)
                        {
                            if (counter > 2)
                            {
                                merge += "/";
                                merge += s;
                            }
                            counter++;
                        }
                        DigestAuthFixer digest = new DigestAuthFixer(spliter[2], UserID, UserPwd);
                        var rtr_stream = digest.GrabResponse(merge);
                    }
                    else if (Maker == CameraMaker.Honeywell) { }
                    else
                    {
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strUri);
                        request.Credentials = new NetworkCredential(UserID, UserPwd);
                        request.PreAuthenticate = true;
                        HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();

                        if (response.StatusCode == HttpStatusCode.OK)
                        {

                        }

                        response.Close();
                        response.Dispose();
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

        public string CameraPTZPosition()
        {
            return GetPTZPosition();
        }

        public string GetLeft(string strText, int nTextLenth)
        {
            string strConvertText = String.Empty;

            if (strText.Length < nTextLenth)
            {
                nTextLenth = strText.Length;
            }

            strConvertText = strText.Substring(0, nTextLenth);

            return strConvertText;
        }

        public string GetRight(string strText, int nTextLenth)
        {
            string strConvertText = String.Empty;

            if (strText.Length < nTextLenth)
            {
                nTextLenth = strText.Length;
            }

            strConvertText = strText.Substring(strText.Length - nTextLenth, nTextLenth);

            return strConvertText;
        }

        public string GetMid(string strText, int nStart, int nEnd)
        {
            string strConvertText = strText;

            if (nStart < strText.Length || nEnd < strText.Length)
            {
                strConvertText = strText.Substring(nStart, nEnd);
            }

            return strConvertText;
        }

        public virtual String GetPTZPosition()
        {
            return "";
        }

        public virtual String DoReboot()
        {
            return "";
        }

        public virtual String MakePtzUri(PTZCommand cmd,
            int nV1, int nV2, int nV3, int nV4, int nV5, int nV6)
        {
            return "";
        }


        public abstract void Start();
        public abstract void Stop();

        public abstract String GetSnapshotUrl();
        public abstract void GetSnapshot(string filepath);
        public abstract String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream);
    }

    public class CameraFactory
    {
        public static CameraMaker GetCameraMakerByString(String maker)
        {
            foreach (CameraMaker c in Enum.GetValues(typeof(CameraMaker)))
            {
                if (String.Compare(c.ToString(), maker, true) == 0)
                    return c;
            }

            return CameraMaker.Unknown;
        }

        public static String GetStringByMaker(CameraMaker maker)
        {
            return maker.ToString();
        }

        public static CameraBase CreateCamera(String maker)
        {
            CameraMaker cm = GetCameraMakerByString(maker);

            return CreateCamera(cm);
        }

        public static CameraBase CreateCamera(CameraMaker maker)
        {
            CameraBase cam = null;

            switch (maker)
            {
                case CameraMaker.SeoKyung:
                    cam = new CamSeoKyung();
                    break;
                case CameraMaker.Truen:
                    cam = new CamTruen();
                    break;
                case CameraMaker.Techwin:
                    cam = new CamTechwin();
                    break;
                case CameraMaker.LiveSecu:
                    cam = new CamLiveSecu();
                    break;
                case CameraMaker.FS:
                    cam = new CamFS();
                    break;
                case CameraMaker.Hikvision:
                    cam = new CamHikvision();
                    break;
                case CameraMaker.WonWoo:
                    cam = new CamWonWoo();
                    break;
                case CameraMaker.B1:
                    cam = new CamB1();
                    break;
                case CameraMaker.Techwin6037:
                    cam = new CamTechwin6037();
                    break;
                case CameraMaker.Honeywell:
                    cam = new CamHoneywell();
                    break;
            }

            return cam;
        }

        public static CameraBase CreateCamera(CameraBase camInfo)
        {
            CameraBase cam = CreateCamera(camInfo.Maker);
            cam.IP = camInfo.IP;
            cam.Name = camInfo.Name;
            cam.Port = camInfo.Port;
            cam.UserID = camInfo.UserID;
            cam.UserPwd = camInfo.UserPwd;
            cam.ModelName = camInfo.ModelName;

            return cam;
        }
    }
}