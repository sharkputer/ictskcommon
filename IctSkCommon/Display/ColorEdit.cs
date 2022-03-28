using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls;
using DColor = System.Drawing.Color;
using MColor = System.Windows.Media.Color;

namespace IctSkCommon.Display
{
    public static class ColorEdit
    {
        #region [Pattern]

        public static class Pattern
        {
            #region [Telerik]

            public static class TelerikThemes
            {
                public static class Crystal
                {
                    public class ColorValues
                    {
                        public MColor AccentHighColor { get; set; }
                        public MColor AccentLowColor { get; set; }
                        public MColor AccentMouseOverHighColor { get; set; }
                        public MColor AccentMouseOverLowColor { get; set; }
                        public MColor AccentPressedColor { get; set; }
                        public MColor AccentFocusedColor { get; set; }
                        public MColor AccentSelectedColor { get; set; }
                        public MColor AccentBasicHighColor { get; set; }
                        public MColor AccentBasicLowColor { get; set; }
                    }

                    public enum FixHue
                    {
                        AccentHighColor = -30,
                        AccentLowColor = -29,
                        AccentMouseOverHighColor = -30,
                        AccentMouseOverLowColor = -29,
                        AccentPressedColor = -28,
                        AccentFocusedColor = -28,
                        AccentSelectedColor = -27,
                        AccentBasicHighColor = -30,
                        AccentBasicLowColor = -21
                    }

                    public static ColorValues ChangeHue(MColor newclr)
                    {
                        ColorValues NewPattern = new ColorValues();

                        NewPattern.AccentHighColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentHighColor, newclr, (int)FixHue.AccentHighColor);
                        NewPattern.AccentLowColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentLowColor, newclr, (int)FixHue.AccentLowColor);
                        NewPattern.AccentMouseOverHighColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentMouseOverHighColor, newclr, (int)FixHue.AccentMouseOverHighColor);
                        NewPattern.AccentMouseOverLowColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentMouseOverLowColor, newclr, (int)FixHue.AccentMouseOverLowColor);
                        NewPattern.AccentPressedColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentPressedColor, newclr, (int)FixHue.AccentPressedColor);
                        NewPattern.AccentFocusedColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentFocusedColor, newclr, (int)FixHue.AccentFocusedColor);
                        NewPattern.AccentSelectedColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentSelectedColor, newclr, (int)FixHue.AccentSelectedColor);
                        NewPattern.AccentBasicHighColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentBasicHighColor, newclr, (int)FixHue.AccentBasicHighColor);
                        NewPattern.AccentBasicLowColor = ColorEdit.ChangeHue(CrystalPalette.Palette.AccentBasicLowColor, newclr, (int)FixHue.AccentBasicLowColor);


                        return NewPattern;
                    }
                }
            }

            #endregion
        }

        #endregion

        public static MColor ChangeHue(MColor oldclr, MColor newclr, int val)
        {
            double oldhue = 0;
            double oldsaturation = 0;
            double oldvalue = 0;

            double newhue = 0;
            double newsaturation = 0;
            double newvalue = 0;

            double resulthue = 0;
            double resultsaturation = 0;
            double resultvalue = 0;

            ColorToHSV(ToDrawingColor(oldclr), out oldhue, out oldsaturation, out oldvalue);
            ColorToHSV(ToDrawingColor(newclr), out newhue, out newsaturation, out newvalue);

            resulthue = newhue;
            resultsaturation = oldsaturation;
            resultvalue = oldvalue;

            resulthue += val;

            if (val < 0)
            {
                resulthue += 360;
            }
            else if (val > 360)
            {
                resulthue -= 360;
            }


            return ToMediaColor(ColorFromHSV(resulthue, resultsaturation, resultvalue));
        }

        public static MColor ToMediaColor(DColor clr)
        {
            return MColor.FromArgb(clr.A, clr.R, clr.G, clr.B);
        }

        public static DColor ToDrawingColor(MColor clr)
        {
            return DColor.FromArgb(clr.A, clr.R, clr.G, clr.B);
        }

        public static void ColorToHSV(DColor color, out double hue, out double saturation, out double value)

        {

            int max = Math.Max(color.R, Math.Max(color.G, color.B));

            int min = Math.Min(color.R, Math.Min(color.G, color.B));



            hue = color.GetHue();

            saturation = (max == 0) ? 0 : 1d - (1d * min / max);

            value = max / 255d;

        }



        public static DColor ColorFromHSV(double hue, double saturation, double value)

        {

            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;

            double f = hue / 60 - Math.Floor(hue / 60);



            value = value * 255;

            int v = Convert.ToInt32(value);

            int p = Convert.ToInt32(value * (1 - saturation));

            int q = Convert.ToInt32(value * (1 - f * saturation));

            int t = Convert.ToInt32(value * (1 - (1 - f) * saturation));



            if (hi == 0) return DColor.FromArgb(255, v, t, p);

            else if (hi == 1) return DColor.FromArgb(255, q, v, p);

            else if (hi == 2) return DColor.FromArgb(255, p, v, t);

            else if (hi == 3) return DColor.FromArgb(255, p, q, v);

            else if (hi == 4) return DColor.FromArgb(255, t, p, v);

            else return DColor.FromArgb(255, v, p, q);

        }

        #region [ SolidColorBrush ]

        public static SolidColorBrush String2SolidColorBrush(string colorcode)
        {
            return new BrushConverter().ConvertFromString(colorcode) as SolidColorBrush;
        }

        public static string SolidColorBrush2String(SolidColorBrush colorcode)
        {
            return colorcode.ToString();
        }



        #endregion
    }
}
