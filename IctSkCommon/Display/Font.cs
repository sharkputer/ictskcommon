using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using static IctSkCommon.Display.Font;

namespace IctSkCommon.Display
{
    public class Font
    {
        // 시스템에 설치된 폰트 이름 집합
        ObservableCollection<string> _InstalledFonts = null;
        public ObservableCollection<string> InstalledFonts
        {
            get
            {
                if (_InstalledFonts == null)
                {
                    var cond = System.Windows.Markup.XmlLanguage.GetLanguage(System.Globalization.CultureInfo.CurrentUICulture.Name);

                    List<string> FontList = new List<string>();
                    foreach (System.Windows.Media.FontFamily font in Fonts.SystemFontFamilies)
                    {
                        if (font.FamilyNames.ContainsKey(cond))
                            FontList.Add(font.FamilyNames[cond]);
                        else
                            FontList.Add(font.ToString());
                    }

                    _InstalledFonts = new ObservableCollection<string>();

                    FontList.Sort();
                    FontList.ForEach(x => _InstalledFonts.Add(x));
                }

                return _InstalledFonts;
            }
        }

        //public class FontWeightInfo
        //{
        //    public string DisplayName
        //    {
        //        get;
        //        set;
        //    }
        //    public FontWeight Weight
        //    {
        //        get;
        //        set;
        //    }

        //    public FontWeightInfo(string displayname, FontWeight weight)
        //    {
        //        DisplayName = displayname;
        //        Weight = weight;
        //    }
        //}

        ObservableCollection<string> _FontWeightCollection = null;
        public ObservableCollection<string> FontWeightCollection
        {
            get
            {
                if (_FontWeightCollection == null)
                {
                    _FontWeightCollection = new ObservableCollection<string>();

                    _FontWeightCollection.Add("얇은");
                    _FontWeightCollection.Add("보통");
                    _FontWeightCollection.Add("굵게");
                    _FontWeightCollection.Add("아주 굵게");
                }

                return _FontWeightCollection;
            }
        }

        public static FontWeight GetFontWeightFromWeightName(string weightname)
        {
            FontWeight weight = FontWeights.Normal;

            switch(weightname)
            {
                case "얇은":
                    {
                        weight = FontWeights.Thin;
                        break;
                    }
                case "보통":
                    {
                        weight = FontWeights.Normal;
                        break;
                    }
                case "굵게":
                    {
                        weight = FontWeights.Bold;
                        break;
                    }
                case "아주 굵게":
                    {
                        weight = FontWeights.UltraBlack;
                        break;
                    }
                default:
                    {
                        weight = FontWeights.Normal;
                        break;
                    }
            }

            return weight;
        }
    }

    #region [ Conv ]

    public class FontWeightName2FontWeight : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return GetFontWeightFromWeightName((string)value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }



    #endregion
}
