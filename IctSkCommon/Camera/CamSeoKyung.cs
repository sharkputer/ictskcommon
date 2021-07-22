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
            return "";
        }


    }
}
