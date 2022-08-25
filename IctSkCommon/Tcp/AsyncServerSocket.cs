using IctSkCommon.Utils.ThreadSafe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Tcp
{
    /// <summary>
    /// 소켓 서버 클래스
    /// </summary>
    public class AsyncServerSocket
    {
        /// <summary>
        /// 클라이언트 접속 이벤트
        /// </summary>
        public event DelOnSocketEvent OnNewClientConnect = null;

        /// <summary>
        /// 클라이언트 접속 종료 이벤트
        /// </summary>
        public event DelOnDisconnectedServer OnClientDisconnect = null;


        /// <summary>
        /// 데이터 수신 이벤트(바이트 배열)
        /// </summary>
        public event DelServerReceiveData OnReceiveData = null;

        //서버 리스너
        protected TcpListener tcpListener;

        //클라이언트 리스트
        protected ConcurrentList<AsyncClientSocket> clientList = new ConcurrentList<AsyncClientSocket>();

        //강제 종료 플래그
        protected bool shutdown = false;

        /// <summary>
        /// 실행 여부 
        /// </summary>
        public bool IsStarted
        {
            get { return tcpListener != null; }
        }

        /// <summary>
        /// 포트
        /// </summary>
        public int Port { set; get; }

        /// <summary>
        /// 접속자 제한수
        /// </summary>
        public int MaxConnect { set; get; }

        /// <summary>
        /// 접속된 클라이언트 리스트
        /// </summary>
        public ConcurrentList<AsyncClientSocket> ClientList
        {
            get
            {
                return clientList;
            }
        }

        public AsyncServerSocket()
        {
            MaxConnect = 1000;
        }

        /// <summary>
        /// 서버 시작
        /// </summary>
        /// <returns></returns>
        public void Start()
        {
            try
            {
                //이미 실행중이면 종료
                Stop();

                /*
                bool isAvailable = true;

                IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
                TcpConnectionInformation[] tcpConnInfoArray = iPGlobalProperties.GetActiveTcpConnections();
                foreach(TcpConnectionInformation tcpi in tcpConnInfoArray)
                {
                    if(tcpi.LocalEndPoint.Port == Port)
                    {
                        isAvailable = false;
                        break;
                    }
                }
                */

                //서버 실행
                tcpListener = new TcpListener(IPAddress.Any, Port);
                tcpListener.Start(MaxConnect);
                shutdown = false;

                // 클라이언트 연결 대기
                tcpListener.BeginAcceptSocket(new AsyncCallback(NewClientSocketArrived), null);
            }
            catch (SocketException Ex)
            {
                throw Ex;
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// 서버 중지
        /// </summary>
        public void Stop()
        {
            //리스너가 살아 있다면 리스트들 모두 접속해제 하고 삭제하고 중지 시키기
            if (tcpListener != null)
            {
                try
                {
                    //ClientList.ForEach((socket) =>
                    //{
                    //    socket.Disconnect();
                    //    socket = null;
                    //});
                    for (int i = 0; i < ClientList.Count; i++)
                    {
                        ClientList[i].Disconnect();
                        ClientList[i] = null;
                    }
                }
                catch(Exception ex)
                {
                    ClientList.Clear();
                    shutdown = true;
                    tcpListener.Stop();

                    tcpListener = null;
                    return;
                }

                ClientList.Clear();
                shutdown = true;
                tcpListener.Stop();
            }

            tcpListener = null;


            GC.Collect();
        }

        /// <summary>
        /// 클라이언트 리스트에서 삭제
        /// </summary>
        /// <param name="client"></param>
        public void RemoveClient(AsyncClientSocket client)
        {
            if (client == null) return;

            //리스트에서 제거
            ClientList.Remove(client);

            //종료 이벤트 발생
            if (OnClientDisconnect != null)
                OnClientDisconnect.Invoke(client.Ip);

            client.Disconnect();
            client = null;
        }



        /// <summary>
        /// 데이터 수신 받음
        /// </summary>
        public void ReceiveData(AsyncClientSocket client, byte[] data, int nLen)
        {
            if(OnReceiveData != null)
                OnReceiveData.Invoke(client, data, nLen);
        }

        
        /// <summary>
        /// 새로운 클라이언트 접속
        /// </summary>
        /// <param name="arg"></param>
        protected void NewClientSocketArrived(IAsyncResult arg)
        {
            ProcNewClientSocket(arg);

            try
            {
                //매개변수를 형변환 해서 처리 하지 않고 멤버변수인 tcpListener를 사용해서 
                //처리 하면 쓰레드간의 동기화 문제로 널값 오류 발생함.
                if (tcpListener == null)
                    return;

                if (shutdown)
                    return;
                //TcpListener listener = arg.AsyncState as TcpListener;
                //if (listener == null)
                //    return;

                // 다시 클라이언트 연결 대기
                tcpListener.BeginAcceptSocket(new AsyncCallback(NewClientSocketArrived), null);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        protected async Task ProcNewClientSocket(IAsyncResult arg)
        {
            
            try
            {

                //새로 소켓 생성
                Socket newSocket = tcpListener.EndAcceptSocket(arg);
                AsyncClientSocket newClient = new AsyncClientSocket(this, newSocket);

                //리스트에 추가
                ClientList.Add(newClient);

                //접속 이벤트 발생
                if (newClient != null && OnNewClientConnect != null)
                    OnNewClientConnect.Invoke(new EventSocketData(newClient.Connected, newClient.Ip, newClient.Port));

            }
            catch (Exception Ex)
            {
                System.Diagnostics.Debug.WriteLine("Exception = " + Ex.Message);

            }
        }

    }
}
