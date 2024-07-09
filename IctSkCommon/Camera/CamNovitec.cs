using IctSkCommon.Utils;
using IctSkCommon.Utils.ThreadSafe;
using novitec.CameraAPI.CLR;
using novitec.CameraAPI.CLR.GenICam;
using OpenCvSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace IctSkCommon.Camera
{
    public class CamNovitec : CameraBase
    {
        public CamNovitec() : base()
        {
            Maker = CameraMaker.Novitec;
        }
        public override string GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            if (sType == VideoStreamType.MainStream)
            {
                return $"rtsp://{IP}:{Port}/stream1";
            }
            if (sType == VideoStreamType.SubStream)
            {
                return $"rtsp://{IP}:{Port}/stream2";
            }

            return "";
        }

        public override void GetSnapshot(string filepath)
        {
            
        }

        public override string GetSnapshotUrl()
        {
            return "";
        }

        public override void Start()
        {
            
        }

        public override void Stop()
        {
            
        }

        #region [ SDK ]

        Handle DevHandle = new Handle();
        DeviceManager DevManager = null;
        novitec.CameraAPI.CLR.Camera Cam = null;
        CameraInterface CamIF = null;
        public List<System.Windows.Controls.Image> ShowImages = new List<System.Windows.Controls.Image>();
        IEnumeration LineSelector = null;
        IEnumeration LineSource = null;
        IEnumeration FilterSwitcher = null;
        IBoolean LineInverter = null;
        IEnumeration ExposureAuto = null;
        bool IsCurrentGray = false;

        //public delegate void ReceivedImageHandler(byte[] image);
        //public event ReceivedImageHandler ReceivedImage;

        public void InitSDK()
        {
            Error err;

            DevManager = new DeviceManager();
            err = DevManager.Update();
            CheckError(err);

            err = DevManager.GetCameraHandleByIPAddress(IP, DevHandle);
            CheckError(err); 

            Cam = new novitec.CameraAPI.CLR.Camera();
            err = Cam.Connect(DevHandle);
            CheckError(err);

            CamIF = new CameraInterface(Cam);
            CamIF.GetFeature<ICommand>("CheckExternaLensConnect").Execute();
            CamIF.GetFeature<IEnumeration>("ExternalLensSelector").SetIntValue(1);

            LineSelector = CamIF.GetFeature<IEnumeration>("LineSelector");
            LineSource = CamIF.GetFeature<IEnumeration>("LineSource");
            LineInverter = CamIF.GetFeature<IBoolean>("LineInverter");
            FilterSwitcher = CamIF.GetFeature<IEnumeration>("FilterSwitcher");
            ExposureAuto = CamIF.GetFeature<IEnumeration>("ExposureAuto");
            ExposureAuto.SetSymbolicValue("Continuous");
        }

        public void DeinitSDK()
        {
            if (isRun)
                StopReceiveImage();

            if (CamIF != null)
            {
                CamIF.Close();
                CamIF.Dispose();
            }

            if (Cam != null)
            {
                Cam.Disconnect();
                Cam.Dispose();
            }
        }

        #region [ Receive Image ]

        bool isRun = false;
        Thread RecvThread = null;
        public void StartReceiveImage(bool IsImgProc)
        {
            Cam.Start();

            isRun = true;

            RecvThread = new Thread(DoRecv);
            RecvThread.IsBackground = true;
            RecvThread.Start();

            IsUseProcessImage = IsImgProc;

            if(IsUseProcessImage)
            {
                InitImgProc();
            }
            //StartImageProc();
        }

        public void StopReceiveImage()
        {
            isRun = false;

            if (RecvThread != null)
            {
                RecvThread.Join();
            }

            RecvThread = null;
            Cam.Stop();
            //StopImageProc();

            if(IsUseProcessImage)
            {
                DeinitImgProc();
            }
        }
        #region [ pointor - img proc ]
        BackgroundSubtractorMOG2 mog2 = null;

        public void InitImgProc()
        {
            mog2 = BackgroundSubtractorMOG2.Create();
        }

        public void DeinitImgProc()
        {
            mog2.Dispose();
            mog2 = null;
        }

        public bool ImgProc(byte [] imgData)
        {
            if (mog2 == null)
                return false;

            using (Mat inImg = Mat.FromImageData(imgData))
            using (Mat grayImg = new Mat()) 
            using (Mat resizeImg = new Mat())
            using (Mat fgMaskImg = new Mat())
            {
                // resize
                System.Drawing.SizeF ResizeSize = new System.Drawing.SizeF(640, 480);
                Cv2.Resize(inImg, resizeImg, new OpenCvSharp.Size(ResizeSize.Width, ResizeSize.Height));
                Cv2.ImShow("resize", resizeImg);

                // gray scale
                Cv2.CvtColor(resizeImg, grayImg, ColorConversionCodes.RGB2GRAY);
                Cv2.ImShow("gray", grayImg);

                // mog2
                mog2.Apply(grayImg, fgMaskImg);

                Cv2.ImShow("result", fgMaskImg);
                

                Cv2.WaitKey(1);
            }

            return false;
        }
        #endregion
        private void DoRecv()
        {
            ImageConverter imgConv = new ImageConverter();

            novitec.CameraAPI.CLR.Image image = new novitec.CameraAPI.CLR.Image();

            while (true)
            {
                Stopwatch sw = new Stopwatch();
                int lastbyteslength = 0;

                try
                {
                    //LogFile.WriteLog("Test0");
                    if (!isRun)
                        break;
                    //DateTime dt = DateTime.Now;
                    //novitec.CameraAPI.CLR.Image rgbImage = new novitec.CameraAPI.CLR.Image();
                    sw.Start();
                    Error err = Cam.GetImage(image); // Get image from frame buffer.

                    if (err.GetType() != ErrorType.NVT_OK)
                    {
                        //Console.WriteLine($"Error - {err.GetDescription()}");
                        //LogFile.WriteLog($"Test0-1 index: {err.GetType()}, Desc : {err.GetDescription()}");
                        sw = null;
                        lastbyteslength = 0;
                        continue;
                    }

                    byte[] imageData;

                    //LogFile.WriteLog("Test1");

                    try
                    {

                        imageData = image.GetData();
                    }
                    catch (Exception ex)
                    {
                        sw = null;
                        lastbyteslength = 0;
                        continue;
                    }
                    sw.Stop();
                    lastbyteslength = imageData.Length;
                    //if(IsUseProcessImage)
                    //{
                    //    ImgProc(imageData);
                    //}

                    //imageData = GetDiffImage(imageData);

                    //if (imageData == null)
                    //    continue;

                    //LogFile.WriteLog("Test2");

                    CheckAndPutImage(imageData);

                    if (ShowImages.Count > 0)
                    {
                        using (OpenCvSharp.Mat orgImg = OpenCvSharp.Mat.FromImageData(imageData))
                        {
                            if (IsCurrentGray)
                                OpenCvSharp.Cv2.CvtColor(orgImg, orgImg, OpenCvSharp.ColorConversionCodes.BGR2GRAY);

                            BitmapImage data = LoadImage(orgImg.ToBytes());
                            ShowImages[0].Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() =>
                            {
                                foreach (var ShowImage in ShowImages)
                                {
                                    ShowImage.Source = data;
                                }
                            }));
                        }

                    }

                    //ShowImage.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() =>
                    //{
                    //    ShowImage.Source = LoadImage(imageData);
                    //}));

                    //if (ReceivedImage != null)
                    //{
                    //    ReceivedImage(imageData);
                    //}

                    //Console.WriteLine($"time : {(DateTime.Now - dt).TotalSeconds}");


                    //Task.Delay(TimeSpan.FromMilliseconds(200));
                    //Thread.Sleep(2000);
                }
                catch(Exception ex)
                {
                    sw = null;
                    LogFile.WriteLog($"Error DoRecv\n(Msg)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                }
                finally
                {
                    //Task.Delay(TimeSpan.FromMilliseconds(100));

                    if (sw != null)
                    {
                        //LogFile.WriteLog($"Image Load Success in {sw.Elapsed.TotalSeconds}sec, image size is {lastbyteslength} bytes");
                    }
                    else
                    {
                        //LogFile.WriteLog($"Camera Image Load Failed");
                    }
  
                    Thread.Sleep(50);
                }
                
            }


            image.Dispose();
        }

        public static BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;
            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        #region [ Image Process Func ]

        DateTime LastPutImage_T = DateTime.Now;
        TimeSpan PutImage_Interval = TimeSpan.FromMilliseconds(50);
        public bool IsUseProcessImage = false;
        //public ConcurrentQueue<byte[]> ProcessImage_Q = new ConcurrentQueue<byte[]>();
        public ConcurrentList<byte[]> ProcessImage_L = new ConcurrentList<byte[]>();

        //bool ContinueImageProc = false;
        //private void StartImageProc()
        //{
        //    LastPutImage_T = DateTime.Now;
        //    ContinueImageProc = true;
        //    Task.Run(() => DoImageProc());
        //}

        //private void StopImageProc()
        //{
        //    ContinueImageProc = false;
        //}

        private void CheckAndPutImage(byte[] image)
        {
            if (!IsUseProcessImage)
                return;

            TimeSpan dt_sub = DateTime.Now - LastPutImage_T;

            if (dt_sub >= PutImage_Interval)
            {
                //LogFile.WriteLog("Test3");
                ProcessImage_L.Add(image);
                LastPutImage_T = DateTime.Now;
            }
        }

        //private void DoImageProc()
        //{
        //    while (ContinueImageProc)
        //    {
        //        try
        //        {
        //            if (ProcessImage_Q.Count > 0)
        //            {
        //                byte[] imageData = null;
        //                bool ret = ProcessImage_Q.TryDequeue(out imageData);

        //                if(!ret)
        //                {
        //                    Task.Delay(TimeSpan.FromMilliseconds(300));

        //                    continue;
        //                }

        //                if (ReceivedDiffEvent != null)
        //                {
        //                    RectangleF? rect = GetDiffRectRatio(imageData);

        //                    if (rect != null)
        //                    {
        //                        ReceivedDiffEvent(imageData, rect.Value);
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                Task.Delay(TimeSpan.FromMilliseconds(300));
        //            }
        //        }
        //        catch(Exception ex)
        //        {
        //            continue;
        //        }
        //    }
        //}

        //Mat data_a = null, data_b = null, data_c = null;
        //private RectangleF? GetDiffRectRatio(byte[] data)
        //{
        //    RectangleF? rectratio = null;
        //    System.Drawing.SizeF ResizeSize = new System.Drawing.SizeF(640, 480);

        //    Mat input_data = Mat.FromImageData(data);
        //    Cv2.Resize(input_data, input_data, new OpenCvSharp.Size(ResizeSize.Width, ResizeSize.Height));

        //    if (data_a == null)
        //    {
        //        data_a = input_data;
        //        return null;
        //    }
        //    else if (data_b == null)
        //    {
        //        data_b = input_data;
        //        return null;
        //    }

        //    data_c = input_data;

        //    Mat draw = new Mat();
        //    data_c.CopyTo(draw);

        //    Mat data_a_gray = new Mat();
        //    Mat data_b_gray = new Mat();
        //    Mat data_c_gray = new Mat();

        //    Cv2.CvtColor(data_a, data_a_gray, ColorConversionCodes.RGB2GRAY);
        //    Cv2.CvtColor(data_b, data_b_gray, ColorConversionCodes.RGB2GRAY);
        //    Cv2.CvtColor(data_c, data_c_gray, ColorConversionCodes.RGB2GRAY);

        //    Mat diff1 = new Mat();
        //    Mat diff2 = new Mat();
        //    Cv2.Absdiff(data_a_gray, data_b_gray, diff1);
        //    Cv2.Absdiff(data_b_gray, data_c_gray, diff2);

        //    int thresh = 25, max_diff = 5;
        //    Mat diff1_t = new Mat();
        //    Mat diff2_t = new Mat();
        //    Cv2.Threshold(diff1, diff1_t, thresh, 255, ThresholdTypes.Binary);
        //    Cv2.Threshold(diff2, diff2_t, thresh, 255, ThresholdTypes.Binary);

        //    Mat diff = new Mat();
        //    Cv2.BitwiseAnd(diff1_t, diff2_t, diff);

        //    Mat k = Cv2.GetStructuringElement(MorphShapes.Cross, new OpenCvSharp.Size(3, 3));
        //    Cv2.MorphologyEx(diff, diff, MorphTypes.Open, k);

        //    int diff_cnt = Cv2.CountNonZero(diff);



        //    if (diff_cnt > max_diff)
        //    {
        //        float min_x = diff.Cols, max_x = 0, min_y = diff.Rows, max_y = 0;


        //        for (int i = 0; i < diff.Rows; i++)
        //        {
        //            for (int j = 0; j < diff.Cols; j++)
        //            {
        //                var pt = diff.At<Vec3b>(i, j);
        //                if (!(pt.Item0 == 0) || !(pt.Item1 == 0) || !(pt.Item2 == 0))
        //                {
        //                    if (min_x > j)
        //                        min_x = j;
        //                    if (max_x < j)
        //                        max_x = j;
        //                    if (min_y > i)
        //                        min_y = i;
        //                    if (max_y < i)
        //                        max_y = i;
        //                }
        //            }
        //        }

        //        //Cv2.Rectangle(draw, new OpenCvSharp.Point(min_x, min_y), new OpenCvSharp.Point(max_x, max_y), new Scalar(0, 255, 0), 2);

        //        float x_ratio = min_x / ResizeSize.Width;
        //        float y_ratio = min_y / ResizeSize.Height;
        //        float width_ratio = (max_x - min_x) / ResizeSize.Width;
        //        float height_ratio = (max_y - min_y) / ResizeSize.Height;

        //        rectratio = new RectangleF(x_ratio, y_ratio, width_ratio, height_ratio);
        //    }


        //    //Cv2.CvtColor(diff, diff, ColorConversionCodes.GRAY2RGB);
        //    //Cv2.HConcat(new Mat[] { draw, diff }, draw);

        //    data_b.CopyTo(data_a);
        //    data_c.CopyTo(data_b);

        //    input_data.Dispose();
        //    data_c_gray.Dispose();
        //    diff1.Dispose();
        //    diff2.Dispose();
        //    diff1_t.Dispose();
        //    diff2_t.Dispose();
        //    k.Dispose();

        //    return rectratio;
        //}


        #endregion



        #endregion

        private void CheckError(Error err)
        {
            if (err.GetType() != ErrorType.NVT_OK)
            {
                throw new Exception(err.GetDescription());
            }
        }

        public void SetControl(PTZCommand cmd, int val)
        {
            switch (cmd)
            {
                case PTZCommand.PTZ_Zoom:
                    {
                        IInteger ret = CamIF.GetFeature<IInteger>("ExternalZoomPosition");
                        ret.SetValue(val);

                        break;
                    }

                case PTZCommand.PTZ_Focus:
                    {
                        IInteger ret = CamIF.GetFeature<IInteger>("ExternalFocusPosition");
                        ret.SetValue(val);

                        break;
                    }

                case PTZCommand.PTZ_Iris:
                    {
                        IInteger ret = CamIF.GetFeature<IInteger>("ExternalIrisPosition");
                        ret.SetValue(val);

                        break;
                    }
            }
        }

        public object GetControl(PTZCommand cmd, string val)
        {
            switch(cmd)
            {
                case PTZCommand.PTZ_Zoom:
                    {
                        IInteger ret = CamIF.GetFeature<IInteger>("ExternalZoomPosition");

                        if (val == "MAX")
                            return (int)ret.GetMax();
                        else if (val == "MIN")
                            return (int)ret.GetMin();
                        else if (val == "VALUE")
                            return (int)ret.GetValue();

                        break;
                    }

                case PTZCommand.PTZ_Focus:
                    {
                        IInteger ret = CamIF.GetFeature<IInteger>("ExternalFocusPosition");

                        if (val == "MAX")
                            return (int)ret.GetMax();
                        else if (val == "MIN")
                            return (int)ret.GetMin();
                        else if (val == "VALUE")
                            return (int)ret.GetValue();

                        break;
                    }

                case PTZCommand.PTZ_Iris:
                    {
                        IInteger ret = CamIF.GetFeature<IInteger>("ExternalIrisPosition");

                        if (val == "MAX")
                            return (int)ret.GetMax();
                        else if (val == "MIN")
                            return (int)ret.GetMin();
                        else if (val == "VALUE")
                            return (int)ret.GetValue();

                        break;
                    }
            }

            return null;
        }

        public void SetLight(bool IsOn)
        {
            IsCurrentGray = IsOn;

            if (IsOn)
            {
                FilterSwitcher.SetSymbolicValue("BareGlass");
                LineSelector.SetSymbolicValue("Line2");
                LineSource.SetSymbolicValue("ExposureActive");
                LineInverter.SetValue(false);                
            }
            else
            {
                FilterSwitcher.SetSymbolicValue("IRCutFilter");
                LineSelector.SetSymbolicValue("Line2");
                LineSource.SetSymbolicValue("Off");
            }
        }

        #endregion
    }
}
