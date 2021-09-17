using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IctSkCommon.Client
{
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



        TimeOutSocket connSock = new TimeOutSocket();
        string ip = string.Empty;
        int port = 0;
        public synTcp(string ip, int port)
        {
            this.ip = ip;
            this.port = port;
        }

        public byte[] send(byte[] data, int ConnTimeoutMSec = 10000, int RecvTimeOutMSec = 10000)
        {
            byte[] RecvData = null;
            TcpClient tcpclient = null;
            NetworkStream stream = null;
            try
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);

                tcpclient = connSock.Connect(remoteEndPoint, ConnTimeoutMSec);
                tcpclient.ReceiveTimeout = RecvTimeOutMSec;

                stream = tcpclient.GetStream();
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
                    stream.Close();
                    tcpclient.Close();
                }
                catch { }
            }

            return RecvData;
        }


    }
}
