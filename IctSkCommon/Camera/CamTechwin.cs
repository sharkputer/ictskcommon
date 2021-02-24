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

        public override String GetSnapshotUrl()
        {
            return "";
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


    }
}
