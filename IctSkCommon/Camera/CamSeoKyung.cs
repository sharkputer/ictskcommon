using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Camera
{
    public class CamSeoKyung : CameraBase
    {
        public CamSeoKyung() : base()
        {
            Maker = CameraMaker.SeoKyung;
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
