using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkUtils.Network
{
    /// <summary>
    /// 소켓 이벤트 데이터 전달하기 위한 클래스
    /// </summary>
    public class EventSocketData
    {
        bool connected;
        string message;
        string ip;
        int port;

        public EventSocketData(bool connected, string ip, int port)
        {
            this.connected = connected;
            this.ip = ip;
            this.port = port;
            this.message = null;
        }

        public EventSocketData(bool connected, string ip, int port, string message)
        {
            this.connected = connected;
            this.ip = ip;
            this.port = port;
            this.message = message;
        }

        public string Ip
        {
            get
            {
                return ip;
            }
        }

        public int Port
        {
            get
            {
                return port;
            }
        }

        public bool Connected
        {
            get
            {
                return connected;
            }
        }

        public string Message
        {
            get
            {
                return message;
            }
        }

    }
}
