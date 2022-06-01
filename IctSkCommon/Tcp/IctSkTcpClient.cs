using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Tcp
{
    public class IctSkTcpClient
    {
        public event DelReceiveBytesData OnReceiveData;
        public event DelOnSocketEvent OnSocketConnect;

        public int RECEIVE_BYTE = 1460;
        string ip;
        int port;
        
        TcpClient client;
        NetworkStream stream;

        /// <summary>
        /// 연결 확인
        /// </summary>
        public bool Connected
        {
            get
            {
                bool value = false;

                if (client != null)
                    value = client.Connected;

                return value;
            }
        }

        public IctSkTcpClient(string ip, int port)
        {
            this.ip = ip;
            this.port = port;
        }

        /// <summary>
        /// 전송하기
        /// </summary>
        /// <param name="data"></param>
        /// <param name="nLen"></param>
        public void Send(byte[] data, int nLen)
        {
            if (!Connected)
                return;

            try
            {
                stream.Write(data, 0, data.Length);

            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 데이터 수신 대기
        /// </summary>
        protected void ReceiveProcess()
        {
            while (true)
            {
                try
                {
                    if (client.Connected)
                    {
                        byte[] receiveData = new byte[RECEIVE_BYTE];
                        int got = stream.Read(receiveData, 0, receiveData.Length);

                        if (got <= 0)
                        {
                            EndSocket("연결 종료");
                            break;
                        }

                        if (OnReceiveData != null)
                            OnReceiveData.Invoke(receiveData, got);
                    }
                    else
                    {
                        EndSocket("연결 종료");
                        break;
                    }
                        

                    
                }
                catch (Exception e)
                {
                    EndSocket(e.Message);
                    break;
                }
            }
        }

        protected void EndSocket(string msg)
        {
            System.Diagnostics.Debug.WriteLine($"**** EndSocket 연결 종료 : {ip}:{port}, {msg}");

            if(OnSocketConnect != null)
                OnSocketConnect.Invoke(new EventSocketData(false, ip, port, msg));
            Close();
        }
            

        /// <summary>
        /// 연결 하기
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            bool result = true;

            try
            {
                client = new TcpClient(ip, port);
                stream = client.GetStream();
                if(OnSocketConnect != null)
                    OnSocketConnect.Invoke(new EventSocketData(true, ip, port));

                Task.Run(new Action(ReceiveProcess));
            }
            catch(Exception e)
            {
                System.Console.WriteLine(e.Message);
                result = false;
                if(OnSocketConnect != null)
                    OnSocketConnect.Invoke(new EventSocketData(false, ip, port, "error : 연결 실패!"));

            }

            return result;
        }

        /// <summary>
        /// 연결 종료
        /// </summary>
        public void Close()
        {
            if (stream != null)
            {
                stream.Close();
                stream.Dispose();
            }

            if (client != null)
            {
                client.Close();
            }
        }
    }
}
