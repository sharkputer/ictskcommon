using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IctSkCommon.Utils
{
    public class log
    {
        public void Error(string Detail, string msg = "")
        {
            string strTempPath = AppDomain.CurrentDomain.BaseDirectory + @"Log";
            Directory.CreateDirectory(strTempPath);

            string filename = strTempPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = $"Error_{DateTime.Now.ToString("yyyyMMdd_HH:mm:ss")} : {msg}\n{Detail}";
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }
        public void Debug(string Detail, string msg = "")
        {
            string strTempPath = AppDomain.CurrentDomain.BaseDirectory + @"Log";
            Directory.CreateDirectory(strTempPath);

            string filename = strTempPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = $"Debug_{DateTime.Now.ToString("yyyyMMdd_HH:mm:ss")} : {msg}\n{Detail}";
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }
        public void Info(string Detail, string msg = "")
        {
            string strTempPath = AppDomain.CurrentDomain.BaseDirectory + @"Log";
            Directory.CreateDirectory(strTempPath);

            string filename = strTempPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = $"Info_{DateTime.Now.ToString("yyyyMMdd_HH:mm:ss")} : {msg}\n{Detail}";
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }
        public void Fatal(string Detail, string msg = "")
        {
            string strTempPath = AppDomain.CurrentDomain.BaseDirectory + @"Log";
            Directory.CreateDirectory(strTempPath);

            string filename = strTempPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = $"Fatal_{DateTime.Now.ToString("yyyyMMdd_HH:mm:ss")} : {msg}\n{Detail}";
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }
        public void AutoDelete(object o)
        {
            string strTempPath = AppDomain.CurrentDomain.BaseDirectory + @"Log";
            while (true)
            {
                try
                {
                    string[] files = Directory.GetFiles(strTempPath);
                    DateTime Cur_Day = DateTime.Now;
                    Cur_Day = Cur_Day.AddDays(-15);
                    foreach (string file in files)
                    {
                        try
                        {
                            if (File.GetCreationTime(file) < Cur_Day)
                            {
                                File.Delete(file);

                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }

                    Thread.Sleep(360 * 1000);
                }
                catch (Exception ex)
                {
                    Thread.Sleep(60 * 1000);
                }
            }

        }
    }
}
