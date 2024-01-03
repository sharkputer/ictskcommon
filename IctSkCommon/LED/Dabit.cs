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
    public static class Dabit
    {
        static readonly byte DLE = 0x10;
        static readonly byte STX = 0x02;
        static readonly byte ETX = 0x03;

        public enum Command
        {
            SendPage = 0x94,
            RegPageCount = 0x4c,
            ClearPage = 0x4b,
            LEDOnOff = 0x41,
            Brightness = 0x44,
        }

        public enum ReplyCommand
        {
            Success = 0x00,
        }

        public enum Room
        {
            RealTime = 0,
            Room_1 = 1,
            Room_2 = 2,
            Room_3 = 3,
            Room_4 = 4,
            Room_5 = 5,
        }

        public enum PropertyColor
        {
            Black = 0x00,
            Red = 0x01,
            Green = 0x02,
            Yellow = 0x03,
            Blue = 0x04,
            White = 0x07,
        }

        public enum FontSize
        {
            Size_12 = 0x01,
            Size_16 = 0x03,
            Size_20 = 0x04,
            Size_24 = 0x05,
            Size_28 = 0x06,
            Size_32 = 0x07,
        }

        public enum Effect
        {
            Stop = 0x01,
            MoveLeft = 0x06
        }

        public enum StayTime
        {
            Sec_1 = 0x02,
            Sec_2 = 0x04,
            Sec_3 = 0x06,
            Sec_4 = 0x08,
            Sec_5 = 0x0a,
            Sec_6 = 0x0c,
            Sec_7 = 0x0e,
            Sec_8 = 0x10,
            Sec_9 = 0x12,
            Sec_Non = 0x00,
        }

        public enum EffectSpeed
        {
            // Slow
            Speed_1 = 0x0e,
            Speed_2 = 0x13,
            Speed_3 = 0x17,
            Speed_4 = 0x1b,
            // Fast
            Speed_5 = 0x1f,
        }

        public class LEDTcpDabit : TcpCommon
        {
            #region [ Prop ]

            #endregion

            #region [ Func ]

            //public override void MessageReceived(object sender, MessageReceivedEventArgs args)
            //{
            //    base.MessageReceived(sender, args);


            //}

            public void CheckResponse()
            {
                if (Response.Count >= 8)
                {
                    if (Response[6] == (byte)ReplyCommand.Success)
                        IsSuccess = true;
                }
            }

            #endregion

            public LEDTcpDabit(string ip, int port) : base(ip, port)
            {

            }
        }

        public static TcpCommon CommonSend(string ip, int port, LEDCommon.Room room, string text, List<LEDCommon.TextColor> textcolor, LEDCommon.StayTime staytime, LEDCommon.Effect effect, LEDCommon.EffectSpeed effectspeed)
        {
            Room Conv_room = (Room)Enum.Parse(typeof(Room), Enum.GetName(typeof(LEDCommon.Room), room));

            List<PropertyColor> Conv_textcolor = new List<PropertyColor>();
            foreach (LEDCommon.TextColor tc in textcolor)
                Conv_textcolor.Add((PropertyColor)Enum.Parse(typeof(PropertyColor), Enum.GetName(typeof(LEDCommon.TextColor), tc)));

            List<PropertyColor> Conv_backgroundcolor = new List<PropertyColor>();
            for (int i = 0; i < Conv_textcolor.Count; i++)
                Conv_backgroundcolor.Add(PropertyColor.Black);


            Effect Conv_effect = (Effect)Enum.Parse(typeof(Effect), Enum.GetName(typeof(LEDCommon.Effect), effect));
            EffectSpeed Conv_effectspeed = (EffectSpeed)Enum.Parse(typeof(EffectSpeed), Enum.GetName(typeof(LEDCommon.EffectSpeed), effectspeed));
            StayTime Conv_staytime = (StayTime)Enum.Parse(typeof(StayTime), Enum.GetName(typeof(LEDCommon.StayTime), staytime));


            return SendMessage(ip, port, Conv_room, text, Conv_textcolor, Conv_backgroundcolor, Conv_staytime, Conv_effect, Conv_effectspeed);
        }

        public static LEDTcpDabit SendMessage(string ip, int port, Room room, string text, List<PropertyColor> textcolor, List<PropertyColor> backgroundcolor, StayTime staytime, Effect effect, EffectSpeed effectspeed)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count;
            if (!(checklenght == (text.Length * 3)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor);
            int len = 17 + (textbytes.Length * 2);

            // 문자 최대 400byte로 고정
            byte[] buf = new byte[7+ len];
            Array.Clear(buf, 0, buf.Length);

            buf[0] = DLE;
            buf[1] = STX;
            buf[3] = (byte)(len >> 8);
            buf[4] = (byte)len;
            buf[5] = (byte)Command.SendPage;
            /// DATA 시작 -5 인덱스
            buf[6] = (byte)room;
            buf[8] = 0x63;
            buf[9] = 0x01;
            buf[11] = (byte)FontSize.Size_32;
            buf[12] = (byte)effect;
            buf[13] = (byte)effect;
            buf[15] = (byte)effectspeed;
            buf[16] = (byte)staytime;

            //Array.Copy(textbytes, 0, buf, 22, textbytes.Length);
            //Array.Copy(textpropbytes, 0, buf, 22 + textbytes.Length, textpropbytes.Length);

            Array.Copy(textpropbytes, 0, buf, 22, textpropbytes.Length);
            Array.Copy(textbytes, 0, buf, 22 + textpropbytes.Length, textbytes.Length);

            buf[buf.Length - 2] = DLE;
            buf[buf.Length - 1] = ETX;

            //string str = ByteHexToHexString(buf);

            LEDTcpDabit client = new LEDTcpDabit(ip, port);
            //client.Connect();
            client.Send(buf, 9, true);
            client.CheckResponse();
            

            return client;
        }

        public static LEDTcpDabit SendMessage(string ip, int port, Room room, string text, FontSize fts, List<PropertyColor> textcolor, List<PropertyColor> backgroundcolor, StayTime staytime, Effect effect, EffectSpeed effectspeed)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count;
            if (!(checklenght == (text.Length * 3)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor);
            int len = 17 + (textbytes.Length * 2);

            // 문자 최대 400byte로 고정
            byte[] buf = new byte[7 + len];
            Array.Clear(buf, 0, buf.Length);

            buf[0] = DLE;
            buf[1] = STX;
            buf[3] = (byte)(len >> 8);
            buf[4] = (byte)len;
            buf[5] = (byte)Command.SendPage;
            /// DATA 시작 -5 인덱스
            buf[6] = (byte)room;
            buf[8] = 0x63;
            buf[9] = 0x01;
            buf[11] = (byte)fts;
            buf[12] = (byte)effect;
            buf[13] = (byte)effect;
            buf[15] = (byte)effectspeed;
            buf[16] = (byte)staytime;

            //Array.Copy(textbytes, 0, buf, 22, textbytes.Length);
            //Array.Copy(textpropbytes, 0, buf, 22 + textbytes.Length, textpropbytes.Length);

            Array.Copy(textpropbytes, 0, buf, 22, textpropbytes.Length);
            Array.Copy(textbytes, 0, buf, 22 + textpropbytes.Length, textbytes.Length);

            buf[buf.Length - 2] = DLE;
            buf[buf.Length - 1] = ETX;

            //string str = ByteHexToHexString(buf);

            LEDTcpDabit client = new LEDTcpDabit(ip, port);
            //client.Connect();
            client.Send(buf, 9, true);
            client.CheckResponse();


            return client;
        }

        public static LEDTcpDabit SendMessageJC(string ip, int port, Room room, string text, List<PropertyColor> textcolor, List<PropertyColor> backgroundcolor, StayTime staytime, Effect effect, EffectSpeed effectspeed, int TextNum)
        {
            int checklenght = text.Length + textcolor.Count + backgroundcolor.Count;
            if (!(checklenght == (text.Length * 3)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor, backgroundcolor);
            int len = 17 + (textbytes.Length * 2);

            // 문자 최대 400byte로 고정
            byte[] buf = new byte[7 + len];
            Array.Clear(buf, 0, buf.Length);

            buf[0] = DLE;
            buf[1] = STX;
            buf[3] = (byte)(len >> 8);
            buf[4] = (byte)len;
            buf[5] = (byte)Command.SendPage;
            /// DATA 시작 -5 인덱스
            buf[6] = (byte)room;
            buf[8] = 0x01;
            buf[9] = 0x01;
            buf[11] = (byte)FontSize.Size_16;
            buf[12] = (byte)effect;
            buf[13] = (byte)effect;
            buf[15] = (byte)effectspeed;
            buf[16] = (byte)staytime;
            // X 시작점, Y 시작점
            if (TextNum == 1)
                buf[17] = 0x04;
            else
                buf[17] = 0x03;
            buf[18] = 0x02;

            //Array.Copy(textbytes, 0, buf, 22, textbytes.Length);
            //Array.Copy(textpropbytes, 0, buf, 22 + textbytes.Length, textpropbytes.Length);

            Array.Copy(textpropbytes, 0, buf, 22, textpropbytes.Length);
            Array.Copy(textbytes, 0, buf, 22 + textpropbytes.Length, textbytes.Length);

            buf[buf.Length - 2] = DLE;
            buf[buf.Length - 1] = ETX;

            //string str = ByteHexToHexString(buf);

            LEDTcpDabit client = new LEDTcpDabit(ip, port);
            //client.Connect();
            client.Send(buf, 9, true);
            client.CheckResponse();


            return client;
        }

        public static string ByteHexToHexString(byte[] hex)
        {
            string result = string.Empty;
            foreach (byte c in hex)
                result += $"{c.ToString("x2").ToUpper()} ";
            return result;
        }

        public static LEDTcpDabit SetRoomSize(string ip, int port, int size)
        {
            byte[] buf = new byte[9];
            Array.Clear(buf, 0, buf.Length);

            buf[0] = DLE;
            buf[1] = STX;
            buf[4] = 0x02;
            buf[5] = (byte)Command.RegPageCount;
            buf[6] = (byte)size;
            buf[7] = DLE;
            buf[8] = ETX;

            LEDTcpDabit client = new LEDTcpDabit(ip, port);
            client.Send(buf, 9, true);
            client.CheckResponse();

            return client;
        }

        public static LEDTcpDabit ClearRoom(string ip, int port)
        {
            byte[] buf = new byte[9];
            Array.Clear(buf, 0, buf.Length);

            buf[0] = DLE;
            buf[1] = STX;
            buf[4] = 0x02;
            buf[5] = (byte)Command.ClearPage;
            buf[6] = 0x80;
            buf[7] = DLE;
            buf[8] = ETX;

            LEDTcpDabit client = new LEDTcpDabit(ip, port);
            client.Send(buf,9, true);
            client.CheckResponse();

            return client;
        }

        static byte[] MakePropertyArray(string text, List<PropertyColor> textcolor, List<PropertyColor> backgroundcolor)
        {
            List<byte> retlist = new List<byte>();

            for (int i = 0; i < text.Length; i++)
            {
                byte prop = MakeProperty(textcolor[i], backgroundcolor[i]);

                if (char.GetUnicodeCategory(text[i]) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    retlist.Add(prop);
                    retlist.Add(0x00);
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

        static byte MakeProperty(PropertyColor textcolor, PropertyColor backgroundcolor)
        {
            return (byte)((byte)textcolor | (byte)backgroundcolor << 4);
        }
    }
}
