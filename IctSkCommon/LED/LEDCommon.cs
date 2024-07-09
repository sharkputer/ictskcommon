using IctSkCommon.Client;
using IctSkCommon.Dialog;
using IctSkCommon.Utils.ThreadSafe;
using Newtonsoft.Json.Linq;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WatsonTcp;
using static IctSkCommon.Client.WebClientRequest;

namespace IctSkCommon.LED
{
    public static class NonPCLED
    {
        public enum LEDMaker
        {
            Adtronic,
            Dabit,
            Dreamtech,
            CFSystem,
        }
      
        public static class LEDCommon
        {
            public static class Converter
            {
                public static string TextColor2String(TextColor textcolor)
                {
                    string ret = "R";

                    switch (textcolor)
                    {
                        case TextColor.Red:
                            {
                                ret = "R";
                                break;
                            }
                        case TextColor.Yellow:
                            {
                                ret = "Y";
                                break;
                            }
                        case TextColor.Green:
                            {
                                ret = "G";
                                break;
                            }
                        case TextColor.Blue:
                            {
                                ret = "B";
                                break;
                            }
                    }

                    return ret;
                }

                public static TextColor String2TextColor(string textcolor)
                {
                    TextColor ret = TextColor.Red;

                    switch (textcolor)
                    {
                        case "R":
                            {
                                ret = TextColor.Red;
                                break;
                            }
                        case "Y":
                            {
                                ret = TextColor.Yellow;
                                break;
                            }
                        case "G":
                            {
                                ret = TextColor.Green;
                                break;
                            }
                        case "B":
                            {
                                ret = TextColor.Blue;
                                break;
                            }
                        default:
                            {
                                ret = TextColor.Red;
                                break;
                            }
                    }

                    return ret;
                }

                public static string TextEffect2String(Effect textEffect)
                {
                    switch (textEffect)
                    {
                        case Effect.Stop:
                            return "효과 없음";
                        case Effect.MoveLeft:
                            return "왼쪽으로 슬라이드";
                    }
                    return null;
                }
                public static string TextEffectSpeed2String(EffectSpeed textEffectSpeed)
                {
                    switch (textEffectSpeed)
                    {
                        case EffectSpeed.Speed_1:
                            return "1 (가장 느림)";
                        case EffectSpeed.Speed_2:
                            return "2";
                        case EffectSpeed.Speed_3:
                            return "3";
                        case EffectSpeed.Speed_4:
                            return "4";
                        case EffectSpeed.Speed_5:
                            return "5 (가장 빠름)";
                    }
                    return null;
                }

            }

            public enum Command
            {
                SendSign,
                ClearSign,
            }

            public enum Room
            {
                Room_1,
                Room_2,
                Room_3,
                Room_4,
                Room_5,
            }

            public enum TextColor
            {
                Red,
                Yellow,
                Green,
                Blue,
            }

            public enum StayTime
            {
                Sec_1,
                Sec_2,
                Sec_3,
                Sec_4,
                Sec_5,
                Sec_6,
                Sec_7,
                Sec_8,
                Sec_9,
            }

            public enum Effect
            {
                Stop,
                MoveLeft,
            }

            public enum EffectSpeed
            {
                // Slow
                Speed_1,
                Speed_2,
                Speed_3,
                Speed_4,
                // Fast
                Speed_5,
            }

            public class SignInfo : Notifier
            {
                public Room RoomId { get; set; }
                public string Text { get; set; }
                public List<TextColor> TextColors { get; set; }
                public StayTime StayTimeValue { get; set; }
                public Effect EffectValue { get; set; }
                public EffectSpeed EffectSpeedValue { get; set; }
            }

