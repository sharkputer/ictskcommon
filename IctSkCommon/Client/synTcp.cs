using IctSkCommon.Tcp;
using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WatsonTcp;

namespace IctSkCommon.Client
{
    public class TcpCommon
    {
        #region [ Prop ]

        

        public bool IsConnected { get; set; } = false;
        public bool IsSuccess { get; set; } = false;
        public Exception Ex { get; set; }
        readonly int ZeroSkipMax = 10;

        public List<byte> Response = new List<byte>();
        public string ResponseText
        {
            get
            {
                byte[] Bytes = new byte[Response.Count];

                int ZeroSkipCount = 0;
                int StopPos = 0;

                for (int i = 0; i < Response.Count; i++)
                {
                    Bytes[i] = Response[i];

                    if (Response[i] == 0)
                        ZeroSkipCount++;
                    else
                        ZeroSkipCount = 0;

                    if (ZeroSkipCount == ZeroSkipMax)
                    {
                        StopPos = i;
                        break;
                    }

                }

                return BitConverter.ToString(Bytes, 0, StopPos - ZeroSkipMax + 1);
            }
        }

        #endregion

        #region [ Fucn IctSkTcpClient ]

        public synTcp Client = null;

        //public void Connect()
        //{
        //    if (Client != null)
        //    {
        //        try { Client.Connect(); }
        //        catch (Exception ex) { Ex = ex; }
        //    }
        //}

        //public void Disconnect()
        //{
        //    if (Client.Connected)
        //    {
        //        try { Client.Dispose(); }
        //        catch { }
        //    }
        //}

        public void Send(byte[] data, int recvlen, bool MustWrite = false)
        {
            try
            {
                byte[] Res = Client.send(data, recvlen, MustWrite, 5000);

                if (Res != null)
                {
                    foreach (byte bt in Res)
                    {
                        Response.Add(bt);
                    }
                }
            }
            catch(Exception ex)
            {
                Ex = ex;
                IsSuccess = false;
            }
        }

        #endregion

        #region [ Fucn IctSkTcpClient ]

        //public IctSkTcpClient Client = null;

        //public delegate void DelReceiveCheckData();
        //public event DelReceiveCheckData OnReceiveCheck;

        //public void Connect()
        //{
        //    if (Client != null)
        //    {
        //        try { Client.Connect(); }
        //        catch (Exception ex) { Ex = ex; }
        //    }
        //}

        //public void Disconnect()
        //{
        //    if (Client.Connected)
        //    {
        //        try { Client.Close(); }
        //        catch { }
        //    }
        //}

        //public void Send(byte[] data)
        //{
        //    Client.Send(data, data.Length);
        //}

        //public void RecvEvent(byte[] data, int len)
        //{
        //    for (int i = 0; i < len; i++)
        //        Response.Add(data[i]);

        //    OnReceiveCheck.Invoke();
        //}

        #endregion

        #region [ Fucn Watson ]

        //public WatsonTcpClient Client = null;

        //public virtual void ServerConnected(object sender, ConnectionEventArgs args)
        //{
        //    IsConnected = true;
        //}

        //public virtual void ServerDisconnected(object sender, DisconnectionEventArgs args)
        //{
        //    IsConnected = false;
        //}

        //public virtual void MessageReceived(object sender, MessageReceivedEventArgs args)
        //{
        //    foreach (byte res in args.Data)
        //        Response.Add(res);
        //}

        //public virtual void ExceptionThrowed(object sender, ExceptionEventArgs args)
        //{
        //    //throw args.Exception;
        //    Ex = args.Exception;
        //}

        //public void Connect()
        //{
        //    if (Client != null)
        //    {
        //        try { Client.Connect(); }
        //        catch(Exception ex) { Ex = ex; }               
        //    }
        //}

        //public void Disconnect()
        //{
        //    if (Client.Connected)
        //    {
        //        try { Client.Dispose(); }
        //        catch { }
        //    }
        //}

        //public void Send(byte[] data)
        //{
        //    if (Client.Connected)
        //    {
        //        try { Client.Send(data); }
        //        catch { }               
        //    }
        //}

        #endregion

        public TcpCommon(string ip, int port)
        {
            //Client = new WatsonTcpClient(ip, port);

            //Client.Events.ServerConnected += ServerConnected;
            //Client.Events.ServerDisconnected += ServerDisconnected;
            //Client.Events.MessageReceived += MessageReceived;
            //Client.Events.ExceptionEncountered += ExceptionThrowed;
            //Client.Callbacks.SyncRequestReceived = SyncRequestReceived;

            //Client = new IctSkTcpClient(ip, port);
            //Client.OnReceiveData += RecvEvent;

            Client = new synTcp(ip, port);
        }


    }

