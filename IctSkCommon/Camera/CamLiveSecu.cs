using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using log4net;
using Newtonsoft.Json.Linq;
using System.IO;
using IctSkCommon.Utils;

namespace IctSkCommon.Camera
{
    public class CamLiveSecu : CameraBase
    {

        #region [ Async LPR Socket ]

        public class AsyncLPRSock
        {
            private readonly ILog log = LogManager.GetLogger(typeof(AsyncLPRSock));

            public delegate void OnConnectEventHandler(AsyncLPRSock sender, bool connected);
            public event OnConnectEventHandler OnConnect;

            public delegate void OnSendEventHandler(AsyncLPRSock sender, int bytesSent);
            public event OnSendEventHandler OnSend;

            public delegate void OnReceiveEventHandler(LPRData receiveData);
            public event OnReceiveEventHandler OnReceive;

            public delegate void OnDisconnectEventHandler(AsyncLPRSock sender);
            public event OnDisconnectEventHandler OnDisconnect;

            // The port number for the remote device
            private int port = CamLiveSecu.Default_LPR_Port;
            private string tcpServerIP = string.Empty;
            private Byte[] recvBuf;

            // The response from the remote device.
            private string response = string.Empty;

            private const int MaxBufferSize = 4 * 1024 * 1024;

            // Client socket define
            Socket client = null;

            public bool Connected
            {
                get
                {
                    if (client != null)
                    {
                        return client.Connected;
                    }

                    return false;
                }
            }

            public AsyncLPRSock(string serverIP, int nPort)
            {
                // Create a TCP/IP socket
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                tcpServerIP = serverIP;
                this.port = nPort;
                recvBuf = new Byte[MaxBufferSize];
            }

            public void Close()
            {
                if (client.Connected)
                {
                    client.Shutdown(SocketShutdown.Both);
                    client.Close();
                    client = null;

                    if (OnDisconnect != null)
                    {
                        OnDisconnect(this);
                    }
                }
            }

            public void Connect()
            {
                // Establish the remote endpoint for the socket
                // The Ip of the
                // remote device is "192.168.0.12" for test...
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(tcpServerIP), port);

                client.Blocking = false;

                // Connect to the remote endpoint
                client.BeginConnect(remoteEP, new AsyncCallback(ConnectCallback), client);

            }