            public static TcpCommon ClearText(LEDMaker maker, string ip, int port)
            {
                TcpCommon client = null;

                switch (maker)
                {
                    case LEDMaker.Adtronic:
                        {
                            client = Adtronic.ClearRoom(ip, port);
                            break;
                        }
                    case LEDMaker.Dabit:
                        {
                            client = Dabit.ClearRoom(ip, port);
                            break;
                        }
                    case LEDMaker.Dreamtech:
                        {
                            //client = Dreamtech.CommonSend(ip, port, room, text, colors, staytime, effect, effectspeed);
                            break;
                        }
                    case LEDMaker.CFSystem:
                        {
                            client = CFSystem.ClearRoom(ip, port);
                            break;
                        }
                }



                return client;
            }

            /// 글자는 100글자 까지만
            public static TcpCommon Send(LEDMaker maker, Command command, string ip, int port, Room room, string text, List<TextColor> colors, StayTime staytime, Effect effect, EffectSpeed effectspeed)
            {
                TcpCommon client = null;

                switch(command)
                {
                    case Command.SendSign:
                        {
                            switch (maker)
                            {
                                case LEDMaker.Adtronic:
                                    {
                                        client = Adtronic.CommonSend(ip, port, room, text, colors, staytime, effect, effectspeed);
                                        break;
                                    }
                                case LEDMaker.Dabit:
                                    {
                                        client = Dabit.CommonSend(ip, port, room, text, colors, staytime, effect, effectspeed);
                                        break;
                                    }
                                case LEDMaker.Dreamtech:
                                    {
                                        client = Dreamtech.CommonSend(ip, port, room, text, colors, staytime, effect, effectspeed);
                                        break;
                                    }
                                case LEDMaker.CFSystem:
                                    {
                                        client = CFSystem.CommonSend(ip, port, room, text, colors, staytime, effect, effectspeed);
                                        break;
                                    }
                            }
                            break;
                        }
                }

                

                return client;
            }

            /// 글자는 100글자 까지만
            public static TcpCommon Send(LEDMaker maker, Command command, string ip, int port, SignInfo sign)
            {
                TcpCommon client = null;

                switch (command)
                {
                    case Command.SendSign:
                        {
                            switch (maker)
                            {
                                case LEDMaker.Adtronic:
                                    {
                                        client = Adtronic.CommonSend(ip, port, sign.RoomId, sign.Text, sign.TextColors, sign.StayTimeValue, sign.EffectValue, sign.EffectSpeedValue);
                                        break;
                                    }
                                case LEDMaker.Dabit:
                                    {
                                        client = Dabit.CommonSend(ip, port, sign.RoomId, sign.Text, sign.TextColors, sign.StayTimeValue, sign.EffectValue, sign.EffectSpeedValue);
                                        break;
                                    }
                                case LEDMaker.Dreamtech:
                                    {
                                        client = Dreamtech.CommonSend(ip, port, sign.RoomId, sign.Text, sign.TextColors, sign.StayTimeValue, sign.EffectValue, sign.EffectSpeedValue);
                                        break;
                                    }
                            }
                            break;
                        }
                }



                return client;
            }
        }
    }

    public static class PCLED
    {
        public enum LEDMaker
        {
            IctSKLEDDisplay,
            IctSKLEDServer,
        }

        public enum ImageType
        {
            Stop = 0,
            Slide = 1,
            Blink = 2,
        }

        public enum VideoSpeedRatio
        {
            Ratio025,
            Ratio050,
            Ratio075,
            Ratio100,
            Ratio125,
            Ratio150,
            Ratio175,
            Ratio200,
        }

        public enum SlideTime
        {
            Speed1 = 10,
            Speed2 = 8,
            Speed3 = 6,
            Speed4 = 4,
            Speed5 = 2,
        }

        public enum SignTypes
        {
            None,
            Weather,
            FineDust,
            MicroFineDust,
        }

        public class SignInfo : Notifier
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec { get; set; } = 5;
            public SlideTime ViewSlideSpeed = SlideTime.Speed3;
            public VideoSpeedRatio VideoSpeed = VideoSpeedRatio.Ratio100;
            public ImageType Itype = ImageType.Stop;
            public SignTypes SignType = SignTypes.None;
            public bool UseOnce { get; set; }
            public double BlinkIntervalMilliSec { get; set; } = 500;

