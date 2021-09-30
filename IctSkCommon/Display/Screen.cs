using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IctSkCommon.Display
{
    public static class Screen
    {
        #region [ScreenShot]

        public static byte[] GetLEDScreenByteArray(int monitor_index, int width, int height)
        {
            System.Drawing.Rectangle rect = Size(monitor_index);
            MemoryStream stream = new MemoryStream();
            Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Graphics gr = Graphics.FromImage(bmp);
            gr.CopyFromScreen(rect.X, rect.Y, 0, 0, bmp.Size);

            bmp.Save(stream, System.Drawing.Imaging.ImageFormat.Png);


            return stream.ToArray();
        }

        public static string GetScreenShotJSON(int monitor_index, int width, int height)
        {
            JObject response = new JObject();

            response["screen"] = Convert.ToBase64String(GetLEDScreenByteArray(monitor_index, width, height));

            return JsonConvert.SerializeObject(response);
        }

        #endregion

        public static System.Drawing.Rectangle Size(int ScreenIndex)
        {
            return System.Windows.Forms.Screen.AllScreens[ScreenIndex].WorkingArea;
        }

        public static int Count() { return SystemInformation.MonitorCount; }
    }
}
