using System;
using System.Collections.Generic;
using System.Linq;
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

        public override void Connect()
        {

        }

        public override void Disconnect()
        {

        }

        public override String GetSnapshotUrl()
        {
            return "";
        }

        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {   
            if(sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{Port}/video1";
            }
            else if(sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{Port}/video1s";
            }

            return "";
        }


    }
}