            FileInfo _SignFile = null;
            public FileInfo SignFile
            {
                get { return _SignFile; }
                set { _SignFile = value; _ThumbNail = null; }
            }

            FileInfo _SignBlinkFile = null;
            public FileInfo SignBlinkFile
            {
                get { return _SignBlinkFile; }
                set { _SignBlinkFile = value; }
            }


            public bool IsImage
            {
                get
                {
                    bool Result = false;

                    if (SimpleFileDialog.FileFilter.SharkImageSet.Contains(SignFile.Extension))
                        Result = true;
                    else
                        Result = false;

                    return Result;
                }
            }

            byte[] _ThumbNail = null;
            public byte[] ThumbNail
            {
                get
                {
                    if (_ThumbNail == null)
                    {
                        if (SignFile.Exists)
                        {
                            if (IsImage)
                            {
                                _ThumbNail = File.ReadAllBytes(SignFile.FullName);
                            }
                            else
                            {
                                VideoCapture cap = new VideoCapture(SignFile.FullName);
                                //List<Mat> VideoMat = new List<Mat>();

                                //while (cap.PosFrames < cap.FrameCount)
                                //{
                                //    Mat mat = new Mat();
                                //    cap.Read(mat);

                                //    VideoMat.Add(mat);
                                //}


                                double Ratio = 0.2;

                                int index = (int)Math.Round((cap.FrameCount - 1) * Ratio);

                                cap.PosFrames = index;

                                Mat ThumbNailMat = new Mat();
                                cap.Read(ThumbNailMat);

                                _ThumbNail = ThumbNailMat.ToBytes();
                            }
                        }
                    }

                    return _ThumbNail;
                }                
            }

            //public byte[] FileBytes
            //{
            //    get
            //    {
            //        int len = 0;

            //        for (int i = 0; i < FileDatas.Count; i++)
            //        {
            //            len += FileDatas[i].Length;
            //        }

            //        byte[] Ret = new byte[len];
            //        len = 0;

            //        for (int i = 0; i < FileDatas.Count; i++)
            //        {
            //            Array.Copy(FileDatas[i], 0, Ret, len, FileDatas[i].Length);
            //            len += FileDatas[i].Length;
            //        }

            //        return Ret;
            //    }
            //}



            #endregion

            #region [ Func ]

            //public void LoadData(string filepath, JObject info = null)
            //{
            //    this.FilePath = FilePath;
            //    string[] path = FilePath.Split('.');
            //    FileTail = path[path.Length - 1];

            //    LoadFile(FilePath);
            //    DeserializeJson(info);
            //}

            //public JObject SaveData(string FilePath)
            //{
            //    SaveFile(FilePath);
            //    return SerializeJson();
            //}

            //void LoadFile(string FilePath)
            //{
            //    if (IsImage)
            //    {
            //        FileDatas.Add(File.ReadAllBytes(FilePath));
            //        Ftype = FileType.Image;
            //    }
            //    else
            //    {
            //        VideoCapture cap = new VideoCapture(FilePath);

            //        while (cap.PosFrames < cap.FrameCount)
            //        {
            //            Mat mat = new Mat();
            //            cap.Read(mat);

            //            FileDatas.Add(mat.ToBytes());
            //        }

            //        VideoFPS = cap.Fps;
            //        Ftype = FileType.Video;
            //    }
            //}

            //void SaveFile(string FilePath)
            //{
            //    Mat FirstImage = Mat.FromImageData(FileDatas[0]);

            //    if (IsImage)
            //    {
            //        FirstImage.SaveImage(FilePath);
            //    }
            //    else
            //    {
            //        VideoWriter Writer = new VideoWriter(FilePath, FourCC.XVID, VideoFPS, new OpenCvSharp.Size(FirstImage.Width, FirstImage.Height));

