using IctSkCommon.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WatsonTcp;
using static IctSkCommon.LED.NonPCLED;

namespace IctSkCommon.LED
{
    public static class Adtronic
    {
        static readonly byte STX = 0x02;
        static readonly byte ETX = 0x03;

        public enum Command
        {
            SendRoom = 0x30,
            RemoveAllRoom = 0x31,
            EventOn = 0x32,
            EventOff = 0x33,
            LEDOn = 0x35,
            LEDOff = 0x36,
            Brightness = 0x37,
        }

        public enum Room
        {
            Room_1 = 0,
            Room_2 = 1,
            Room_3 = 2,
            Room_4 = 3,
            Room_5 = 4,
        }

        public enum TextColor
        {
            Red = 0b0000_0000,
            Green = 0b0100_0000,
            Yellow = 0b1000_0000,
            Black = 0b1100_0000,
            Magenta = 0b0000_0001,
            Cyan = 0b0100_0001,
            White = 0b1000_0001,
            Blue = 0b1100_0001,
        }

        public enum BackgroundColor
        {
            Black = 0b0000_0000,
            Red = 0b0001_0000,
            Green = 0b0010_0000,
            Yellow = 0b0011_0000,
        }

        public enum FontFamily
        {
            GULIM = 0b0000_0000,
            Gungseo = 0b0001_0000,
        }

        public enum TextBlink
        {
            Blink = 0b0100_0000,
            NotBlink = 0b0000_0000,
        }

        public enum EffectOpen
        {
            Stop = 16,
            MoveLeft = 0,
        }

        public enum EffectClose
        {
            Stop = 15,
            MoveLeft = 0,
        }

        public enum StayTime
        {
            Sec_1 = 1,
            Sec_2 = 2,
            Sec_3 = 3,
            Sec_4 = 4,
            Sec_5 = 5,
            Sec_6 = 6,
            Sec_7 = 7,
            Sec_8 = 8,
            Sec_9 = 9,
        }

        public enum EffectSpeed
        {
            // Slow
            Speed_1 = 4,
            Speed_2 = 3,
            Speed_3 = 2,
            Speed_4 = 1,
            // Fast
            Speed_5 = 0,
        }

        public class LEDTcpAdtronic : TcpCommon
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
                if (Response.Count >= 8)
                {
                    if ((Response[4] == (byte)'O') &&
                        (Response[5] == (byte)'K'))
                        IsSuccess = true;
                }
            }

            #endregion

