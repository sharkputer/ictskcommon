using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Newtonsoft.Json;

namespace IctSkCommon.Camera
{
    public class ZoneInfo
    {
        #region [ Field ]
        [JsonIgnore]
        public int Idx { set; get; }

        [JsonIgnore]
        public int CamIdx { set; get; }

        [JsonProperty("zone_name")]
        public String ZoneName { set; get; }

        [JsonProperty("zone_points")]
        public List<Point> Points = new List<Point>();

        [JsonProperty("screen_width")]
        public int ScreenWidth { set; get; }

        [JsonProperty("screen_height")]
        public int ScreenHeight { set; get; }
        #endregion [ Field ]
        
        [JsonIgnore]
        public List<EventRuleInfo> RuleInfos = new List<EventRuleInfo>();

        public ZoneInfo()
        {

        }
    }
}
