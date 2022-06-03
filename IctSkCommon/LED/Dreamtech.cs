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
    public static class Dreamtech
    {
        static readonly byte SOH = 0x7e;
        static readonly byte ID_PC = 0x30;
        static readonly byte ID_LED = 0x31;

        public enum Command
        {
            SendPage = 'A',
            LEDOnOff = 'P',
            Brightness = 'R',
        }

        public enum Room
        {
            Room_1 = 1,
            Room_2 = 2,
            Room_3 = 3,
            Room_4 = 4,
            Room_5 = 5,
        }

        public enum TextColor
        {
            Black = 0,
            Red = 1,
            Green = 2,
            Yellow = 3,
            Blue = 7,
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

        public enum Effect
        {
            Stop = 0,
            MoveLeft = 1
        }

        public enum EffectSpeed
        {
            // Slow
            Speed_1 = 1,
            Speed_2 = 3,
            Speed_3 = 5,
            Speed_4 = 7,
            // Fast
            Speed_5 = 9,
        }

        public class LEDTcpDreamtech : TcpCommon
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
                if (Response.Count >= 16)
                {
                    if ((Response[13] == (byte)'O') &&
                        (Response[14] == (byte)'K'))
                        IsSuccess = true;
                }
            }

            #endregion

            public LEDTcpDreamtech(string ip, int port) : base(ip, port)
            {

            }

           
        }

        public static TcpCommon CommonSend(string ip, int port, LEDCommon.Room room, string text, List<LEDCommon.TextColor> textcolor, LEDCommon.StayTime staytime, LEDCommon.Effect effect, LEDCommon.EffectSpeed effectspeed)
        {
            Room Conv_room = (Room)Enum.Parse(typeof(Room), Enum.GetName(typeof(LEDCommon.Room), room));

            List<TextColor> Conv_textcolor = new List<TextColor>();
            foreach (LEDCommon.TextColor tc in textcolor)
                Conv_textcolor.Add((TextColor)Enum.Parse(typeof(TextColor), Enum.GetName(typeof(LEDCommon.TextColor), tc)));



            Effect Conv_effect = (Effect)Enum.Parse(typeof(Effect), Enum.GetName(typeof(LEDCommon.Effect), effect));
            EffectSpeed Conv_effectspeed = (EffectSpeed)Enum.Parse(typeof(EffectSpeed), Enum.GetName(typeof(LEDCommon.EffectSpeed), effectspeed));
            StayTime Conv_staytime = (StayTime)Enum.Parse(typeof(StayTime), Enum.GetName(typeof(LEDCommon.StayTime), staytime));

            return SendPage(ip, port, Conv_room, text, Conv_textcolor, Conv_effect, Conv_effectspeed, Conv_staytime);
        }

        public static LEDTcpDreamtech SendPage(string ip, int port, Room room, string text, List<TextColor> textcolor, Effect effect, EffectSpeed effectspeed, StayTime staytime)
        {
            int checklenght = text.Length + textcolor.Count;
            if (!(checklenght == (text.Length * 2)))
            {
                throw new Exception("Non Match Text and Property");
            }

            byte[] textbytes = Encoding.Default.GetBytes(text);
            byte[] textpropbytes = MakePropertyArray(text, textcolor);
            int bodycrc = 2 + 11 + (textbytes.Length * 2);

            byte[] buf = new byte[6 + bodycrc];
            Array.Clear(buf, 0, buf.Length);

            buf[0] = SOH;
            buf[1] = SOH;
            buf[2] = ID_LED;
            buf[3] = ID_PC;
            buf[4] = (byte)(bodycrc >> 8);
            buf[5] = (byte)bodycrc;
            buf[6] = (byte)Command.SendPage;
            buf[7] = (byte)Encoding.Default.GetBytes("0")[0];
            buf[8] = (byte)Encoding.Default.GetBytes(((int)room).ToString())[0];
            buf[9] = (byte)Encoding.Default.GetBytes("0")[0]; // 해당 번호 삭제
            buf[10] = (byte)Encoding.Default.GetBytes("0")[0]; ; // 이전 이미지 지운 후
            buf[11] = (byte)Encoding.Default.GetBytes("0")[0]; 
            buf[12] = (byte)Encoding.Default.GetBytes(((int)effect).ToString())[0];
            buf[13] = (byte)Encoding.Default.GetBytes(((int)effectspeed).ToString())[0];
            buf[14] = (byte)Encoding.Default.GetBytes(((int)staytime).ToString())[0];// 초 단위
            buf[15] = (byte)Encoding.Default.GetBytes("0")[0];   
            buf[16] = (byte)Encoding.Default.GetBytes("9")[0];
            buf[17] = (byte)Encoding.Default.GetBytes("9")[0]; // 지속적인 표출

            Array.Copy(textbytes, 0, buf, 18, textbytes.Length);
            Array.Copy(textpropbytes, 0, buf, 18 + textbytes.Length, textpropbytes.Length);

            byte crc = buf[0];
            for (int i = 1; i < (buf.Length - 1); i++)
                crc ^= buf[i];

            buf[buf.Length - 1] = crc;

            LEDTcpDreamtech client = new LEDTcpDreamtech(ip, port);
            //client.Connect();
            client.Send(buf, 14, true);
            client.CheckResponse();

            return client;

        }

        static byte[] MakePropertyArray(string text, List<TextColor> textcolor)
        {
            List<byte> retlist = new List<byte>();

            for (int i = 0; i < text.Length; i++)
            {
                byte prop = MakeProperty(textcolor[i]);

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

        static byte MakeProperty(TextColor textcolor)
        {
            // 속성 정보 참고
            return (byte)((byte)textcolor | 0b00110000);
        }
    }
}