            //        for (int i = 0; i < FileDatas.Count; i++)
            //        {
            //            Writer.Write(Mat.FromImageData(FileDatas[i]));
            //        }

            //        Writer.Dispose();
            //    }
            //}

            public JObject SerializeJson()
            {
                JObject Json = new JObject();

                Json["ViewHoldingTimeSec"] = ViewHoldingTimeSec.ToString();
                Json["ViewSlideSpeed"] = ViewSlideSpeed.ToString();
                Json["VideoSpeed"] = VideoSpeed.ToString();
                Json["Itype"] = Itype.ToString();
                Json["SignType"] = SignType.ToString();

                return Json;
            }

            public void DeserializeJson(JObject info)
            {
                ViewHoldingTimeSec = double.Parse(info["ViewHoldingTimeSec"].ToString());
                ViewSlideSpeed = (SlideTime)Enum.Parse(typeof(SlideTime), info["ViewSlideSpeed"].ToString());
                VideoSpeed = (VideoSpeedRatio)Enum.Parse(typeof(VideoSpeedRatio), info["VideoSpeed"].ToString());
                Itype = (ImageType)Enum.Parse(typeof(ImageType), info["Itype"].ToString());
                SignType = (SignTypes)Enum.Parse(typeof(SignTypes), info["SignType"].ToString());
            }



            #endregion

            public SignInfo(string filepath, JObject info = null)
            {
                SignFile = new FileInfo(filepath);

                if (info != null)
                    DeserializeJson(info);
            }
        }



        #region [ Converter]

        public static class CollectConverter
        {
            public static double VideoSpeedRatio2Value(VideoSpeedRatio speed)
            {
                string valuestr = Enum.GetName(typeof(VideoSpeedRatio), speed).Substring(5);

                double value = Double.Parse(valuestr) / 100;

                return value;
            }

            public static VideoSpeedRatio Value2VideoSpeedRatio(double speed)
            {
                VideoSpeedRatio vspeed = VideoSpeedRatio.Ratio100;

                foreach (VideoSpeedRatio vs in Enum.GetValues(typeof(VideoSpeedRatio)))
                {
                    if (Enum.GetName(typeof(VideoSpeedRatio), vs).Contains(string.Format("{0:D3}", (int)(speed * 100))))
                    {
                        vspeed = vs;
                    }
                }

                return vspeed;
            }

            // 1 ~ 5 to 를 변환함
            public static int SlideTime2Value(SlideTime time)
            {
                return ((int)time - 12) / -2;
            }

            public static SlideTime Value2SlideTime(int value)
            {
                return (SlideTime)(12 + (value * -2));
            }
        }

        public class CollectTypes
        {
            ObservableCollection<string> _ImageTypes = null;
            public ObservableCollection<string> ImageTypes
            {
                get
                {
                    if (_ImageTypes == null)
                    {
                        _ImageTypes = new ObservableCollection<string>();

                        foreach (ImageType type in Enum.GetValues(typeof(ImageType)))
                        {
                            string typename = "";

                            switch (type)
                            {
                                case ImageType.Stop:
                                    {
                                        typename = "정지";
                                        break;
                                    }
                                case ImageType.Slide:
                                    {
                                        typename = "오른쪽에서 왼쪽으로 슬라이드";
                                        break;
                                    }
                            }

                            _ImageTypes.Add(typename);
                        }
                    }

                    return _ImageTypes;
                }
            }

            ObservableCollection<double> _VideoSpeedRatios = null;
            public ObservableCollection<double> VideoSpeedRatios
            {
                get
                {
                    if (_VideoSpeedRatios == null)
                    {
                        _VideoSpeedRatios = new ObservableCollection<double>();

                        foreach (VideoSpeedRatio speed in Enum.GetValues(typeof(VideoSpeedRatio)))
                        {
                            _VideoSpeedRatios.Add(CollectConverter.VideoSpeedRatio2Value(speed));
                        }
                    }

                    return _VideoSpeedRatios;
                }
            }
        }