    public class synTcp
    {
        /// <summary>
        /// Timeout TCP Client
        /// </summary>
        class TimeOutSocket
        {
            bool IsConnectionSuccessful = false;
            Exception socketexception;
            ManualResetEvent TimeoutObject = new ManualResetEvent(false);

            public TcpClient Connect(IPEndPoint remoteEndPoint, int timeoutMSec)
            {
                TimeoutObject.Reset();
                socketexception = null;

                string serverip = Convert.ToString(remoteEndPoint.Address);
                int serverport = remoteEndPoint.Port;
                TcpClient tcpclient = new TcpClient();

                tcpclient.BeginConnect(serverip, serverport, new AsyncCallback(CallBackMethod), tcpclient);

                if (TimeoutObject.WaitOne(timeoutMSec, false))
                {
                    if (IsConnectionSuccessful)
                    {
                        return tcpclient;
                    }
                    else
                    {
                        throw socketexception;
                    }
                }
                else
                {
                    tcpclient.Close();
                    throw new TimeoutException("Connect TimeOut Exception");
                }
            }

            private void CallBackMethod(IAsyncResult asyncresult)
            {
                try
                {
                    IsConnectionSuccessful = false;
                    TcpClient tcpclient = asyncresult.AsyncState as TcpClient;

                    if (tcpclient.Client != null)
                    {
                        tcpclient.EndConnect(asyncresult);
                        IsConnectionSuccessful = true;
                    }
                }
                catch (Exception ex)
                {
                    IsConnectionSuccessful = false;
                    socketexception = ex;
                }
                finally
                {
                    TimeoutObject.Set();
                }
            }
        }



        //TimeOutSocket connSock = new TimeOutSocket();
        string ip = string.Empty;
        int port = 0;
        public synTcp(string ip, int port)
        {
            this.ip = ip;
            this.port = port;
        }

        public byte[] send(byte[] data, int recvlen, bool MustWrite = false, int timeout = 15000)
        {
            byte[] RecvData = null;
            TcpClient tcpclient = null;
            NetworkStream stream = null;
            try
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);

                tcpclient = new TcpClient();
                tcpclient.ReceiveTimeout = timeout;

                tcpclient.Connect(remoteEndPoint);

                if (!tcpclient.Connected)
                {
                    //LogFile.WriteLog($"send() Error : {ip}:{port} -> Connected Failed", "synTcpError");
                    throw new Exception($"send() Error : {ip}:{port} -> Connected Failed");
                    
                }



                stream = tcpclient.GetStream();


                stream.Write(data, 0, data.Length);

                /// 바로 스트림에 Write를 할경우 임베디드 장비들은 해당 데이터를 못 받을 수 있으므로 응답데이터가 있을 때까지 주기적으로 시도한다.
                /// 관악구청의 2개의 애드트로닉스 전광판에 해당 위의 현상 발생 (N2003, N6002)
                if (MustWrite)
                {
                    int MaxCnt = 10;
                    int Cnt = 0;
                    while (!stream.DataAvailable)
                    {
                        Thread.Sleep(TimeSpan.FromMilliseconds(500));
                        stream.Write(data, 0, data.Length);

                        Cnt++;
                        if (Cnt >= MaxCnt)
                            break;
                    }
                }

                RecvData = new byte[1460];
                int RecvDataPos = 0;

                int Ret = 0;
                byte[] RecvOnce = new byte[1460];

                while ((Ret >= 0) &&
                    ((RecvDataPos + 1) < recvlen))
                {
                    Ret = stream.Read(RecvOnce, 0, RecvOnce.Length);

                    if (Ret < 0)
                        break;

                    Array.Copy(RecvOnce, 0, RecvData, RecvDataPos, Ret);
                    RecvDataPos += Ret;
                    Array.Clear(RecvOnce, 0, RecvOnce.Length);
                    Thread.Sleep(TimeSpan.FromMilliseconds(100));
                }

            }
            catch (Exception e)
            {
                throw new Exception($"send() Error : {ip}:{port} -> {e.Message}");
                
                //LogFile.WriteLog($"send() Error : {ip}:{port} -> {e.Message}", "synTcpError");
            }
            finally
            {
                try
                {
                    if (stream != null)
                    {
                        stream.Close();
                        stream.Dispose();
                    }

                    if (tcpclient != null)
                    {
                        tcpclient.Close();
                    }

                }
                catch { }
            }

            return RecvData;
        }


    }
}
