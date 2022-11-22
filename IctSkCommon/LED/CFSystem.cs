using IctSkCommon.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IctSkCommon.LED.NonPCLED;

namespace IctSkCommon.LED
{
    public static class CFSystem
    {
        static readonly byte STX = 0x02;
        static readonly byte ETX = 0x03;

        public enum Command
        {
            INSERT = 0x84,
            DELETE = 0x85,
            POWER = 0x86,
            SIGNAL_A = 0x87,
            SIGNAL_B = 0x88,
            BRIGHTNESS = 0x89,
            SAVE = 0xE0,
            NET_SET = 0x31,
            NET_READ = 0x32,
            DISPLAY = 0x33,
            MODULE = 0x34
        }

        public static class Effect
        {
            public static readonly string None = "0900";
            public static readonly string Left = "0400";

            public static string CommonToString(LEDCommon.Effect ef)
            {
                string val_ef = None;

                switch(ef)
                {
                    case LEDCommon.Effect.Stop:
                        {
                            val_ef = None;
                            break;
                        }
                    case LEDCommon.Effect.MoveLeft:
                        {
                            val_ef = Left;
                            break;
                        }
                }

                return val_ef;
            }
        }

        public static class TextColor
        {
            public static readonly string Red = "01";
            public static readonly string Yellow = "02";
            public static readonly string Green = "03";
            public static readonly string Blue = "05";

            public static string CommonToString(LEDCommon.TextColor tc)
            {
                string val_tc = Red;

                switch(tc)
                {
                    case LEDCommon.TextColor.Red:
                        {
                            val_tc = Red;
                            break;
                        }
                    case LEDCommon.TextColor.Yellow:
                        {
                            val_tc = Yellow;
                            break;
                        }
                    case LEDCommon.TextColor.Green:
                        {
                            val_tc = Green;
                            break;
                        }
                    case LEDCommon.TextColor.Blue:
                        {
                            val_tc = Blue;
                            break;
                        }
                }

                return val_tc;
            }
        }

        public enum Room
        {
            Room_1,
            Room_2,
            Room_3,
            Room_4,
            Room_5,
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

        public enum EffectSpeed
        {
            // Fast
            Speed_1,
            Speed_2,
            Speed_3,
            Speed_4,
            // Slow
            Speed_5,
        }

        public class LEDTcpCFSSystem : TcpCommon
        {
            #region [ Prop ]



            #endregion

            #region [ Func ]

            //public override void MessageReceived(object sender, MessageReceivedEventArgs args)
            //{
            //    base.MessageReceived(sender, args);
            //    CheckResponse();
            //}

            public void CheckResponse()
            {
                //if (Response.Count >= 8)
                //{
                //    if ((Response[4] == (byte)'O') &&
                //        (Response[5] == (byte)'K'))
                //        IsSuccess = true;
                //}

                if (Response.Count >= 7)
                {
                    if ((Response[4] == 0x01) &&
                        ((Response[5] == 0x88) || (Response[5] == 0x89)))
                        IsSuccess = true;
                }
            }

            #endregion

            public LEDTcpCFSSystem(string ip, int port) : base(ip, port)
            {
                //OnReceiveCheck += CheckResponse;
            }

        }

        public static TcpCommon CommonSend(string ip, int port, LEDCommon.Room room, string text, List<LEDCommon.TextColor> textcolor, LEDCommon.StayTime staytime, LEDCommon.Effect effect, LEDCommon.EffectSpeed effectspeed)
        {
            Room Conv_room = (Room)Enum.Parse(typeof(Room), Enum.GetName(typeof(LEDCommon.Room), room));

            List<string> Conv_textcolor = new List<string>();
            foreach (LEDCommon.TextColor tc in textcolor)
                Conv_textcolor.Add(TextColor.CommonToString(tc));


            string Conv_effect = Effect.CommonToString(effect);
            EffectSpeed Conv_effectspeed = (EffectSpeed)Enum.Parse(typeof(EffectSpeed), Enum.GetName(typeof(LEDCommon.EffectSpeed), effectspeed));
            StayTime Conv_staytime = (StayTime)Enum.Parse(typeof(StayTime), Enum.GetName(typeof(LEDCommon.StayTime), staytime));


            return SendRoom(ip, port, Conv_room, text, Conv_textcolor, Conv_effect, Conv_effectspeed, Conv_staytime);
        }

        public static LEDTcpCFSSystem SendRoom(string ip, int port, Room room, string text, List<string> textcolor, string effect, EffectSpeed effectspeed, StayTime staytime)
        {
            List<byte> buf_list = new List<byte>();

            buf_list.Add(STX);
            buf_list.Add((byte)Command.INSERT);

            string RST = "0";
            string EVT = "0";

            string LNE = "1";
            string YSZ = "1";
            string EFF = $"{effect}{effect}{effect}";
            string DLY = $"{((int)staytime) + 1}";

            string TXT = "";

            for (int i = 0; i < text.Length; i++)
            {
                TXT += $"$c{textcolor[i]}{text[i]}";
            }

            string SPD = $"{((int)effectspeed) + 1}";

            string Set_Data_str = "";
            Set_Data_str += $"RST={RST},";
            Set_Data_str += $"EVT={EVT},";
            Set_Data_str += $"LNE={LNE},";
            Set_Data_str += $"YSZ={YSZ},";
            Set_Data_str += $"EFF={EFF},";
            Set_Data_str += $"DLY={DLY},";
            Set_Data_str += $"TXT={TXT},";
            Set_Data_str += $"SPD={SPD}";

            byte[] Set_Data = Encoding.Unicode.GetBytes(Set_Data_str);

            buf_list.Add((byte)(Set_Data.Length >> 8));
            buf_list.Add((byte)(Set_Data.Length));

            foreach (byte data in Set_Data) 
            {
                buf_list.Add(data);
            }

            int sum = 0;
            foreach (byte data in buf_list) 
                sum += data;

            buf_list.Add((byte)sum);
            buf_list.Add(ETX);

            byte[] buf = new byte[buf_list.Count];
            for (int i = 0; i < buf_list.Count; i++)
            {
                buf[i] = buf_list[i];
            }

            LEDTcpCFSSystem client = new LEDTcpCFSSystem(ip, port);

            client.Send(buf, 7, true);
            client.CheckResponse();

            return client;
        }

        public static LEDTcpCFSSystem ClearRoom(string ip, int port)
        {
            List<byte> buf_list = new List<byte>();

            buf_list.Add(STX);
            buf_list.Add((byte)Command.DELETE);

            string Set_Data_str = "";
            Set_Data_str += $"IDX=99";

            byte[] Set_Data = Encoding.Unicode.GetBytes(Set_Data_str);

            buf_list.Add((byte)(Set_Data.Length >> 8));
            buf_list.Add((byte)(Set_Data.Length));

            foreach (byte data in Set_Data)
            {
                buf_list.Add(data);
            }

            int sum = 0;
            foreach (byte data in buf_list)
                sum += data;

            buf_list.Add((byte)sum);
            buf_list.Add(ETX);

            byte[] buf = new byte[buf_list.Count];
            for (int i = 0; i < buf_list.Count; i++)
            {
                buf[i] = buf_list[i];
            }

            LEDTcpCFSSystem client = new LEDTcpCFSSystem(ip, port);

            client.Send(buf, 7, true);
            client.CheckResponse();

            return client;
        }
    }
}