        #endregion

        #region [ Protocol ]

        public static class RequestInfo
        {
            public static class ToLEDServer
            {
                public enum Code
                {
                    NonMatch = 0,
                    GetIlligalParkingDevice = 1000,
                    GetIlligalParkingSite = 1001,
                    GetSmartPlatformDevice = 2000,
                    GetSmartPlatformSite = 2001,
                    GetGroup = 3000,
                    AddIlligalParkingDevice = 1002,
                    AddSmartPlatformDevice = 2002,
                    AddGroup = 3001,
                    DelIlligalParkingDevice = 1003,
                    DelSmartPlatformDevice = 2003,
                    DelGroup = 3002,
                    ModIlligalParkingDevice = 1004,
                    ModSmartPlatformDevice = 2004,
                    ModGroup = 3003,
                    GetNonPCSign = 4000,
                    GetPCSign = 4001,
                    ModNonPCSign = 4002,
                    ModPCSign = 4003,
                    GetEventSign = 4004,
                    ModEventSign = 4005,
                    CheckAccount = 10000,
                    AddReserveSign = 4006,
                    SendNonPCLEDSign = 4007,
                    SendNonPCLEDSignClear = 4008,
                    AddSchedule = 5000,
                    DelSchedule = 5001,
                }

                public static class JsonKey
                {
                    public static readonly string Code = "code";
                    //public static readonly string UserID = "user_id";
                    public static readonly string UserInfo = "userinfo";
                    public static readonly string GroupInfo = "groupinfo";
                    public static readonly string DeviceInfo = "deviceinfo";
                    public static readonly string ReserveSignInfo = "reservesigninfo";

                    public static readonly string SignName = "sign_name";
                    public static readonly string SignFileName = "sign_filename";
                    public static readonly string SignFileExtension = "sign_extension"; // EX) .mp4, .png
                    public static readonly string SignFileBase64 = "sign_filebase64";
                    public static readonly string SignSerialize = "sign_serialize";
                    public static string SignIndex(int i) { return $"sign_{i}"; }

                    public static string EventSignIndex(int i) { return $"eventsign_{i}"; }
                    public static readonly string EventSignName = "eventsign_name";
                    public static readonly string EventSignAllJson = "eventsign_alljson";
                    public static readonly string EventSignEventJson = "eventsign_eventjson";
                    public static readonly string EventSignBackgroundImageBase64 = "eventsign_backgroundimagebase64";

                    public static readonly string SendNonPCLEDSign_SmartPlatForm = "sendnonpcledsign_smartplatform";
                    public static readonly string SendNonPCLEDSign_IlligalParking = "sendnonpcledsign_illigalparking";
                    public static readonly string SendNonPCLEDSign_DeviceID = "device_id";
                    public static readonly string SendNonPCLEDSign_SignRoom = "room";
                    public static readonly string SendNonPCLEDSign_SignText = "text";
                    public static readonly string SendNonPCLEDSign_SignTextColor = "textcolor";
                    public static readonly string SendNonPCLEDSign_SignStayTime = "staytime";
                    public static readonly string SendNonPCLEDSign_SignEffect = "effect";
                    public static readonly string SendNonPCLEDSign_SignEffectSpeed = "effectspeed";

                    public static readonly string ScheduleID = "schedule_id";
                    public static readonly string ScheduleJson = "schedule_json";
                }

                public static Code GetCode(string code)
                {
                    Code ret = Code.NonMatch;

                    try
                    {
                        ret = (Code)int.Parse(code);
                    }
                    catch
                    {
                        ret = Code.NonMatch;
                    }

                    return ret;
                }

                public static string BaseURL(string IP, int Port) { return $"http://{IP}:{Port}/"; }
                public static string ContorlURL(string IP, int Port) { return $"{BaseURL(IP, Port)}ReqControl"; }
            }

