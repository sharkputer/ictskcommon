using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Utils
{
    public class LogFile
    {
        #region [ Serialize & Deserialize Class ]

        public class LogHistory
        {
            #region [ Public Prop ]

            public const int LogDateLength = 27; // [yyyy-MM-dd  HH:mm:ss.ffff]
            public List<LogInfo> Logs { get; set; } = new List<LogInfo>();

            #endregion

            #region [ Public Static Func ]

            public static LogHistory GetHistoryFromFile(string filename)
            {
                string LogFIleStr = File.ReadAllText(filename);

                string[] Logsp = LogFIleStr.Split(new string[] { " >>> " }, StringSplitOptions.None);

                List<string> LogDates = new List<string>();
                List<string> Logs = new List<string>();

                for (int i = 0; i < Logsp.Length; i++)
                {
                    if (i == 0)
                    {
                        // 처음
                        LogDates.Add(Logsp[i]);
                    }
                    else if (i == (Logsp.Length - 1))
                    {
                        // 마지막
                        Logs.Add(Logsp[i]);
                    }
                    else
                    {
                        string LogDate = Logsp[i].Substring(Logsp[i].Length - LogDateLength);
                        string Log = Logsp[i].Substring(0, Logsp[i].Length - LogDateLength);

                        LogDates.Add(LogDate);
                        Logs.Add(Log);
                    }
                }

                LogHistory His = new LogHistory();

                for (int i = 0; i < Logs.Count; i++)
                {
                    LogInfo LInfo = new LogInfo();

                    LInfo.LogDate = DateTime.ParseExact(LogDates[i], "[yyyy-MM-dd  HH:mm:ss.ffff]", null);
                    LInfo.Log = Logs[i];

                    His.Logs.Add(LInfo);
                }

                return His;
            }

            public static void WriteFile(List<LogInfo> Logs, string path)
            {
                string logtext = "";

                foreach (LogInfo log in Logs)
                {
                    logtext += $"[{log.LogDate.ToShortDateString()}  {log.LogDate.ToString("HH:mm:ss.ffff")}] >>> {log.Log}\n";
                }

                File.WriteAllText(path, logtext);
            }

            #endregion
        }

        public class LogInfo
        {
            public DateTime LogDate { get; set; }
            public string Log { get; set; }
        }

        #endregion

        private static string strLogDir = System.IO.Directory.GetCurrentDirectory() + @"\Log\";
        private static string strLogFile = "Log";
        private static readonly object thisLock = new object();

        public LogFile()
        {
        }

        public static void SetLogPath(string strDir)
        {
            strLogDir = strDir;
        }

        public static void SetLogFile(string strFile)
        {
            strLogFile = strFile;
        }

        public static void WriteLog(string strLog, bool isSpliteHour = false)
        {
            if (isSpliteHour)
                WriteLogHour(strLog, LogCode.Infomation, strLogFile, System.IO.Directory.GetCurrentDirectory() + @"\SendLog\");
            else
                WriteLog(strLog, LogCode.Infomation, strLogFile);
        }

        public static void WriteLog(string msg, Exception ex, bool IsLogStackTrace = true)
        {
            string logstr = $"{msg}\n(ExMsg)\n{ex.Message}";

            logstr += IsLogStackTrace ? $"\n(StackTrace)\n{ex.StackTrace}" : "";

            WriteLog(logstr, LogCode.Infomation, strLogFile);
        }

        public static void WriteLog(string strLog, string strFileName)
        {

            WriteLog(strLog, LogCode.Infomation, strFileName, strLogDir);
        }

        public static void WriteLog(string strLog, string strFileName, string strPath)
        {
            WriteLog(strLog, LogCode.Infomation, strFileName, strPath);
        }

        public static void WriteLog(string strLog, LogCode logCode)
        {
            WriteLog(strLog, logCode, strLogFile);
        }

        public static void WriteLog(string strLog, LogCode logCode, string strFileName)
        {

            WriteLog(strLog, logCode, strFileName, strLogDir);
        }

        public static void WriteLog(string strLog, LogCode logCode, string strFileName, string strPath)
        {
            string strFullName;
            DateTime now = DateTime.Now;
            strPath += $@"{now.Year}\{now.ToString("MM")}";

            if (!Directory.Exists(strPath))
            {
                Directory.CreateDirectory(strPath);
            }

            if (strPath.EndsWith(@"\") == false || strPath.EndsWith("/") == false)
            {
                strPath = strPath + @"\";
            }

            strFullName = $"{strPath}{now.Day}_{strFileName}.log";

            //string strFullLog = DateTime.Now.ToString("HH:mm:ss") + " (" + logCode.ToString() + ")" + " : " + strLog;
            string strFullLog = string.Format("[{0}] >>> {1}", DateTime.Now.ToShortDateString() + "  " + DateTime.Now.ToString("HH:mm:ss.ffff"), strLog);

            lock (thisLock)
            {
                StreamWriter sw = new StreamWriter(strFullName, true, System.Text.Encoding.UTF8, 4096);
                sw.WriteLine(strFullLog);
                sw.Close();
            }
        }

        public static void WriteLogHour(string strLog, LogCode logCode, string strFileName, string strPath)
        {
            string strFullName;
            DateTime now = DateTime.Now;
            strPath += $@"{now.Year}\{now.ToString("MM")}\{now.ToString("dd")}\{now.ToString("HH")}";

            if (!Directory.Exists(strPath))
            {
                Directory.CreateDirectory(strPath);
            }

            if (strPath.EndsWith(@"\") == false || strPath.EndsWith("/") == false)
            {
                strPath = strPath + @"\";
            }

            strFullName = $"{strPath}{strFileName}.log";

            //string strFullLog = DateTime.Now.ToString("HH:mm:ss") + " (" + logCode.ToString() + ")" + " : " + strLog;
            string strFullLog = string.Format("[{0}] >>> {1}", DateTime.Now.ToShortDateString() + "  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffff"), strLog);

            lock (thisLock)
            {
                StreamWriter sw = new StreamWriter(strFullName, true, System.Text.Encoding.UTF8, 4096);
                sw.WriteLine(strFullLog);
                sw.Close();
            }
        }

        public enum LogCode
        {
            Infomation = 0,
            Success = 1,
            Error = -1,
            Failure = -2,
            Warning = -10,
            SystemError = -101,
            ApplicationError = -201
        }
    }

}
