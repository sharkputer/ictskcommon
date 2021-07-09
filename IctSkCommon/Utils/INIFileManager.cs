using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace IctSkCommon.Utils
{
    /// <summary>
    /// INI Load / Save를 위한 Util 클래스
    /// </summary>
    public class INIFileManager
    {
        #region Dll Import "Kernel32"

        [DllImport("kernel32", SetLastError = true)]
        public static extern bool WritePrivateProfileString(string lpAppName, string lpKeyName, string lpString, string lpFileName);


        [DllImport("kernel32", SetLastError = true)]
        public static extern uint GetPrivateProfileInt(string lpAppName, string lpKeyName, int nDefault, string lpFileName);


        [DllImport("kernel32", SetLastError = true)]
        public static extern int GetPrivateProfileString(string lpAppName, string lpKeyName, string lpDefault, StringBuilder lpReturnedString, int nSize, string lpFileName);

        #endregion


        #region 실제 사용 함수들

        public static string GetIniString(string lpAppName, string lpKeyName, string lpDefault, string lpFileName)
        {
            StringBuilder sb = new StringBuilder(255);
            GetPrivateProfileString(lpAppName, lpKeyName, lpDefault, sb, 255, lpFileName);
            return sb.ToString();
        }

        public static int GetIniInt(string lpAppName, string lpKeyName, int nDefault, string lpFileName)
        {
            return (int)GetPrivateProfileInt(lpAppName, lpKeyName, nDefault, lpFileName);
        }


        public static bool SetIniString(string lpAppName, string lpKeyName, string lpString, string lpFileName)
        {
            return WritePrivateProfileString(lpAppName, lpKeyName, lpString, lpFileName);
        }


        public static bool SetIniInt(string lpAppName, string lpKeyName, int value, string lpFileName)
        {
            return WritePrivateProfileString(lpAppName, lpKeyName, value.ToString(), lpFileName);
        }

        #endregion
    }

    public class Define
    {
        public const string SETTING_INI = @".\config.ini";

    }
}