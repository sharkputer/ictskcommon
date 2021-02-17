using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Camera
{
    public class CamFS : CameraBase
    {
        public CamFS() : base()
        {
            Maker = CameraMaker.FS;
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
            return "";
        }


    }
}
