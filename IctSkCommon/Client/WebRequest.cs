using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon.Client
{
    public static class WebClientRequest
    {
        public class ResponseData
        {
            public enum DataState
            {
                Success,
                Fail,
            }

            public DataState State = DataState.Fail;
            public string Response = null;
            public Exception Ex = null;
        }

        public static ResponseData RequestPost(string url, JObject json, int timeoutms = 3000)
        {
            ResponseData ret = new ResponseData();

            try
            {
                WebRequest request = WebRequest.Create(url);
                request.Timeout = timeoutms;
                request.Method = "POST";
                request.ContentType = "application/json";

                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(json == null ? "" : json.ToString());
                    writer.Flush();
                }

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    ret.State = ResponseData.DataState.Success;
                    ret.Response = reader.ReadToEnd();
                }

            }
            catch(Exception ex)
            {
                ret.State = ResponseData.DataState.Fail;
                ret.Ex = ex;
            }

            return ret;
        }
    }
}