            private void Receive(Socket client)
            {
                try
                {
                    // Begin receiving the data from the remote device.
                    client.BeginReceive(recvBuf, 0, recvBuf.Length, 0,
                        new AsyncCallback(ReceiveCallback), client);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }

            bool m_bIsRecvFirst = false;
            LPRData LprData = null;

            private void ReceiveCallback(IAsyncResult ar)
            {
                try
                {
                    // Retrieve the state object and the client socket 
                    // from the asynchronous state object.
                    Socket client = (Socket)ar.AsyncState;

                    // Read data from the remote device.
                    int bytesRead = client.EndReceive(ar);
                    int offset = 0;

                    if (bytesRead > 0)
                    {
                        if (recvBuf[0] == 0xFF && recvBuf[1] == 0xCC)
                        {
                            LprData = new LPRData();
                            offset += 2;
                            LprData.Command = BitConverter.ToInt16(recvBuf, offset);
                            offset += 2;
                            LprData.DataSize = BitConverter.ToInt32(recvBuf, offset);
                            offset += 4;

                            m_bIsRecvFirst = true;

                            if (LprData.DataSize <= (bytesRead - 8))
                            {
                                LprData.Data = new Byte[LprData.DataSize - 2];
                                Buffer.BlockCopy(recvBuf, offset, LprData.Data, 0, LprData.DataSize - 2);
                                Buffer.BlockCopy(recvBuf, offset, LprData.EndCode, 0, 2);
                                offset += LprData.DataSize;

                                if (OnReceive != null)
                                {
                                    OnReceive(LprData);
                                    LprData = null;
                                }

                                if (offset < bytesRead)
                                {
                                    LogFile.WriteLog("----> OverFlow !!!!!!");
                                }
                            }
                            else if (LprData.DataSize > bytesRead)
                            {
                                if (LprData.Data == null)
                                    LprData.Data = new Byte[LprData.DataSize];

                                Buffer.BlockCopy(recvBuf, offset, LprData.Data, 0, bytesRead - 8);
                                LprData.Offset = bytesRead - 8;
                            }
                        }
                        else if (m_bIsRecvFirst && LprData != null)
                        {
                            if (LprData.Data == null)
                                LprData.Data = new Byte[LprData.DataSize];

                            int remain = LprData.DataSize - LprData.Offset;
                            if (remain > bytesRead)
                            {
                                Buffer.BlockCopy(recvBuf, 0, LprData.Data, LprData.Offset, bytesRead);
                                LprData.Offset += bytesRead;
                            }
                            else if (remain <= bytesRead)
                            {
                                Buffer.BlockCopy(recvBuf, 0, LprData.Data, LprData.Offset, remain - 2);
                                LprData.Offset += remain - 2;

                                if (LprData.Offset == LprData.DataSize - 2)
                                {
                                    OnReceive(LprData);
                                    LprData = null;
                                }

                                /*
                                if(remain > LprData.DataSize)
                                {
                                    Debug.WriteLine("OverFlow !!!");
                                }*/
                            }

                        }

                    }
                    Receive(client);

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }

            public void SendString(string data)
            {
                // Convert the string data to byte data using ASCII encoding.
                byte[] byteData = Encoding.UTF8.GetBytes(data);

                // Begin sending the data to the remote device.
                client.BeginSend(byteData, 0, byteData.Length, 0,
                    new AsyncCallback(SendCallback), client);
            }

            public void SendData(byte[] byteData, int nLen)
            {
                // Begin sending the data to the remote device.
                client.BeginSend(byteData, 0, nLen, 0,
                    new AsyncCallback(SendCallback), client);
            }

            private void SendCallback(IAsyncResult ar)
            {
                try
                {
                    // Retrieve the socket from the state object.
                    Socket client = (Socket)ar.AsyncState;

                    // Complete sending the data to the remote device.
                    int bytesSent = client.EndSend(ar);

                    if (OnSend != null)
                    {
                        OnSend(this, bytesSent);
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }

            public void ConnectCallback(IAsyncResult ar)
            {
                try
                {
                    // Retrieve the socket from the state object
                    Socket client = ar.AsyncState as Socket;

                    // Complete the connection
                    client.EndConnect(ar);


                    if (Connected)
                        Receive(client);


                    if (OnConnect != null)
                    {
                        OnConnect(this, Connected);
                    }


                }
                catch (SocketException se)
                {
                    Console.WriteLine("ConnectCallback [SocketException] Error : {0} ", se.Message.ToString());
                }
                catch (Exception ex)
                {
                    Console.Write("ConnectCallback [Exception] Error : {0} ", ex.Message.ToString());
                }
            }

            public bool Login(String id, String pwd)
            {
                if (Connected)
                {
                    JObject obj = new JObject();

                    obj.Add("id", id);
                    obj.Add("password", pwd);

                    String strData = obj.ToString();

                    LPRData cmd = new LPRData();

                    cmd.Command = 1;

                    cmd.DataSize = strData.Length + 2;
                    cmd.Data = new Byte[strData.Length];
                    Buffer.BlockCopy(Encoding.Default.GetBytes(strData), 0, cmd.Data, 0, cmd.DataSize - 2);
                    Byte[] sendData = cmd.GetBytes();

                    int nLen = 0;

                    try
                    {
                        nLen = client.Send(sendData, sendData.Length, 0);
                    }
                    catch (Exception e)
                    {
                        LogFile.WriteLog(e.Message);

                        if (OnDisconnect != null)
                        {
                            OnDisconnect(this);
                        }

                        return false;
                    }

                    if (nLen > 0)
                        return true;
                }
                return false;
            }
        }

        #endregion [ Async LPR Socket ]

        #region [ LPR Data ]

        public class LPRData
        {
            public String CamName { set; get; }
            public String LPR_Image_Filename { set; get; }
            public String LPR_BackImage_Filename { set; get; }

            // Read Only
            public String Detect_Time
            {
                get
                {
                    return Utils.IctSkUtils.EpochFromLong_millisec(MetaData.LPRTime).ToString("yyyy-MM-dd HH:mm:ss");
                    // PC Local 시간으로 변경 한다.

                }
            }

            public String LPRCarNum
            {
                get
                {
                    return MetaData.CarNum;
                }
            }

            public int Offset;

            public Byte[] StartCode = new Byte[2] { 0xFF, 0xCC };
            public Int16 Command;
            public Int32 DataSize;
            public Byte[] Data;
            public Byte[] EndCode = new Byte[2] { 0xDD, 0xFF };

            public LPRData()
            {
                Offset = 0;
            }

            public byte[] GetBytes()
            {
                byte[] data = new byte[DataSize + 8];
                int index = 0;
                Buffer.BlockCopy(StartCode, 0, data, index, 2); index += 2;
                Buffer.BlockCopy(BitConverter.GetBytes(Command), 0, data, index, 2); index += 2;
                Buffer.BlockCopy(BitConverter.GetBytes(DataSize), 0, data, index, 4); index += 4;
                Buffer.BlockCopy(Data, 0, data, index, DataSize - 2); index += (DataSize - 2);
                Buffer.BlockCopy(EndCode, 0, data, index, 2);

                return data;
            }

            public LPRMetadata MetaData = new LPRMetadata();
            public List<LPRChunk> ImageList = new List<LPRChunk>();

            public void DataParse(Byte[] data, int dataSize)
            {
                int i = 0;
                while (i < dataSize)
                {
                    LPRChunk chunk = new LPRChunk();
                    Buffer.BlockCopy(data, i, chunk.ChunkID, 0, 4);
                    i += 4;
                    chunk.ChunkSize = BitConverter.ToInt32(data, i);
                    i += 4;
                    chunk.ChunkData = new Byte[chunk.ChunkSize];
                    Buffer.BlockCopy(data, i, chunk.ChunkData, 0, chunk.ChunkSize);
                    i += chunk.ChunkSize;

                    if (chunk.ChunkID[3] == 0x11)
                    {
                        MetaData.Parse(chunk.ChunkData, chunk.ChunkSize);
                    }
                    else
                        ImageList.Add(chunk);
                }
            }


            public bool SaveBackImage()
            {
                if (LPR_BackImage_Filename == "")
                    return false;

                if (ImageList.Count < 1)
                    return false;

                if (ImageList[0].ChunkSize < 1 || ImageList[0].ChunkData == null)
                    return false;

                SaveImage(LPR_BackImage_Filename, ImageList[0].ChunkData);

                return true;
            }

            public bool SaveImage()
            {
                if (LPR_Image_Filename == "")
                    return false;

                if (ImageList.Count < 2)
                    return false;

                if (ImageList[1].ChunkSize < 1 || ImageList[1].ChunkData == null)
                    return false;

                SaveImage(LPR_Image_Filename, ImageList[1].ChunkData);

                return true;
            }

            private void SaveImage(String filePath, Byte[] data)
            {
                try
                {
                    File.WriteAllBytes(filePath, data);
                }
                catch (IOException ex)
                {
                    System.Diagnostics.Debug.WriteLine("SaveImage (Exception) ==> " + ex.Message);
                    return;
                }
            }

            public String ToLogString()
            {
                String ret = "";

                ret += CamName + ",";
                ret += MetaData.ToLogString();
                return ret;
            }
        }

        public class LPRChunk
        {
            public Byte[] ChunkID = new Byte[4];
            public Int32 ChunkSize;
            public Byte[] ChunkData;
        }


        public class LPRMetadata
        {
            public String DevID;
            public Int64 LPRTime;
            public String CarNum;
            public Byte CarColor;
            public Byte CarNumColor;
            public Int16 CarSpeed;
            public Byte ResultImgNum;

            public void Parse(Byte[] data, int dataSize)
            {
                DevID = Encoding.Default.GetString(data, 0, 16);
                LPRTime = BitConverter.ToInt64(data, 16);
                CarNum = Encoding.UTF8.GetString(data, 24, 16);
                CarNum = CarNum.Substring(0, CarNum.IndexOf('\0'));
                CarColor = data[40];
                CarNumColor = data[41];
                CarSpeed = BitConverter.ToInt16(data, 42);
                ResultImgNum = data[43];
            }

            public String ToLogString()
            {
                String ret = "";
                ret += DevID + ",";
                ret += Utils.IctSkUtils.EpochFromLong_millisec(LPRTime).ToString("yyyy-MM-dd HH:mm:ss") + ",";
                ret += CarNum + ",";
                ret += LPRColor.LColor[CarColor] + ",";
                ret += LPRColor.LColor[CarNumColor] + ",";
                ret += CarSpeed.ToString() + ",";
                return ret;
            }

            public class LPRColor
            {
                public static String[] LColor = {
                                          "Green",
                                          "White",
                                          "Yellow",
                                          "Orange",
                                          "Black",
                                          "Sliver",
                                          "Blue",
                                          "Red",
                                          "Royal",
                                          "Indigo",
                                          "Unknown"
                                      };
            }
        }

        #endregion [ LPR Data ]

        //==============================================================================
        // [2021-02-18, By Pointor] - Live Secu LPR 기능
        //==============================================================================
        #region [ LPR Field ]

        // LPR Default Port
        public const int Default_LPR_Port = 3344;

        private bool _bIsThreadContinue = false;
        private Thread WorkerThread = null;
        AutoResetEvent _threadEvent = new AutoResetEvent(false);
        List<LPRData> _LPRInfoList = new List<LPRData>();
        private AsyncLPRSock ClientSock = null;        
        DispatcherTimer _connectCheckTimer = null;

        public delegate void FuncRecvLPRData(DetectCarInfo detectCar);
        public FuncRecvLPRData OnRecvLPR = null;

        #endregion

        //#define LIVESECU_GEN(width, x)			 (100 * x / width)

        enum LiveSecuPtz
        {
            LIVESECU_UP			= 0,
            LIVESECU_DOWN		= 1,
            LIVESECU_LEFT		= 2,
            LIVESECU_RIGHT		= 3,
            LIVESECU_LEFTUP		= 4,
            LIVESECU_RIGHTDOWN	= 5,
            LIVESECU_LEFTDOWN	= 6,
            LIVESECU_RIGHTUP	= 7,
        };

        public CamLiveSecu() : base()
        {
            Maker = CameraMaker.LiveSecu;
        }

        public override void Start()
        {
            ConnectLPR();
        }

        public override void Stop()
        {
            DisconnectLPR();
        }

        public override string MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6, bool bSecurity, int nPTZKey)
        {
            string strRet = $@"http://{IP}";

            string strPanTiltCmd = "";
            int panSpeed = 0, tiltSpeed = 0, zoomSpeed = 0;

            switch (cmd)
            {
                case PTZCommand.PTZ_LeftUp:
                case PTZCommand.PTZ_Up:
                case PTZCommand.PTZ_RightUp:
                case PTZCommand.PTZ_Left:
                case PTZCommand.PTZ_Right:
                case PTZCommand.PTZ_LeftDown:
                case PTZCommand.PTZ_Down:
                case PTZCommand.PTZ_RightDown:
                    {
                        if (nV1 != 0 && nV2 != 0)
                        {
                            panSpeed = nV1 / 10;
                            tiltSpeed = nV2 / 10;
                            int dir = 0;
                            // 대각 방향
                            if (panSpeed < 0) // left
                            {
                                if (tiltSpeed < 0)
                                    dir = (int)LiveSecuPtz.LIVESECU_LEFTDOWN;
                                else
                                    dir = (int)LiveSecuPtz.LIVESECU_LEFTUP;
                            }
                            else // right
                            {
                                if (tiltSpeed < 0)
                                    dir = (int)LiveSecuPtz.LIVESECU_RIGHTDOWN;
                                else
                                    dir = (int)LiveSecuPtz.LIVESECU_RIGHTUP;
                            }

                            strPanTiltCmd = $"&ptz_cmd=11&ptz_direction={dir}&ptz_pan_speed={Math.Abs(panSpeed)}&ptz_tilt_speed={Math.Abs(tiltSpeed)}";

                        }
                        else if (nV1 != 0)
                        {
                            // Pan Move
                            panSpeed = nV1 / 10;
                            int dir = 0;

                            if (panSpeed < 0)
                                dir = (int)LiveSecuPtz.LIVESECU_LEFT;
                            else
                                dir = (int)LiveSecuPtz.LIVESECU_RIGHT;

                            strPanTiltCmd = $"&ptz_cmd=11&ptz_direction={dir}&ptz_pan_speed={Math.Abs(panSpeed)}";
                        }
                        else if (nV2 != 0)
                        {
                            // Tilt Move
                            tiltSpeed = nV2 / 10;
                            int dir = 0;

                            if (tiltSpeed < 0)
                                dir = (int)LiveSecuPtz.LIVESECU_DOWN;
                            else
                                dir = (int)LiveSecuPtz.LIVESECU_UP;

                            strPanTiltCmd = $"&ptz_cmd=11&ptz_direction={dir}&ptz_tilt_speed={Math.Abs(tiltSpeed)}";
                        }

                        strRet += $"/cgi-bin/viewer/viewer.cgi?action=ptz.control{strPanTiltCmd}";
                    }
                    break;
                case PTZCommand.PTZ_ZoomIn:
                case PTZCommand.PTZ_ZoomOut:
                    {
                        if (nV1 != 0)
                        {
                            // Zoom Move
                            zoomSpeed = nV1 / 10;

                            int nZ = 0;
                            if (zoomSpeed < 0)
                                nZ = 33;
                            else
                                nZ = 32;

                            strPanTiltCmd = $"&ptz_cmd={nZ}";
                        }

                        strRet += $"/cgi-bin/viewer/viewer.cgi?action=ptz.control{strPanTiltCmd}";
                    }
                    break;
                case PTZCommand.PTZ_Stop:
                default:
                    {
                        strRet += "/cgi-bin/viewer/viewer.cgi?action=ptz.control&ptz_cmd=0";
                    }
                    break;
            }

            return strRet;
        }

        public override String GetSnapshotUrl()
        {
            return $"http://{IP}:{Port}/snapshot.cgi";
        }
        public override void GetSnapshot(string filepath)
        {
        }
        public override String GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{StreamPort}/main";
            }
            else if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{StreamPort}/sub";
            }

