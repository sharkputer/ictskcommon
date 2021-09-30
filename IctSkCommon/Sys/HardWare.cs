using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Sys
{
    public static class HardWare
    {
        #region [List]

        public static List<string> GetMainBoardSerialNumberList()
        {
            List<string> MainBoardSerialNumberList = new List<string>();

            string query = "SELECT * FROM Win32_BaseBoard";

            ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

            foreach (ManagementObject obj in searcher.Get())
            {
                MainBoardSerialNumberList.Add(obj.GetPropertyValue("SerialNumber").ToString());
            }

            return MainBoardSerialNumberList;
        }

        public static List<string> GetCPUIDList()
        {
            List<string> CPUIDList = new List<string>();

            string query = "SELECT * FROM Win32_Processor";

            ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

            foreach (ManagementObject obj in searcher.Get())
            {
                CPUIDList.Add(obj.GetPropertyValue("ProcessorId").ToString());
            }

            return CPUIDList;
        }

        #endregion
    }
}
