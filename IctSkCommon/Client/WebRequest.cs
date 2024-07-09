using IctSkCommon.Utils;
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

            public bool IsSuccess { get; set; } = false;
            public string Response = null;
            public Exception Ex = null;
        }

        public static class ContentTypes
        {
            public static string Multipart(string strBoundary) { return $"multipart/form-data; boundary={strBoundary}"; }
            public static readonly string JSON = "application/json";
            public static readonly string JPEG = "image/jpeg";
        }

        #region [ Multipart ]

        #region [ Form ]

        public class FormBase
        {
            public string HeaderTemplate { get; set; } = "";
        }

        public class FormFile : FormBase
        {
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public Stream FileStream { get; set; }
            public string ContentType { get; set; }

            public FormFile()
            {
                HeaderTemplate = "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\nContent-Type: {2}\r\n\r\n";
            }
        }

        public class FormText : FormBase
        {
            public string Text { get; set; }

            public FormText()
            {
                HeaderTemplate = "Content-Disposition: form-data; name=\"{0}\"\r\n\r\n{1}";
            }
        }

        #endregion

        public class RequestMultipart
        {
            #region [ Prop ]

            static readonly string strBoundary = "----WebKitFormBoundary6uKmNH0dJrOSIhra";


            public string URL { get; set; }

            Dictionary<string, FormBase> FormParam { get; set; } = new Dictionary<string, FormBase>();

            #endregion

            #region [ Func ]

            public void AddParam(string key, FormText value)
            {
                FormParam.Add(key, value);
            }

            public void AddParam(string key, FormFile value)
            {
                FormParam.Add(key, value);
            }

            static byte[] GetBoundaryBytes()
            {
                return Encoding.ASCII.GetBytes($"\r\n--{strBoundary}\r\n");
            }

            static byte[] GetTailBytes()
            {
                return Encoding.ASCII.GetBytes($"\r\n--{strBoundary}--\r\n");
            }

            public ResponseData Send()
            {
                ResponseData ResData = new ResponseData();

                try
                {
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
                    request.ContentType = ContentTypes.Multipart(strBoundary);
                    request.Method = "POST";
                    request.KeepAlive = true;
                    request.Credentials = System.Net.CredentialCache.DefaultCredentials;

                    byte[] boundarybytes = GetBoundaryBytes();

                    if (FormParam.Count > 0)
                    {
                        using (Stream requestStream = request.GetRequestStream())
                        {
                            foreach (var pair in FormParam)
                            {
                                requestStream.Write(boundarybytes, 0, boundarybytes.Length);

                                if (pair.Value.GetType() == typeof(FormFile))
                                {
                                    FormFile file = pair.Value as FormFile;
                                    string header = string.Format(file.HeaderTemplate,
                                        pair.Key,
                                        file.FileName,
                                        file.ContentType);
                                    byte[] bytes = Encoding.UTF8.GetBytes(header);
                                    requestStream.Write(bytes, 0, bytes.Length);

                                    byte[] buffer = new byte[32768];
                                    int bytesRead;
                                    if (file.FileStream == null)
                                    {
                                        using (FileStream fileStream = File.OpenRead(file.FilePath))
                                        {
                                            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                                                requestStream.Write(buffer, 0, bytesRead);
                                            fileStream.Close();
                                        }
                                    }
                                    else
                                    {
                                        while ((bytesRead = file.FileStream.Read(buffer, 0, buffer.Length)) != 0)
                                            requestStream.Write(buffer, 0, bytesRead);
                                    }
                                }
                                else if (pair.Value.GetType() == typeof(FormText))
                                {
                                    FormText text = pair.Value as FormText;
                                    string header = string.Format(text.HeaderTemplate,
                                        pair.Key,
                                        text.Text);
                                    byte[] bytes = Encoding.UTF8.GetBytes(header);
                                    requestStream.Write(bytes, 0, bytes.Length);
                                }
                            }

                            byte[] trailer = GetTailBytes();
                            requestStream.Write(trailer, 0, trailer.Length);
                            requestStream.Close();
                        }
                    }

                    using (WebResponse response = request.GetResponse())
                    {
                        using (Stream responseStream = response.GetResponseStream())
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            ResData.IsSuccess = true;
                            ResData.Response = reader.ReadToEnd();
                        }
                    }
                }
                catch(Exception ex)
                {
                    LogFile.WriteLog($"RequestMultipart Send Error\n(Message)\n{ex.Message}\n(Stack Trace)\n{ex.StackTrace}");
                }

                


                return ResData;
            }

            #endregion

            public RequestMultipart(string url)
            {
                URL = url;
            }
        }

        #endregion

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
                    ret.IsSuccess = true;
                    ret.Response = reader.ReadToEnd();
                }

            }
            catch(Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }

        public static ResponseData RequestPost(string url, string msg, int timeoutms = 3000)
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
                    writer.Write(msg == null ? "" : msg);
                    writer.Flush();
                }

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    ret.IsSuccess = true;
                    ret.Response = reader.ReadToEnd();
                }

            }
            catch (Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }

        public static ResponseData RequestPost(string url, MultipartFormBuilder multipart, int timeoutms = 3000)
        {
            ResponseData ret = new ResponseData();

            try
            {
                WebRequest request = WebRequest.Create(url);
                request.Timeout = timeoutms;
                request.Method = "POST";
                request.ContentType = multipart.ContentType;

                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                using (MemoryStream stream = multipart.GetStream()) 
                {
                    writer.Write(stream.ToArray());
                    writer.Flush();
                }

                using (WebResponse response = request.GetResponse())
                using (Stream dataStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    ret.IsSuccess = true;
                    ret.Response = reader.ReadToEnd();
                }

            }
            catch (Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }
    }
}