            return "";
        }

        //==============================================================================
        // [2021-02-18, By Pointor] - Live Secu LPR 기능
        //==============================================================================

        public bool ConnectLPR()
        {
            if (_connectCheckTimer == null)
                _connectCheckTimer = new DispatcherTimer();

            DisconnectLPR();

            if (IP == "")
                return false;

            // [2018-10-11, By Pointor ] - Thread 처리
            _bIsThreadContinue = true;
            WorkerThread = new Thread(DoJob);
            WorkerThread.IsBackground = true;
            WorkerThread.Start();

            // Connect Check Timer            
            _connectCheckTimer.Interval = TimeSpan.FromSeconds(60);
            _connectCheckTimer.Tick += _connectCheckTimer_Tick;
            _connectCheckTimer.Start();

            if (Utils.IctSkUtils.SendPing(IP) == true)
            {
                if (ClientSock != null)
                    DisconnectLPR();

                ClientSock = new AsyncLPRSock(IP, Default_LPR_Port);
                ClientSock.OnConnect += ClientSock_OnConnect;
                ClientSock.OnDisconnect += ClientSock_OnDisconnect;
                ClientSock.OnReceive += ClientSock_OnReceive;

                ClientSock.Connect();
            }
            else
                return false;

            return true;
        }

        public void DisconnectLPR()
        {
            if (_connectCheckTimer != null)
            {
                _connectCheckTimer.Stop();
            }

            if (WorkerThread != null)
            {
                _bIsThreadContinue = false;
                _threadEvent.Set();
                WorkerThread.Join();
            }

            if (ClientSock != null)
            {
                ClientSock.OnReceive -= ClientSock_OnReceive;

                ClientSock.Close();
                ClientSock.OnConnect -= ClientSock_OnConnect;
                ClientSock.OnDisconnect -= ClientSock_OnDisconnect;
                ClientSock = null;

            }

        }

