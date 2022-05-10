using HttpMultipartParser;
using IctSkCommon.Client;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static IctSkCommon.Client.WebClientRequest;
using static IctSkCommon.LED.PCLED;

namespace IctSkCommon.LED
{
    public static class IctSKLEDDisplay
    {
        public static ResponseData Send(string url, JObject json, int timeoutms = 3000)
        {
            ResponseData ret = new ResponseData();

            try
            {
                ret = RequestPost(url, json);

                if (ret.IsSuccess)
                {
                    JObject RetJson = JObject.Parse(ret.Response);

                    if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
                        ret.IsSuccess = true;
                    else
                        ret.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }

        public static ResponseData SendBasicPicture(string url, List<PCLED.SignInfo> signs, int timeoutms = 3000)
        {
            ResponseData ret = new ResponseData();

            try
            {
                JObject Json = new JObject();

                Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModBasicPicture).ToString();
                Json[RequestInfo.ToLEDDisplay.JsonKey.SignCount] = signs.Count.ToString();

                for (int i = 0; i < signs.Count; i++)
                {
                    JObject signjson = new JObject();
                    signjson[RequestInfo.ToLEDDisplay.JsonKey.SignFileName] = signs[i].SignFile.Name;
                    signjson[RequestInfo.ToLEDDisplay.JsonKey.SignFileBase64] = Convert.ToBase64String(File.ReadAllBytes(signs[i].SignFile.FullName));
                    signjson[RequestInfo.ToLEDDisplay.JsonKey.SignSerialize] = signs[i].SerializeJson().ToString();

                    Json[RequestInfo.ToLEDDisplay.JsonKey.SignIndex(i)] = signjson.ToString();
                }


                ret = RequestPost(url, Json);

                if (ret.IsSuccess)
                {
                    JObject RetJson = JObject.Parse(ret.Response);

                    if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
                        ret.IsSuccess = true;
                    else
                        ret.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }

        public static ResponseData SendStopSignalPicture(string url, List<PCLED.SignInfo> signs, int timeoutms = 3000)
        {
            ResponseData ret = new ResponseData();

            try
            {
                JObject Json = new JObject();

                Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModStopSignalPicture).ToString();
                Json[RequestInfo.ToLEDDisplay.JsonKey.SignCount] = signs.Count.ToString();

                for (int i = 0; i < signs.Count; i++)
                {
                    JObject signjson = new JObject();
                    signjson[RequestInfo.ToLEDDisplay.JsonKey.SignFileName] = signs[i].SignFile.Name;
                    signjson[RequestInfo.ToLEDDisplay.JsonKey.SignFileBase64] = Convert.ToBase64String(File.ReadAllBytes(signs[i].SignFile.FullName));
                    signjson[RequestInfo.ToLEDDisplay.JsonKey.SignSerialize] = signs[i].SerializeJson().ToString();

                    Json[RequestInfo.ToLEDDisplay.JsonKey.SignIndex(i)] = signjson.ToString();
                }


                ret = RequestPost(url, Json);

                if (ret.IsSuccess)
                {
                    JObject RetJson = JObject.Parse(ret.Response);

                    if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
                        ret.IsSuccess = true;
                    else
                        ret.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }

        public static ResponseData SendEventSign(string url, JObject eventsigninfo, int timeoutms = 3000)
        {
            ResponseData ret = new ResponseData();

            try
            {
                //JObject Json = eventsigninfo;

                //Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModStopLineEventSign).ToString();

                ret = RequestPost(url, eventsigninfo);

                if (ret.IsSuccess)
                {
                    JObject RetJson = JObject.Parse(ret.Response);

                    if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
                        ret.IsSuccess = true;
                    else
                        ret.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                ret.IsSuccess = false;
                ret.Ex = ex;
            }

            return ret;
        }

        //public static ResponseData SendDFSEventSign(string url, JObject eventsigninfo, int timeoutms = 3000)
        //{
        //    ResponseData ret = new ResponseData();

        //    try
        //    {
        //        JObject Json = eventsigninfo;

        //        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModDFSEventSign).ToString();

        //        ret = RequestPost(url, Json);

        //        if (ret.IsSuccess)
        //        {
        //            JObject RetJson = JObject.Parse(ret.Response);

        //            if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
        //                ret.IsSuccess = true;
        //            else
        //                ret.IsSuccess = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ret.IsSuccess = false;
        //        ret.Ex = ex;
        //    }

        //    return ret;
        //}

        //public static ResponseData SendDFSWarningEventSign(string url, JObject eventsigninfo, int timeoutms = 3000)
        //{
        //    ResponseData ret = new ResponseData();

        //    try
        //    {
        //        JObject Json = eventsigninfo;

        //        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModDFSWarningEventSign).ToString();

        //        ret = RequestPost(url, Json);

        //        if (ret.IsSuccess)
        //        {
        //            JObject RetJson = JObject.Parse(ret.Response);

        //            if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
        //                ret.IsSuccess = true;
        //            else
        //                ret.IsSuccess = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ret.IsSuccess = false;
        //        ret.Ex = ex;
        //    }

        //    return ret;
        //}

        //public static ResponseData SendIliigalParkingEventSign(string url, JObject eventsigninfo, int timeoutms = 3000)
        //{
        //    ResponseData ret = new ResponseData();

        //    try
        //    {
        //        JObject Json = eventsigninfo;

        //        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModIlligalParkingEventSign).ToString();

        //        ret = RequestPost(url, Json);

        //        if (ret.IsSuccess)
        //        {
        //            JObject RetJson = JObject.Parse(ret.Response);

        //            if (RetJson[ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() == ((int)ResponseInfo.FromLEDDisplay.Code.Success).ToString())
        //                ret.IsSuccess = true;
        //            else
        //                ret.IsSuccess = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ret.IsSuccess = false;
        //        ret.Ex = ex;
        //    }

        //    return ret;
        //}
    }
}
