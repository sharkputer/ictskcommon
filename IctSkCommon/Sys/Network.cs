using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Sys
{
    public static class Network
    {

        #region [Single]

        public static string GetName(NetworkInterface network)
        {
            return network.Name;
        }

        public static string GetIP()
        {
            string result = "";
            var ipentry = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());

            foreach (var ip in ipentry.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    result = ip.ToString();
                    break;
                }
            }

            return result;
        }

        public static string GetIP(NetworkInterface network)
        {
            string IP = "";

            if (network.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                network.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
            {
                foreach (UnicastIPAddressInformation ip in network.GetIPProperties().UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        IP = ip.Address.ToString();
                    }
                }
            }

            return IP;
        }

        public static string GetSubnetMask(NetworkInterface network)
        {
            string SubnetMask = "";

            if (network.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                network.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
            {
                foreach (UnicastIPAddressInformation ip in network.GetIPProperties().UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        SubnetMask = ip.IPv4Mask.ToString();
                    }
                }
            }

            return SubnetMask;
        }

        public static string GetGateway(NetworkInterface network)
        {
            string Gateway = "";

            if (network.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                network.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
            {


                foreach (GatewayIPAddressInformation gateway in network.GetIPProperties().GatewayAddresses)
                {
                    if (gateway.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        Gateway = gateway.Address.ToString();
                    }
                }
            }

            return Gateway;
        }

        public static string GetMacAddress(NetworkInterface network, string DivLetter = ":")
        {

            string MacAddress = network.GetPhysicalAddress().ToString();

            for (int i = 2; i < MacAddress.Length; i += 3)
            {
                MacAddress = MacAddress.Insert(i, DivLetter);
            }

            return MacAddress;
        }

        #endregion

        #region [List]

        public static List<string> GetMacAddressList(string DivLetter = ":")
        {
            List<string> MacAddressList = new List<string>();

            foreach (NetworkInterface network in NetworkInterface.GetAllNetworkInterfaces())
            {
                string mac = network.GetPhysicalAddress().ToString();

                for (int i = 2; i < mac.Length; i += 3)
                {
                    mac = mac.Insert(i, DivLetter);
                }

                mac = mac.ToLower();

                MacAddressList.Add(mac);
            }

            return MacAddressList;
        }

        public static List<string> GetIPList()
        {
            List<string> IPList = new List<string>();

            var ipentry = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());

            foreach (var ip in ipentry.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    IPList.Add(ip.ToString());
                }
            }

            return IPList;
        }

        #endregion

        public static bool IsTcpPortAvailable(string tcpIP, int tcpPort)
        {
            var ipgp = IPGlobalProperties.GetIPGlobalProperties();

            // Check ActiveConnection ports
            TcpConnectionInformation[] conns = ipgp.GetActiveTcpConnections();
            foreach (var cn in conns)
            {
                if (cn.LocalEndPoint.Address.ToString() == tcpIP &&
                    cn.LocalEndPoint.Port == tcpPort) 
                {
                    return false;
                }
            }

            // Check LISTENING ports
            IPEndPoint[] endpoints = ipgp.GetActiveTcpListeners();
            foreach (var ep in endpoints)
            {
                if (ep.Address.ToString() == tcpIP &&
                    ep.Port == tcpPort)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