        private void _connectCheckTimer_Tick(object sender, EventArgs e)
        {
            if (ClientSock != null && ClientSock.Connected)
            {
                ClientSock.Login(UserID, UserPwd);
            }

            TimeSpan ts = DateTime.Now - LastRecvTime;

            if (ts.TotalSeconds > 90)
            {
                // 1분 30초 동안 들어온 LPR 데이터가 없으면 재접속 한다.
                ReconnectSock();
            }
        }

        public void ReconnectSock()
        {
            // Close Connection
            if (ClientSock != null)
            {
                ClientSock.OnReceive -= ClientSock_OnReceive;

                ClientSock.Close();
                ClientSock.OnConnect -= ClientSock_OnConnect;
                ClientSock.OnDisconnect -= ClientSock_OnDisconnect;

                ClientSock = null;
            }

            // Connect 
            if (Utils.IctSkUtils.SendPing(IP) == true)
            {
                ClientSock = new AsyncLPRSock(IP, Default_LPR_Port);
                ClientSock.OnConnect += ClientSock_OnConnect;
                ClientSock.OnDisconnect += ClientSock_OnDisconnect;
                ClientSock.OnReceive += ClientSock_OnReceive;

                ClientSock.Connect();
            }
        }

        void ClientSock_OnReceive(LPRData receiveData)
        {
            if (receiveData != null)
            {
                if (receiveData.Command == -30719)
                {
                    receiveData.CamName = Name;
                    _LPRInfoList.Add(receiveData);
                    _threadEvent.Set();
                }
                else if (receiveData.Command == -32767)
                {
                    // Logon Message
                    // Do Nothing
                    LastRecvTime = DateTime.Now;
                }

                LastRecvTime = DateTime.Now;
            }
        }

