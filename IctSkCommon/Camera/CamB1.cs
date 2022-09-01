using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Camera
{
    public class CamB1 : CameraBase
    {
        public CamB1() : base()
        {
            Maker = CameraMaker.B1;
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

        public override void GetSnapshot(string filepath)
        {
        }

        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:8554/stream/1";
            }

            return "";
        }
    }
}
