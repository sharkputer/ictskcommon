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
