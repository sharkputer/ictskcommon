using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Utils
{
    public class IctSkUtils
    {
        public static String GetMyIP()
        {
            String strMyIP = "";

            IPAddress[] localIPs = Dns.GetHostAddresses(Dns.GetHostName());
            foreach (IPAddress addr in localIPs)
            {
                if (addr.AddressFamily == AddressFamily.InterNetwork)
                {
                    strMyIP = addr.ToString();
                }
            }

            return strMyIP;
        }

        /// <summary>
        /// ping 보내기
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        public static bool SendPing(string ip, int port)
        {
            bool result = false;

            try
            {
                TcpClient client = new TcpClient(ip, port);
                result = true;
            }
            catch { }

            return result;
        }

        /// <summary>
        /// ping 보내기
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        public static bool SendPing(string ip)
        {
            bool result = false;

            try
            {
                //IP Address 할당 
                IPAddress ipAddress = IPAddress.Parse(ip);

                Ping pingSender = new Ping();
                PingOptions options = new PingOptions();

                // Use the default Ttl value which is 128,
                // but change the fragmentation behavior.
                options.DontFragment = true;

                // Create a buffer of 32 bytes of data to be transmitted.
                string data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                byte[] buffer = Encoding.ASCII.GetBytes(data);
                int timeout = 120;
                PingReply reply = pingSender.Send(ipAddress, timeout, buffer, options);

                if (reply.Status == IPStatus.Success)
                {
                    result = true;
                }
            }
            catch { }

            return result;
        }

        private static readonly DateTime _dt1970 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// Convert a UNIX/POSIX time given as a double to MS .NET DateTime representation
        /// </summary>
        /// <param name="millisec">Number of milliseconds since UNIX Epoch (Jan 1st 1970)</param>
        /// <returns>A DateTime representing the same time</returns>
        public static DateTime EpochFromDouble_millisec(double millisec)
        {
            DateTime dt = _dt1970 + new TimeSpan((long)millisec * 10000);
            dt = dt.ToLocalTime();
            return dt;
        }

        /// <summary>
        /// Convert a UNIX/POSIX time given as an integer to MS .NET DateTime representation
        /// </summary>
        /// <param name="millisec">Number of milliseconds since UNIX Epoch (Jan 1st 1970)</param>
        /// <returns>A DateTime representing the same time</returns>
        public static DateTime EpochFromInt_millisec(int millisec)
        {
            DateTime dt = _dt1970 + new TimeSpan((long)millisec * 10000);
            dt = dt.ToLocalTime();
            return dt;
        }

        public static DateTime EpochFromInt(int sec)
        {
            DateTime dt = _dt1970 + new TimeSpan((long)sec * 10000000);
            dt = dt.ToLocalTime();
            return dt;
        }


        /// <summary>
        /// Convert a UNIX/POSIX time given as an integer to MS .NET DateTime representation
        /// </summary>
        /// <param name="millisec">Number of milliseconds since UNIX Epoch (Jan 1st 1970)</param>
        /// <returns>A DateTime representing the same time</returns>
        public static DateTime EpochFromLong_millisec(long millisec)
        {
            DateTime dt = _dt1970 + new TimeSpan(millisec * 10000);
            dt = dt.ToLocalTime();
            return dt;
        }
        /// <summary>
        /// Convert a UNIX/POSIX time given as a string representing a number to MS .NET DateTime representation
        /// </summary>
        /// <param name="millisec">Number of milliseconds since UNIX Epoch (Jan 1st 1970)</param>
        /// <returns>A DateTime representing the same time</returns>
        public static DateTime EpochFromString_millisec(string millisec)
        {
            DateTime dt = _dt1970 + new TimeSpan(long.Parse(millisec, NumberStyles.Integer) * 10000);
            dt = dt.ToLocalTime();
            return dt;
        }

        /// <summary>
        /// Convert an MS .NET DateTime to a double representing the elapsed number of milliseconds since UNIX Epoch
        /// </summary>
        /// <param name="time">A date and a time</param>
        /// <returns>Number of milliseconds since UNIX Epoch corresponding to the input time</returns>
        public static double EpochToDouble_millisec(DateTime time)
        {
            return (double)(time.ToUniversalTime() - _dt1970).Ticks / 10000;
        }

        /// <summary>
        /// Convert an MS .NET DateTime to an integer representing the elapsed number of milliseconds since UNIX Epoch
        /// </summary>
        /// <param name="time">A date and a time</param>
        /// <returns>Number of milliseconds since UNIX Epoch corresponding to the input time</returns>
        public static int EpochToInt_millisec(DateTime time)
        {
            return (int)((time.ToUniversalTime() - _dt1970).Ticks / 10000);
        }

        public static int EpochToInt(DateTime time)
        {
            return (int)((time.ToUniversalTime() - _dt1970).Ticks / 10000000);
        }

        /// <summary>
        /// Second, Millisec을 DateTime 값으로 변환
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime EpochParseIntToDateTime_millisec(int time, int millisec)
        {
            DateTime result = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            return result.AddSeconds(time).AddMilliseconds(millisec).ToLocalTime();
        }

        /// <summary>
        /// Second, Millisec을 double 값으로 변환
        /// </summary>
        /// <param name="time"></param>
        /// <param name="millisec"></param>
        /// <returns></returns>
        public static double EpochParseIntToDouble_millisec(int time, int millisec)
        {
            double result = (time * 1000.0) + millisec;
            return result;
        }


        /// <summary>
        /// Convert an MS .NET DateTime to a long representing the elapsed number of milliseconds since UNIX Epoch
        /// </summary>
        /// <param name="time">A date and a time</param>
        /// <returns>Number of milliseconds since UNIX Epoch corresponding to the input time</returns>
        public static long EpochToLong(DateTime time)
        {
            return (long)(time.ToUniversalTime() - _dt1970).Ticks / 10000;
        }


    }
}
