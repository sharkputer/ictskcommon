using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IctSkCommon.Camera
{
    public enum CameraMaker
    {
        SeoKyung,
        Truen,
        Techwin,
        LiveSecu,
        FS,
        Unknown,
    };

    public enum VideoStreamType
    {
        MainStream,
        SubStream,
        ThirdStream,
    };

    public abstract class CameraBase
    {
        // Log
        protected readonly ILog log = LogManager.GetLogger(typeof(CameraBase));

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

        //==============================================================================
        // [2021-02-18, By Pointor] -  Ext
        //==============================================================================
        public DateTime LastRecvTime { set; get; }

        public CameraBase()
        {
       
        }

        public CameraBase(int idx, string ip, int port, string user_id, string user_pwd, CameraMaker maker, string name, int group_idx, int proxy_idx = 0, string model = "", string desc = "")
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

        public abstract void Start();
        public abstract void Stop();

        public abstract String GetSnapshotUrl();
        public abstract String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream);
    }

    public class CameraFactory
    {
        public static CameraMaker GetCameraMakerByString(String maker)
        {
            foreach(CameraMaker c in Enum.GetValues(typeof(CameraMaker)))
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

            switch(maker)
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
            }

            return cam;
        }
    }
}
