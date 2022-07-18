using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IctSkCommon.Utils
{
    public static class Security
    {
        public static class Encryption
        {
            public static string SHA256Hash(string input)
            {
                SHA256 sha = new SHA256Managed();
                byte[] hash = sha.ComputeHash(Encoding.ASCII.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.AppendFormat("{0:x2}", b);
                }

                return sb.ToString();
            }
        }

        public static class Decryption
        {

        }

        public static class License
        {
            public static bool IsCorrectMac(string LicenseHeader, string LicensePath = @"Setting\License.ini")
            {
                bool result = false;

                try
                {
                    string INIPath = AppDomain.CurrentDomain.BaseDirectory + LicensePath;
                    string INILicenseValue = Setting.INI.GetValue("License", "key", INIPath);

                    List<string> CurrentComputerLicenseList = new List<string>();
                    foreach (string mac in Sys.Network.GetMacAddressList())
                    {
                        CurrentComputerLicenseList.Add(Encryption.SHA256Hash($"{LicenseHeader}{mac}"));
                    }

                    foreach (string CurrentComputerLicense in CurrentComputerLicenseList)
                    {
                        if (INILicenseValue == CurrentComputerLicense)
                        {
                            result = true;
                        }
                    }

                }
                catch (Exception e)
                {
                    result = false;
                }

                return result;
            }
        }
    }
}
