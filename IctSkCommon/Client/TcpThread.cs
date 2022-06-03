using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IctSkCommon.Client
{
    /// <summary>
    /// 최대 500개까지 제한
    /// </summary>
    public class TcpThreadList
    {
        public TcpThreadList() { }

        Dictionary<string, TcpThread> TList = new Dictionary<string, TcpThread>();

        public void send(string ip, int port, byte[] data, TcpThread.RecvFunc recvfunc)
        {
            string host = $"{ip}:{port}";

            if (!(TList.ContainsKey(host)))
            {
                TList.Add(host, new TcpThread(ip, port));
            }


            TList[host].AddData(new Tuple<byte[], TcpThread.RecvFunc>(data, recvfunc));
        }


    }

    public class TcpThread
    {
        public TcpThread(string ip, int port)
        {
            this.ip = ip;
            this.port = port;
            RunThread();
        }

        ~TcpThread()
        {
            IsThreadContinue = false;
            thread.Join();
        }

        string ip = string.Empty;
        int port = 0;

        public delegate void RecvFunc(byte[] data);
        //Queue<byte[]> dataqueue = new Queue<byte[]>();
        Queue<Tuple<byte[], RecvFunc>> dataqueue = new Queue<Tuple<byte[], RecvFunc>>();
        object LockDataQueue = new object();
        public int CountQueue()
        {
            bool lockTaken = false;
            int count = 0;
            try
            {
                Monitor.Enter(LockDataQueue, ref lockTaken);
                count = dataqueue.Count;
            }
            catch (Exception e) { LogFile.WriteLog($"CountQueue() Error : {e.Message}", "TcpThreadError"); }
            finally { if (lockTaken) Monitor.Exit(LockDataQueue); }

            return count;
        }

        public void AddData(Tuple<byte[], RecvFunc> data)
        {
            bool lockTaken = false;

            try
            {
                Monitor.Enter(LockDataQueue, ref lockTaken);
                dataqueue.Enqueue(data);
            }
            catch (Exception e) { LogFile.WriteLog($"AddData() Error : {e.Message}", "TcpThreadError"); }
            finally { if (lockTaken) Monitor.Exit(LockDataQueue); }
        }

        public Tuple<byte[], RecvFunc> GetData()
        {
            bool lockTaken = false;
            Tuple<byte[], RecvFunc> data = new Tuple<byte[], RecvFunc>(new byte[0], (byte[] datas) => { });
            try
            {
                Monitor.Enter(LockDataQueue, ref lockTaken);
                data = dataqueue.Dequeue();
            }
            catch (Exception e) { LogFile.WriteLog($"GetData() Error : {e.Message}", "TcpThreadError"); }
            finally { if (lockTaken) Monitor.Exit(LockDataQueue); }


            return data;
        }

        public Thread thread;
        bool IsThreadContinue = false;
        public void RunThread()
        {
            IsThreadContinue = true;
            thread = new Thread(() => Run(this));
            thread.Start();
        }


        public void Run(object obj)
        {
            TcpThread tcpthread = (TcpThread)obj;

            while (IsThreadContinue)
            {
                if (tcpthread.CountQueue() > 0)
                {
                    Tuple<byte[], RecvFunc> dataset = tcpthread.GetData();
                    synTcp tcp = new synTcp(tcpthread.ip, tcpthread.port);
                    byte[] recvdata = tcp.send(dataset.Item1, 1);

                    if (recvdata != null)
                        dataset.Item2(recvdata);
                }
                else
                    Thread.Sleep(10);
            }
        }
    }
}
