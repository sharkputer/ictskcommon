using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace IctSkUtils.Network
{
    /// <summary>
    /// 클라이언트 소켓 클래스
    /// </summary>
    public class AsyncClientSocket
    {
        public event DelReceiveData OnReceiveData = null;
        public event DelDisconnect OnDisconnect = null;

        protected AsyncServerSocket serverSocket;
        protected Socket clientSocket;
        protected EndPoint endPoint;
        protected string ip;
        protected int port;

        protected byte[] BufferData = new byte[512 * 1024];

        public String mRecvData { set; get; }

        /// <summary>
        /// 클라이언트 접속 정보 
        /// </summary>
        public EndPoint EndPoint
        {
            get
            {
                return endPoint;
            }
        }

        /// <summary>
        /// 접속 여부
        /// </summary>
        public bool Connected
        {
            get
            {
                return clientSocket.Connected;
            }
        }

        /// <summary>
        /// 클라이언트 아이피
        /// </summary>
        public string Ip
        {
            get
            {
                return ip;
            }
        }

        /// <summary>
        /// 클라이언트 포트
        /// </summary>
        public int Port
        {
            get
            {
                return port;
            }
        }

        /// <summary>
        /// 서버 클래스와 연결된 클라이언트 정보 전달하여 인스턴스 생성
        /// </summary>
        /// <param name="server"></param>
        /// <param name="client"></param>
        public AsyncClientSocket(AsyncServerSocket server, Socket client)
        {
            mRecvData = "";

            this.serverSocket = server;
            this.clientSocket = client;
            endPoint = client.RemoteEndPoint;

            IPEndPoint ipEndPoint = client.RemoteEndPoint as IPEndPoint;
            ip = ipEndPoint.Address.ToString();
            port = ipEndPoint.Port;

            clientSocket.NoDelay = true;

            // 수신 대기
            clientSocket.BeginReceive(BufferData, 0, BufferData.Length, SocketFlags.None, new AsyncCallback(DataReceived), null);
        }

        /// <summary>
        /// 데이터 수신
        /// </summary>
        /// <param name="arg"></param>
        protected void DataReceived(IAsyncResult arg)
        {
            //데이터 읽고 분석
            int CommandSize = 0;
            try
            {
                CommandSize = clientSocket.EndReceive(arg);
            }
            catch
            {
                System.Console.WriteLine("clientSocket.EndReceive() exception!!");
                Close();
                return;
            }

            try
            {

                //클라이언트 접속 끊어지면 0이다.
                if (CommandSize == 0)
                {
                    Close();
                    return;
                }
            
                //수신 받은 데이터 
                string receiveData = Encoding.Default.GetString(BufferData, 0, CommandSize);
                mRecvData += receiveData;

                if (OnReceiveData == null)
                    serverSocket.ReceiveData(this, BufferData, CommandSize);
                else
                    OnReceiveData(this, BufferData, CommandSize);

            
                // 다시 수신 대기
                clientSocket.BeginReceive(BufferData, 0, BufferData.Length, SocketFlags.None, new AsyncCallback(DataReceived), null);
            }
            catch
            {
                Close();
                return;
            }
        }

        /// <summary>
        /// 클라이언트 데이터 전송
        /// </summary>
        /// <param name="data"></param>
        public void Send(byte[] data)
        {
            if (data == null || data.Length == 0)
                return;
            try
            {
                clientSocket.Send(data);
            }
            catch
            {
                Close();
            }
        }

        /// <summary>
        /// 종료, 서버측에서 Disconnect() 클라이언트에선 Close()
        /// RemoveClient 무한루프 문제 처리
        /// </summary>
        protected void Close()
        {
            serverSocket.RemoveClient(this);
        }

        /// <summary>
        /// 종료
        /// </summary>
        public void Disconnect()
        {
            if (clientSocket == null) return;

            if (clientSocket != null && clientSocket.Connected)
                clientSocket.Close();

            clientSocket = null;

            if (OnDisconnect != null)
                OnDisconnect(this);

        }
    }
}
