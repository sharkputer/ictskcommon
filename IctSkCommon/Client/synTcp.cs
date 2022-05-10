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

        public WatsonTcpClient Client = null;

        public bool IsConnected { get; set; } = false;
        public bool IsSuccess { get; set; } = false;
        public Exception Ex { get; set; }

        public List<byte> Response = new List<byte>();
        public string ResponseText
        {
            get
            {
                byte[] Bytes = new byte[Response.Count];

                for (int i = 0; i < Response.Count; i++)
                {
                    Bytes[i] = Response[i];
                }

                return BitConverter.ToString(Bytes);
            }
        }

        #endregion

        #region [ Fucn ]

        public virtual void ServerConnected(object sender, ConnectionEventArgs args)
        {
            IsConnected = true;
        }

        public virtual void ServerDisconnected(object sender, DisconnectionEventArgs args)
        {
            IsConnected = false;
        }

        public virtual void MessageReceived(object sender, MessageReceivedEventArgs args)
        {
            foreach (byte res in args.Data)
                Response.Add(res);
        }

        public virtual void ExceptionThrowed(object sender, ExceptionEventArgs args)
        {
            //throw args.Exception;
            Ex = args.Exception;
        }

        public void Connect()
        {
            if (Client != null)
            {
                try { Client.Connect(); }
                catch(Exception ex) { Ex = ex; }               
            }
        }

        public void Disconnect()
        {
            if (Client.Connected)
            {
                try { Client.Dispose(); }
                catch { }
            }
        }

        public void Send(byte[] data)
        {
            if (Client.Connected)
            {
                try { Client.Send(data); }
                catch { }               
            }
        }

        #endregion

        public TcpCommon(string ip, int port)
        {
            Client = new WatsonTcpClient(ip, port);

            Client.Events.ServerConnected += ServerConnected;
            Client.Events.ServerDisconnected += ServerDisconnected;
            Client.Events.MessageReceived += MessageReceived;
            Client.Events.ExceptionEncountered += ExceptionThrowed;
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

        public byte[] send(byte[] data, int timeout = 15000)
        {
            byte[] RecvData = null;
            TcpClient tcpclient = null;
            NetworkStream stream = null;
            try
            {
                //IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);

                tcpclient = new TcpClient(ip, port);
                tcpclient.ReceiveTimeout = timeout;
                stream = tcpclient.GetStream();

                if (!tcpclient.Connected)
                {
                    LogFile.WriteLog($"send() Error : {ip}:{port} -> Connected Failed", "synTcpError");
                    return RecvData;
                }

                stream.Write(data, 0, data.Length);

                RecvData = new byte[4096];
                stream.Read(RecvData, 0, RecvData.Length);



            }
            catch (Exception e)
            {
                RecvData = null;
                LogFile.WriteLog($"send() Error : {ip}:{port} -> {e.Message}", "synTcpError");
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