            public static class ToLEDDisplay
            {
                public enum Code
                {
                    NonMatch = 0,
                    CheckProgram = 1,
                    ModBasicPicture = 1000,
                    ModStopSignalPicture = 1001,
                    ModNoIntrudeCarPicture = 1019,
                    ModStopLineEventSign = 1002,
                    ModDFSEventSign = 1003,
                    ModDFSWarningEventSign = 1004,
                    ModIlligalParkingEventSign = 1005,
                    ModBrightness = 1006,
                    ModEvent = 1007,
                    ModEventStopLine = 1008,
                    ModEventDFS = 1009,
                    ModEventIlligalParking = 1010,
                    ModDetectCarEventSign = 1011,
                    ModEventDetectCar = 1012,
                    ModDetectJayWalkEventSign = 1013,
                    ModEventDetectJayWalk = 1014,
                    ModDetectMotorBikeEventSign = 1015,
                    ModEventDetectMotorBike = 1016,
                    ModDetectPersonEventSign = 1017,
                    ModEventDetectPerson = 1018,
                }

                public static class JsonKey
                {
                    #region [ 문구 ]

                    public static readonly string Code = "code";
                    public static readonly string SignCount = "sign_count";
                    public static readonly string SignFileName = "signs_filename";
                    public static readonly string SignFileBase64 = "sign_filebase64";
                    public static readonly string SignSerialize = "sign_serialize";
                    public static string SignIndex(int i) { return $"sign_{i}"; }

                    #endregion

                    #region [ 이벤트 문구 ]

                    public static readonly string EventSignAllJson = "eventsign_alljson";
                    public static readonly string EventSignEventJson = "eventsign_eventjson";
                    public static readonly string EventSignBackgroundImageBase64 = "eventsign_backgroundimagebase64";

                    #endregion

                    #region [ PC 전광판 설정 ]

                    #region [ 밝기 ]

                    public static readonly string Brightness = "brightness";
                    public static readonly string BrightnessIsActivateSchedule = "brightness_isactivateschedule";
                    public static readonly string BrightnessScheduleStartTime = "brightness_schedulestarttime";
                    public static readonly string BrightnessScheduleEndTime = "brightness_scheduleendtime";
                    public static readonly string BrightnessScheduleValue = "brightness_schedulevalue";

                    #endregion

                    #region [ 이벤트 ]

                    #region [ 일반 ]

                    public static readonly string EventType_StopLine = "eventtype_stopline";
                    public static readonly string EventType_DFS = "eventtype_dfs";
                    public static readonly string EventType_IlligalParking = "eventtype_illigalparking";
                    public static readonly string EventType_DetectCar = "eventtype_detectcar";
                    public static readonly string EventType_DetectJayWalk = "eventtype_detectjaywalk";
                    public static readonly string EventType_DetectMotorBike = "eventtype_detectmotorbike";
                    public static readonly string EventType_DetectPerson = "eventtype_detectperson";
                    public static readonly string EventType_DetectBicycle = "eventtype_detectbicycle";
                    public static readonly string EventArray = "event_array";
                    public static readonly string EventTypeName = "event_typename";
                    public static readonly string EventPosition = "event_position";
                    public static readonly string EventIsActivate = "event_isactivate";

                    #endregion

                    #region [ 정지선 위반 단속 ]

                    public static readonly string StopLine_HoldingTimeSec = "stopline_holdingtimesec";
                    public static readonly string StopLine_SignalDataCheckTimeSec = "stopline_signalchecktimesec";
                    public static readonly string StopLine_IsActivateStopSignalPicture = "stopline_isactivatestopsignalpicture";

                    #endregion

                    #region [ DFS ]

