using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace IctSkCommon.Utils
{
    public class ImageUtils
    {
        
        public static void SaveJpeg(string path, Bitmap img, long quality)
        {
            // Encoder parameter for image quality
            EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);

            // Jpeg image codec
            ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");

            if (jpegCodec == null)
                return;

            EncoderParameters encoderParams = new EncoderParameters(1);
            encoderParams.Param[0] = qualityParam;

            img.Save(path, jpegCodec, encoderParams);
        }

        private static ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            // Get image codecs for all image formats
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

            // Find the correct image codec
            for (int i = 0; i < codecs.Length; i++)
                if (codecs[i].MimeType == mimeType)
                    return codecs[i];
            return null;
        }

        public static Image CropImage(Image img, Rectangle cropArea)
        {
            Bitmap bmpImage = new Bitmap(img);
            Bitmap bmpCrop = bmpImage.Clone(cropArea,
            bmpImage.PixelFormat);
            return (Image)(bmpCrop);
        }

        public static bool CropImageFile(string orgPath, string destPath, Rectangle cropArea)
        {
            try
            {
                using (Image img = Image.FromFile(orgPath))
                {
                    Image crop = CropImage(img, cropArea);
                    crop.Save(destPath, ImageFormat.Jpeg);
                }
            }
            catch(Exception ex)
            {
                LogFile.WriteLog(ex.Message);
                return false;
            }

            return true;
        }

        public static bool ScaleUpCropImageFile(string orgPath, string destPath, Rectangle cropArea, double dv = 1.5)
        {
            try
            {
                using (Image img = Image.FromFile(orgPath))
                {
                    Image crop = CropImage(img, cropArea);

                    double dW = (double)crop.Width * dv;
                    double dH = (double)crop.Height * dv;

                    Image resize = resizeImage(crop, new System.Windows.Size(Convert.ToInt32(dW), Convert.ToInt32(dH)));
                    resize.Save(destPath, ImageFormat.Jpeg);
                }   
            }
            catch (Exception ex)
            {
                LogFile.WriteLog(ex.Message);
                return false;
            }

            return true;
        }


        public static Image resizeImage(Image imgToResize, System.Windows.Size size)
        {
            int sourceWidth = imgToResize.Width;
            int sourceHeight = imgToResize.Height;

            float nPercent = 0;
            float nPercentW = 0;
            float nPercentH = 0;

            nPercentW = ((float)size.Width / (float)sourceWidth);
            nPercentH = ((float)size.Height / (float)sourceHeight);

            if (nPercentH < nPercentW)
                nPercent = nPercentH;
            else
                nPercent = nPercentW;

            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);

            Bitmap b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage((Image)b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();

            return (Image)b;
        }

        public static BitmapImage Byte2ControlsImage(byte[] imageData)
        {
            /// 이벤트 미리보기 표출 안되서 확인함
            /// 데이터 잘 들어옴 

            //LogFile.WriteLog($"imageData : {imageData.Length}", "testLog");
   

            ///

            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.StreamSource = mem;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        static Mat Temp = null;
        public static WriteableBitmap Byte2ControlsWriteableBitmap(byte[] imageData)
        {
            Temp = Mat.FromImageData(imageData);
            WriteableBitmap wb = Temp.ToWriteableBitmap();
            //data.Dispose();
            //data = null;

            return wb;
        }
    }
}