        void ClientSock_OnDisconnect(AsyncLPRSock sender)
        {
            // Do Nothing
        }

        void ClientSock_OnConnect(AsyncLPRSock sender, bool connected)
        {
            LogFile.WriteLog("LPR Socket Connect!!!");

            ClientSock.Login(UserID, UserPwd);

        }

        //==============================================================================
        // [2020-05-11, By Pointor] - 실제 카메라에서 들어온 데이터 처리부
        //==============================================================================
        private void DoJob()
        {
            while (_bIsThreadContinue)
            {
                _threadEvent.WaitOne(10 * 1000);

                if (_bIsThreadContinue == false)
                    break;

                int nCount = 0;
                while ((nCount = _LPRInfoList.Count) > 0)
                {
                    LPRData receiveData = _LPRInfoList[0];

                    // Parse Data
                    receiveData.DataParse(receiveData.Data, receiveData.DataSize - 2);

                    #region [ UnUsed ]
                    /*
                    // Make LPR Folder
                    DateTime detectTime = IctSkUtils.EpochFromLong(receiveData.MetaData.LPRTime);
                    String dir = AppDomain.CurrentDomain.BaseDirectory + @"\LPR\";
                    dir += detectTime.ToString("yyyy_MM") + @"\";
                    dir += detectTime.ToString("dd");

                    Directory.CreateDirectory(dir);

                    // Make Filename
                    receiveData.LPR_Image_Filename = dir + @"\" + detectTime.ToString("yyyy_MM_dd_HH_mm_ss_");
                    receiveData.LPR_Image_Filename += DateTime.Now.ToString("fff");
                    receiveData.LPR_BackImage_Filename = receiveData.LPR_Image_Filename;

                    receiveData.LPR_Image_Filename += receiveData.LPRCarNum + ".jpg";
                    receiveData.LPR_BackImage_Filename += receiveData.LPRCarNum + "_back.jpg";

                    // Save Image Data
                    receiveData.SaveImage();
                    receiveData.SaveBackImage();

                    // Display Viewer
                    if (File.Exists(receiveData.LPR_BackImage_Filename) &&
                        File.Exists(receiveData.LPR_Image_Filename))
                    {
                        ImageInfo _ImageInfo = new ImageInfo();
                        _ImageInfo.Data = File.ReadAllBytes(receiveData.LPR_BackImage_Filename);
                        _ImageInfo.LPRData = File.ReadAllBytes(receiveData.LPR_Image_Filename);
                        DateTime newDate = detectTime;

                        Dispatcher.Invoke(_onImagereceived, new Object[] { _ImageInfo });
                    }

                    // Display ListBox
                    if (MainWin != null)
                        MainWin.AddLPRResult(receiveData);

                    // Save LPR Log
                    lock (writeLock)
                    {
                        File.AppendAllText(GlobalVariable.LPRResultLogFilename, receiveData.ToLogString() + Environment.NewLine);
                    }

                    // Insert DB
                    InsertDB(receiveData);
                    */
                    #endregion

                    //==============================================================================
                    // ==> Data 만들기
                    //==============================================================================
                    string dir = AppDomain.CurrentDomain.BaseDirectory + $@"Result\{DateTime.Now.ToString("yyyy_MM_dd")}\{Name}";
                    string destFileName = "";
                    string strSpeed = receiveData.MetaData.CarSpeed.ToString();
                    DateTime detectTime = Utils.IctSkUtils.EpochFromLong_millisec(receiveData.MetaData.LPRTime);

                    if (Directory.Exists(dir) == false)
                        Directory.CreateDirectory(dir);

                    destFileName = dir;
                    destFileName += $@"\{detectTime.ToString("yyyy_MM_dd_HH_mm_ss_fff")}";
                    destFileName += $@"_{strSpeed}_{receiveData.LPRCarNum}.jpg";

                    String strDestLPRFileName = destFileName.Replace(".jpg", "_LPR.jpg");

                    receiveData.LPR_BackImage_Filename = destFileName;
                    receiveData.LPR_Image_Filename = strDestLPRFileName;

                    receiveData.SaveBackImage();
                    receiveData.SaveImage();

                    //==============================================================================
                    // ==> Data 전송 및 저장
                    //==============================================================================
                    DetectCarInfo carInfo = new DetectCarInfo();
                    carInfo.CarSpeed = strSpeed;
                    carInfo.DetectTime = detectTime;
                    carInfo.CamName = this.Name;
                    carInfo.BackImagePath = destFileName;
                    carInfo.LPRImagePath = strDestLPRFileName;
                    carInfo.LPRCarNum = receiveData.LPRCarNum;

                    if(OnRecvLPR != null)
                    {
                        OnRecvLPR(carInfo);
                    }

                    _LPRInfoList.RemoveAt(0);
                }
            }
        }
    }

    #region [ DetectCarInfo ]
    public class DetectCarInfo : Notifier
    {
        public String CamName { set; get; }
        public String LPRCarNum { set; get; }
        public String BackImagePath { set; get; }
        public String LPRImagePath { set; get; }
        public DateTime DetectTime { set; get; }
        public String CarSpeed { set; get; }
    }
    #endregion [ DetectCarInfo ]
}
