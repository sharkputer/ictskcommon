using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        }

        public static class TextColor
        {
            public static readonly string Red = "01";
            public static readonly string Yellow = "02";
            public static readonly string Green = "03";
            public static readonly string Blue = "05";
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
    }
}
