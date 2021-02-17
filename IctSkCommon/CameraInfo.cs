using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon
{
    public enum CameraMaker
    {
        SEOKYUNG,
        TRUEN,
        TECHWIN,
        LIVESECU,
        FS,
    };

    public class CameraInfo
    {
        public string IP { get; set; }
        public int Port { get; set; }
        public string UserID { get; set; }
        public string UserPwd { get; set; }
        public CameraMaker Maker { get; set; }
        public string ModelName { get; set; }
        public string Name { get; set; }
        public int ProxyIdx { get; set; }
        public int GroupIdx { get; set; }
        public string Desc { get; set; }

        public CameraInfo(string ip, int port, string user_id, string user_pwd, CameraMaker maker, string name, int group_idx, int proxy_idx = 0, string model = "", string desc = "")
        {
            this.IP = ip;
            this.Port = port;
            this.UserID = user_id;
            this.UserPwd = user_pwd;
            this.Maker = maker;
            this.ModelName = model;
            this.Name = name;
            this.ProxyIdx = proxy_idx;
            this.GroupIdx = group_idx;
            this.Desc = desc;
        }

        public virtual void Connect() { }
        public virtual void Disconnect() { }
    }
}
