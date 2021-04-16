using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IctSkCommon.Camera
{
    public enum RuleType
    {
        People_Count,
        Intrusion_Detection,    
        MotorBike_Detection,
    };

    public class EventRuleInfo
    {
        #region [ Field ]
        [JsonIgnore]
        public int Idx { set; get; }

        [JsonIgnore]
        public int CamIdx { set; get; }

        [JsonIgnore]
        public int ZoneIdx { set; get; }

        [JsonProperty("rule_name")]
        public String RuleName { set; get; }

        [JsonProperty("rule_type")]
        public RuleType RuleType { set; get; }

        [JsonProperty("screen_width")]
        public int ScreenWidth { set; get; }

        [JsonProperty("screen_height")]
        public int ScreenHeight { set; get; }

        [JsonProperty("rule_points")]
        public List<Point> Points = new List<Point>();
        
        #endregion [ Field ]

        public EventRuleInfo()
        {

        }
    }
}
