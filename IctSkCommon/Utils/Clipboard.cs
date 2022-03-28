using System;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.IO;

namespace IctSkCommon.Utils
{
    public static class Clipboard
    {
        public static string GetBase64FromClipboardImage()
        {
            string base64str = "";

            try
            {
                if (System.Windows.Clipboard.ContainsImage()) // 클립보드에 이미지가 있을 때
                {
                    // ImageUIElement.Source = Clipboard.GetImage(); // does not work
                    System.Windows.Forms.IDataObject clipboardData = System.Windows.Forms.Clipboard.GetDataObject();
                    if (clipboardData != null)
                    {
                        if (clipboardData.GetDataPresent(System.Windows.Forms.DataFormats.Bitmap))
                        {
                            System.Drawing.Bitmap bitmap = (System.Drawing.Bitmap)clipboardData.GetData(System.Windows.Forms.DataFormats.Bitmap);
                            BitmapSource source = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(bitmap.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());

                            MemoryStream ms = new MemoryStream();
                            PngBitmapEncoder encoder = new PngBitmapEncoder();
                            encoder.Frames.Add(BitmapFrame.Create(source));
                            encoder.Save(ms);
                            byte[] bitmapdata = ms.ToArray();

                            base64str = Convert.ToBase64String(bitmapdata);
                        }
                    }

                }
            }
            catch(Exception e)
            {
                base64str = "";
            }

            return base64str;         
        }
    }
}