            public LEDTcpAdtronic(string ip, int port) : base(ip, port)
            {
                //OnReceiveCheck += CheckResponse;
            }

        }

        public static TcpCommon CommonSend(string ip, int port, LEDCommon.Room room, string text, List<LEDCommon.TextColor> textcolor, LEDCommon.StayTime staytime, LEDCommon.Effect effect, LEDCommon.EffectSpeed effectspeed)
        {
            Room Conv_room = (Room)Enum.Parse(typeof(Room), Enum.GetName(typeof(LEDCommon.Room), room));

            List<TextColor> Conv_textcolor = new List<TextColor>();
            foreach (LEDCommon.TextColor tc in textcolor)
                Conv_textcolor.Add((TextColor)Enum.Parse(typeof(TextColor), Enum.GetName(typeof(LEDCommon.TextColor), tc)));

            List<BackgroundColor> Conv_backgroundcolor = new List<BackgroundColor>();
            for (int i = 0; i < Conv_textcolor.Count; i++)
                Conv_backgroundcolor.Add(BackgroundColor.Black);

            List<FontFamily> Conv_fontfamily = new List<FontFamily>();
            for (int i = 0; i < Conv_textcolor.Count; i++)
                Conv_fontfamily.Add(FontFamily.GULIM);

            EffectOpen Conv_effectopen = (EffectOpen)Enum.Parse(typeof(EffectOpen), Enum.GetName(typeof(LEDCommon.Effect), effect));
            EffectClose Conv_effectclose = (EffectClose)Enum.Parse(typeof(EffectClose), Enum.GetName(typeof(LEDCommon.Effect), effect));
            EffectSpeed Conv_effectspeed = (EffectSpeed)Enum.Parse(typeof(EffectSpeed), Enum.GetName(typeof(LEDCommon.EffectSpeed), effectspeed));
            StayTime Conv_staytime = (StayTime)Enum.Parse(typeof(StayTime), Enum.GetName(typeof(LEDCommon.StayTime), staytime));


            return SendRoom(ip, port, Conv_room, text, Conv_textcolor, Conv_backgroundcolor, Conv_fontfamily, Conv_effectopen, Conv_effectclose, Conv_effectspeed, Conv_staytime);
        }

        public static LEDTcpAdtronic SendRoom(string ip, int port, Room room, string text, List<TextColor> textcolor, List<BackgroundColor> backgroundcolor, List<FontFamily> fontfamily, EffectOpen effectopen, EffectClose effectclose, EffectSpeed effectspeed, StayTime staytime)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count + fontfamily.Count;
            if (!(checklenght == (text.Length * 4)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] buf = new byte[1024];
            Array.Clear(buf, 0, buf.Length);
            int len = 551;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;
            buf[3] = (byte)Command.SendRoom;
            buf[4] = (byte)room;
            buf[5] = 0;
            buf[6] = (byte)effectopen;
            buf[7] = (byte)staytime;
            buf[8] = (byte)effectclose;
            buf[9] = (byte)effectspeed;

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor, fontfamily);

            Array.Copy(textbytes, 0, buf, 37, textbytes.Length);
            Array.Copy(textpropbytes, 0, buf, 293, textbytes.Length);

            int sum = 0;

            for (int i = 0; i < (len - 2); i++)
                sum += buf[i];

            buf[549] = (byte)sum;
            buf[550] = ETX;

            LEDTcpAdtronic client = new LEDTcpAdtronic(ip, port);
            //client.Connect();
            //client.Send(buf);
            //client.Disconnect();

            client.Send(buf, 8, true);
            client.CheckResponse();

            return client;
        }

        // 깜빡임 추가
        public static LEDTcpAdtronic SendRoom(string ip, int port, Room room, string text, List<TextColor> textcolor, List<BackgroundColor> backgroundcolor, List<FontFamily> fontfamily, List<bool> isblink, EffectOpen effectopen, EffectClose effectclose, EffectSpeed effectspeed, StayTime staytime)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count + fontfamily.Count;
            if (!(checklenght == (text.Length * 4)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] buf = new byte[1024];
            Array.Clear(buf, 0, buf.Length);
            int len = 551;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;
            buf[3] = (byte)Command.SendRoom;
            buf[4] = (byte)room;
            buf[5] = 0;
            buf[6] = (byte)effectopen;
            buf[7] = (byte)staytime;
            buf[8] = (byte)effectclose;
            buf[9] = (byte)effectspeed;

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor, fontfamily, isblink);

            Array.Copy(textbytes, 0, buf, 37, textbytes.Length);
            Array.Copy(textpropbytes, 0, buf, 293, textbytes.Length);

            int sum = 0;

            for (int i = 0; i < (len - 2); i++)
                sum += buf[i];

            buf[549] = (byte)sum;
            buf[550] = ETX;

            LEDTcpAdtronic client = new LEDTcpAdtronic(ip, port);
            //client.Connect();
            //client.Send(buf);
            //client.Disconnect();

            client.Send(buf, 8, true);
            client.CheckResponse();

            return client;
        }

        public static byte[] SendRoomToBytes(string ip, int port, Room room, string text, List<TextColor> textcolor, List<BackgroundColor> backgroundcolor, List<FontFamily> fontfamily, List<bool> isblink, EffectOpen effectopen, EffectClose effectclose, EffectSpeed effectspeed, StayTime staytime)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count + fontfamily.Count;
            if (!(checklenght == (text.Length * 4)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] buf = new byte[1024];
            Array.Clear(buf, 0, buf.Length);
            int len = 551;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;
            buf[3] = (byte)Command.SendRoom;
            buf[4] = (byte)room;
            buf[5] = 0;
            buf[6] = (byte)effectopen;
            buf[7] = (byte)staytime;
            buf[8] = (byte)effectclose;
            buf[9] = (byte)effectspeed;

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor, fontfamily, isblink);

            Array.Copy(textbytes, 0, buf, 37, textbytes.Length);
            Array.Copy(textpropbytes, 0, buf, 293, textbytes.Length);

            int sum = 0;

            for (int i = 0; i < (len - 2); i++)
                sum += buf[i];

            buf[549] = (byte)sum;
            buf[550] = ETX;

            return buf;
        }

        public static LEDTcpAdtronic SendEventOn(string ip, int port, string text, List<TextColor> textcolor, List<BackgroundColor> backgroundcolor, List<FontFamily> fontfamily, List<bool> isblink, EffectOpen effectopen, EffectClose effectclose, EffectSpeed effectspeed, StayTime staytime)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count + fontfamily.Count;
            if (!(checklenght == (text.Length * 4)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] buf = new byte[1024];
            Array.Clear(buf, 0, buf.Length);

            int len = 550;
            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;

            buf[3] = (byte)Command.EventOn;

            buf[5] = (byte)effectopen;
            buf[6] = (byte)staytime;
            buf[7] = (byte)effectclose;
            buf[8] = (byte)effectspeed;

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor, fontfamily, isblink);

            Array.Copy(textbytes, 0, buf, 36, textbytes.Length);
            Array.Copy(textpropbytes, 0, buf, 292, textbytes.Length);

            byte CalcSum = 0;
            for (int i = 0; i < len - 2; i++) CalcSum += buf[i];

            buf[548] = CalcSum;
            buf[549] = ETX;

            LEDTcpAdtronic client = new LEDTcpAdtronic(ip, port);
            //client.Connect();
            //client.Send(buf);
            //client.Disconnect();

            client.Send(buf, 8, true);
            client.CheckResponse();

            return client;
        }

        public static byte[] SendEventOnToBytes(string ip, int port, string text, List<TextColor> textcolor, List<BackgroundColor> backgroundcolor, List<FontFamily> fontfamily, List<bool> isblink, EffectOpen effectopen, EffectClose effectclose, EffectSpeed effectspeed, StayTime staytime)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count + fontfamily.Count;
            if (!(checklenght == (text.Length * 4)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] buf = new byte[1024];
            Array.Clear(buf, 0, buf.Length);

            int len = 550;
            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;

            buf[3] = (byte)Command.EventOn;

            buf[5] = (byte)effectopen;
            buf[6] = (byte)staytime;
            buf[7] = (byte)effectclose;
            buf[8] = (byte)effectspeed;

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor, fontfamily, isblink);

            Array.Copy(textbytes, 0, buf, 36, textbytes.Length);
            Array.Copy(textpropbytes, 0, buf, 292, textbytes.Length);

            byte CalcSum = 0;
            for (int i = 0; i < len - 2; i++) CalcSum += buf[i];

            buf[548] = CalcSum;
            buf[549] = ETX;


            return buf;
        }

        public static LEDTcpAdtronic SendEventOff(string ip, int port)
        {
            byte[] buf = new byte[16];
            Array.Clear(buf, 0, buf.Length);

            int len = 6;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;

            buf[3] = (byte)Command.EventOff;

            byte CalcSum = 0;
            for (int i = 0; i < len - 2; i++) CalcSum += buf[i];

            buf[4] = CalcSum;
            buf[5] = ETX;

            LEDTcpAdtronic client = new LEDTcpAdtronic(ip, port);
            //client.Connect();
            //client.Send(buf);
            //client.Disconnect();

            client.Send(buf, 8, true);
            client.CheckResponse();

            return client;
        }

        public static byte[] SendEventOffToBytes(string ip, int port)
        {
            byte[] buf = new byte[16];
            Array.Clear(buf, 0, buf.Length);

            int len = 6;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;

            buf[3] = (byte)Command.EventOff;

            byte CalcSum = 0;
            for (int i = 0; i < len - 2; i++) CalcSum += buf[i];

            buf[4] = CalcSum;
            buf[5] = ETX;


            return buf;
        }

        public static LEDTcpAdtronic ClearRoom(string ip, int port)
        {
            byte[] buf = new byte[16];
            Array.Clear(buf, 0, buf.Length);
            int len = 6;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;
            buf[3] = (byte)Command.RemoveAllRoom;

            int sum = 0;

            for (int i = 0; i < (len - 2); i++)
                sum += buf[i];

            buf[4] = (byte)sum;
            buf[5] = ETX;

            LEDTcpAdtronic client = new LEDTcpAdtronic(ip, port);
            //client.Connect();
            //client.Send(buf);
            //client.CheckResponse();
            //client.Disconnect();

            client.Send(buf, 8, true);
            client.CheckResponse();

            return client;
        }

        public static byte[] ClearRoomToBytes(string ip, int port)
        {
            byte[] buf = new byte[16];
            Array.Clear(buf, 0, buf.Length);
            int len = 6;

            buf[0] = STX;
            buf[1] = (byte)(len >> 8);
            buf[2] = (byte)len;
            buf[3] = (byte)Command.RemoveAllRoom;

            int sum = 0;

            for (int i = 0; i < (len - 2); i++)
                sum += buf[i];

            buf[4] = (byte)sum;
            buf[5] = ETX;


            return buf;
        }

        static byte[] MakePropertyArray(string text, List<TextColor> textcolor, List<BackgroundColor> backgroundcolor, List<FontFamily> fontfamily, List<bool> isblink = null)
        {
            List<byte> retlist = new List<byte>();

            for (int i = 0; i < text.Length; i++)
            {
                byte prop = MakeProperty(textcolor[i], backgroundcolor[i], fontfamily[i], isblink?[0]);

                if (char.GetUnicodeCategory(text[i]) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    retlist.Add(prop);
                    retlist.Add(prop);
                }
                else
                {
                    retlist.Add(prop);
                }
            }

            byte[] ret = new byte[retlist.Count];

            for (int i = 0; i < retlist.Count; i++)
            {
                ret[i] = retlist[i];
            }

            return ret;
        }

        static byte MakeProperty(TextColor textcolor, BackgroundColor backgroundcolor, FontFamily fontfamily, bool? blink)
        {
            return (byte)((byte)textcolor | (byte)backgroundcolor | (byte)fontfamily | (byte)(blink == null? TextBlink.NotBlink : blink.Value ? TextBlink.Blink : TextBlink.NotBlink));
        }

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
    }
}