                    public static readonly string DFS_HoldingTimeSec = "dfs_holdingtimesec";
                    public static readonly string DFS_RadarWaitTimeSec = "dfs_radarwaittimesec";
                    public static readonly string DFS_EventMinSpeed = "dfs_evntminspeed";
                    public static readonly string DFS_WarningEventMinSpeed = "dfs_eventwarningminspeed";

                    #endregion

                    #region [ 불법주정차 ]

                    public static readonly string IlligalParking_HoldingTimeSec = "illigalparking_holdingtimesec";

                    #endregion

                    #region [ 무단횡단 ]

                    public static readonly string DetectJayWalk_HoldingTimeSec = "detectjaywalk_holdingtimesec";

                    #endregion

                    #region [ 운전자 ]

                    public static readonly string DetectCar_HoldingTimeSec = "detectcar_holdingtimesec";

                    #endregion

                    #region [ 보행자 ]

                    public static readonly string DetectPerson_HoldingTimeSec = "detectperson_holdingtimesec";

                    #endregion

                    #region [ 자전거 ]

                    public static readonly string DetectBicycle_HoldingTimeSec = "detectbicycle_holdingtimesec";

                    #endregion

                    #region [ 이륜차 ]

                    public static readonly string DetectMotorBike_HoldingTimeSec = "detectmotorbike_holdingtimesec";

                    #endregion

                    #endregion

                    #endregion
                }

                public static Code GetCode(string code)
                {
                    Code ret = Code.NonMatch;

                    try
                    {
                        ret = (Code)int.Parse(code);
                    }
                    catch
                    {
                        ret = Code.NonMatch;
                    }

                    return ret;
                }

                public static string BaseURL(string IP, int Port) { return $"http://{IP}:{Port}/"; }
                public static string ControlURL(string IP, int Port) { return $"{BaseURL(IP, Port)}ReqControl"; }           
            }
        }

        public static class ResponseInfo
        {
            public static class FromLEDServer
            {
                public static class ResControl
                {
                    public enum Code
                    {
                        Success = 0,
                        RequestError = 1,
                        NonMatchCode = 2,
                        NotUseDB = 3,
                        LoginSuccess = 10000,
                        LoginFail = 10001,
                    }

                    public static class JsonKey
                    {
                        public static readonly string DataArray = "data_array";
                        public static readonly string UserInfo = "user_info";
                        public static readonly string ResultCode = "result_code";
                        public static readonly string ResultDesc = "result_desc";
                        public static readonly string SignByteArrayBase64 = "sign_bytesbase64";
                        public static readonly string SignFileTail = "sign_filetail";
                        public static string SignIndex(int i) { return $"sign_{i}"; }
                    }

                    public static JObject GetResult(Code code)
                    {
                        JObject Json = new JObject();
                        Json[JsonKey.ResultCode] = (int)code;
                        Json[JsonKey.ResultDesc] = code.ToString();

                        return Json;
                    }

                    public static JObject GetResult(Code code, Exception ex)
                    {
                        JObject Json = new JObject();
                        Json[JsonKey.ResultCode] = (int)code;
                        Json[JsonKey.ResultDesc] = ex.Message;

                        return Json;
                    }
                }
            }

            public static class FromLEDDisplay
            {
                public enum Code
                {
                    Success = 0,
                    RequestError = 1,
                    NonMatchCode = 2,
                }

                public static class JsonKey
                {
                    public static readonly string ResultCode = "result_code";
                    public static readonly string ResultDesc = "result_desc";
                }

                public static JObject GetResult(Code code)
                {
                    JObject Json = new JObject();
                    Json[JsonKey.ResultCode] = (int)code;
                    Json[JsonKey.ResultDesc] = code.ToString();

                    return Json;
                }

                public static JObject GetResult(Code code, Exception ex)
                {
                    JObject Json = new JObject();
                    Json[JsonKey.ResultCode] = (int)code;
                    Json[JsonKey.ResultDesc] = ex.Message;

                    return Json;
                }
            }
        }

        #endregion

    }
}
