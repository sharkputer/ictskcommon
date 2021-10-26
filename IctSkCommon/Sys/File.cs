using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace IctSkCommon.Sys
{
    public static class File
    {
        public static void Copy(string SrcPath, string DestPath, UriKind Src = UriKind.Relative, UriKind Dest = UriKind.Relative)
        {
            string SourceFile = "";
            string DestFile = "";

            if (Src == UriKind.Absolute)
            {
                SourceFile = System.IO.Path.Combine(SrcPath);
            }
            else if (Src == UriKind.Relative)
            {
                SourceFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SrcPath);
            }

            if (Dest == UriKind.Absolute)
            {
                DestFile = System.IO.Path.Combine(DestPath);
            }
            else if (Dest == UriKind.Relative)
            {
                DestFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DestPath);
            }

            System.IO.File.Copy(SourceFile, DestFile, true);
        }

        public static void CopyFolder(string sourceFolder, string destFolder)
        {
            if (!Directory.Exists(destFolder))
                Directory.CreateDirectory(destFolder);

            string[] files = Directory.GetFiles(sourceFolder);
            string[] folders = Directory.GetDirectories(sourceFolder);

            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                string dest = Path.Combine(destFolder, name);
                System.IO.File.Copy(file, dest, true);
            }

            foreach (string folder in folders)
            {
                string name = Path.GetFileName(folder);
                string dest = Path.Combine(destFolder, name);
                CopyFolder(folder, dest);
            }
        }

        public static void CreateFolder(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
        }

        public static void DeleteFolder(string path)
        {
            if (Directory.Exists(path))
                Directory.Delete(path, true);
        }

        public static string GetBase64File(string path)
        {
            string result = "";

            using (FileStream reader = new FileStream(path, FileMode.Open))
            {
                byte[] buffer = new byte[reader.Length];
                reader.Read(buffer, 0, (int)reader.Length);
                result = Convert.ToBase64String(buffer);
            }

            return result;
        }

        public static void SetBase64File(string path, string base64file)
        {
            using (FileStream reader = System.IO.File.Create(path))
            {
                byte[] buffer = Convert.FromBase64String(base64file);
                reader.Write(buffer, 0, buffer.Length);
            }
        }

        public static void SetBase64File(string path, byte[] base64file)
        {
            using (FileStream reader = System.IO.File.Create(path))
            {
                reader.Write(base64file, 0, base64file.Length);
            }
        }

        public static BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        public static void Save(BitmapImage image, string filePath)
        {
            BitmapEncoder encoder = new PngBitmapEncoder();

            int formindex = filePath.LastIndexOf(".");
            string form = filePath.Substring(formindex);

            if (form == ".png")
                encoder = new PngBitmapEncoder();
            else if (form == ".jpg")
                encoder = new JpegBitmapEncoder();

            encoder.Frames.Add(BitmapFrame.Create(image));

            using (var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
            {
                encoder.Save(fileStream);
            }
        }

        public static void RemoveAllFilesInFolder(string folderpath)
        {
            if (System.IO.Directory.Exists(folderpath))
            {

                string[] files = System.IO.Directory.GetFiles(folderpath);

                foreach (string s in files)
                {
                    string fileName = System.IO.Path.GetFileName(s);
                    string deletefile = folderpath + fileName;
                    System.IO.File.Delete(deletefile);

                }

            }

        }

        public static string[] LoadFileList(string FolderName, string pattern)
        {
            return Directory.GetFiles(FolderName, pattern);
        }
    }
}
