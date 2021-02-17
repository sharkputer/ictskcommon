using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Utils
{
    public class LogWriter
    {

        //==============================================================================
        // [2019-10-12, By Pointor] - For Global Function
        //==============================================================================
        public static String ProjectName = "IctSk";
        public static String Header = "IctSk";

        public static void WriteLog(string msg)
        {
            DateTime currentDate = DateTime.Now;
            string logPath = string.Format(@"C:\Log\{0}\{1}년{2}월\",ProjectName, currentDate.Year, currentDate.Month);
            Directory.CreateDirectory(logPath);

            string filename = logPath + Header + "_" + currentDate.ToShortDateString() + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = DateTime.Now.ToLongTimeString() + "." + DateTime.Now.Millisecond.ToString("000") + ": " + msg;
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }

        public static void WriteLog(String _ProjectName, String _Header, string msg)
        {
            DateTime currentDate = DateTime.Now;
            string logPath = string.Format(@"C:\Log\{0}\{1}년{2}월\", _ProjectName, currentDate.Year, currentDate.Month);
            Directory.CreateDirectory(logPath);

            string filename = logPath + _Header + "_" + currentDate.ToShortDateString() + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = DateTime.Now.ToLongTimeString() + "." + DateTime.Now.Millisecond.ToString("000") + ": " + msg;
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }


        //==============================================================================
        // [2019-10-12, By Pointor] - For Class Function
        //==============================================================================
        public void WriteLogClass(String _ProjectName, String _Header, string msg, String subDir = "")
        {
            DateTime currentDate = DateTime.Now;

            string logPath = string.Format(@"C:\Log\{0}\{1}년{2}월\", _ProjectName, currentDate.Year, currentDate.Month);

            if (subDir != "")
                logPath += subDir + @"\";

            Directory.CreateDirectory(logPath);

            string filename = logPath + _Header + "_" + currentDate.ToShortDateString() + ".log";

            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
                {
                    string message = DateTime.Now.ToLongTimeString() + "." + DateTime.Now.Millisecond.ToString("000") + ": " + msg;
                    sw.WriteLine(message);
                    sw.Flush();
                }
            }
        }

    }

}
