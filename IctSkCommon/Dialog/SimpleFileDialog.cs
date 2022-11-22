using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace IctSkCommon.Dialog
{
    public static class SimpleFileDialog
    {
        public static class FileFilter
        {
            public static readonly string Bitmap = "Bitmap(*.bmp, *dib)|*.bmp;*.dib;";
            public static readonly string JPG = "JPEG(*.jpg, *.jpeg, *.jpe, *.jfif)|*.jpg; *.jpeg; *.jpe; *.jfif;";
            public static readonly string TIFF = "TIFF(*.tif, *.tiff)|*.tif; *.tiff;";
            public static readonly string GIF = "GIF(*.gif)|*.gif";
            public static readonly string PNG = "PNG(*.png)|*.png;";
            public static readonly string SharkImageSet = "Images Files(*.jpg; *.jpeg; *.bmp; *.png)|*.jpg;*.jpeg;*.bmp;*.png";
            public static readonly string SharkVideoSet = "Video Files(*.mp4; *.avi)|*.mp4;*.avi";
            public static readonly string SharkSouncSet = "Sound Files(*.mp3)|*.mp3";
        }

        public enum FileFilterList
        {
            Bitmap,
            JPG,
            TIFF,
            GIF,
            PNG,
            SharkImageSet,
            SharkVideoSet,
            SharkSoundSet,
        }

        public static string GetFilterString(List<FileFilterList> filterlist)
        {
            string filterstr = "";

            foreach (FileFilterList filter in filterlist)
            {
                string fi = "";

                switch(filter)
                {
                    case FileFilterList.Bitmap:
                        {
                            fi = FileFilter.Bitmap;
                            break;
                        }
                    case FileFilterList.JPG:
                        {
                            fi = FileFilter.JPG;
                            break;
                        }
                    case FileFilterList.TIFF:
                        {
                            fi = FileFilter.TIFF;
                            break;
                        }
                    case FileFilterList.GIF:
                        {
                            fi = FileFilter.GIF;
                            break;
                        }
                    case FileFilterList.PNG:
                        {
                            fi = FileFilter.PNG;
                            break;
                        }
                    case FileFilterList.SharkImageSet:
                        {
                            fi = FileFilter.SharkImageSet;
                            break;
                        }
                    case FileFilterList.SharkVideoSet:
                        {
                            fi = FileFilter.SharkVideoSet;
                            break;
                        }
                    case FileFilterList.SharkSoundSet:
                        {
                            fi = FileFilter.SharkSouncSet;
                            break;
                        }
                }

                filterstr += $"{fi}|";
            }

            return filterstr.Substring(0, filterstr.Length - 1);
        }


        public static string ToBase64(List<FileFilterList> filterlist)
        {
            string base64str = "";

            try
            {
                var dialog = new OpenFileDialog { Multiselect = false, Filter = GetFilterString(filterlist) };
                if (dialog.ShowDialog() == true)
                {


                    using (Image imagebyte = Image.FromFile(dialog.FileName))
                    {
                        using (MemoryStream m = new MemoryStream())
                        {
                            imagebyte.Save(m, imagebyte.RawFormat);
                            byte[] imageBytes = m.ToArray();

                            // Convert byte[] to Base64 String
                            base64str = Convert.ToBase64String(imageBytes);
                        }
                    }

                    //EditShapeInfos.AddNode(image);
                }
            }
            catch(Exception e)
            {
                base64str = "";
            }

            return base64str;
        }

        public static string ToPath(List<FileFilterList> filterlist)
        {
            string Path = "";

            try
            {
                var dialog = new OpenFileDialog { Multiselect = false, Filter = GetFilterString(filterlist) };
                if (dialog.ShowDialog() == true)
                {


                    Path = dialog.FileName;
                }
            }
            catch (Exception e)
            {
                Path = "";
            }

            return Path;
        }

        public static byte[] ToBytes(List<FileFilterList> filterlist)
        {
            byte[] bytes = null;

            try
            {
                var dialog = new OpenFileDialog { Multiselect = false, Filter = GetFilterString(filterlist) };
                if (dialog.ShowDialog() == true)
                {


                    using (Image imagebyte = Image.FromFile(dialog.FileName))
                    {
                        using (MemoryStream m = new MemoryStream())
                        {
                            imagebyte.Save(m, imagebyte.RawFormat);
                        }
                    }

                    //EditShapeInfos.AddNode(image);
                }
            }
            catch (Exception e)
            {
                bytes = null;
            }

            return bytes;
        }

    }
}
