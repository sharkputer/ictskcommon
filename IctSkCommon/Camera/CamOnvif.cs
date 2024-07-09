using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IctSkCommon.Camera
{
    #region [ Onvif Util ]

    // thanks to
    // http://developer.pearson.com/blog/navigating-legacy-soap-api-authentication-wcf
    // I was able to eliminate using the crusty Microsoft.Web.Services3 assembly
    public class SecurityHeader : MessageHeader
    {
        private string Username { get; set; }
        private string Password { get; set; }

        public SecurityHeader(string username, string password)
        {
            Username = username;
            Password = password;
        }
        public override bool MustUnderstand => false;
        public override string Name => "Security";
        public override string Namespace => "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";
        protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
        {
            // Create the Nonce
            byte[] nonce = GenerateNonce();

            // Create the Created Date
            string created = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

            // Create the WSSE Security Header, starting with the Username Element
            writer.WriteStartElement("wsse", "UsernameToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
            writer.WriteXmlnsAttribute("wsu", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
            writer.WriteStartElement("wsse", "Username", null);
            writer.WriteString(Username);
            writer.WriteEndElement();

            // Add the Password Element
            writer.WriteStartElement("wsse", "Password", null);
            writer.WriteAttributeString("Type", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest");
            writer.WriteString(GeneratePasswordDigest(nonce, created, Password));
            writer.WriteEndElement();

            // Add the Nonce Element
            writer.WriteStartElement("wsse", "Nonce", null);
            writer.WriteAttributeString("EncodingType", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary");
            writer.WriteBase64(nonce, 0, nonce.Length);
            writer.WriteEndElement();

            // Lastly, add the Created Element
            writer.WriteStartElement("wsu", "Created", null);
            writer.WriteString(created);
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.Flush();
        }
        /// <summary>
        /// Generates a random Nonce for encryption purposes
        /// </summary>
        /// <returns>byte[]</returns>
        private byte[] GenerateNonce()
        {
            RNGCryptoServiceProvider rand = new RNGCryptoServiceProvider();
            byte[] buf = new byte[0x10];
            rand.GetBytes(buf);

            return buf;
        }

        /// <summary>
        /// Generates the PasswordDigest using a SHA1 Hash
        /// </summary>
        /// <param name="nonceBytes">byte[]</param>
        /// <param name="created">string</param>
        /// <param name="password">string</param>
        /// <returns>string</returns>
        private string GeneratePasswordDigest(byte[] nonceBytes, string created, string password)
        {
            // Convert the values to be hashed to bytes
            byte[] createdBytes = Encoding.UTF8.GetBytes(created);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] msgBytes = new byte[nonceBytes.Length + createdBytes.Length + passwordBytes.Length];

            // Combine the values into one byte array
            Array.Copy(nonceBytes, msgBytes, nonceBytes.Length);
            Array.Copy(createdBytes, 0, msgBytes, nonceBytes.Length, createdBytes.Length);
            Array.Copy(passwordBytes, 0, msgBytes, (nonceBytes.Length + createdBytes.Length), passwordBytes.Length);

            // Generate the hash
            SHA1CryptoServiceProvider sha1 = new SHA1CryptoServiceProvider();
            byte[] hashBytes = sha1.ComputeHash(msgBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }

    public class PasswordDigestMessageInspector : IClientMessageInspector
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public PasswordDigestMessageInspector(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

        #region IClientMessageInspector Members

        public void AfterReceiveReply(ref System.ServiceModel.Channels.Message reply, object correlationState)
        {
            //throw new NotImplementedException();
        }

        public object BeforeSendRequest(ref System.ServiceModel.Channels.Message request, System.ServiceModel.IClientChannel channel)
        {
            var securityHeader = new SecurityHeader(Username, Password);
            request.Headers.Add(securityHeader);

            // complete
            return Convert.DBNull;
        }

        #endregion
    }

    /// <summary>
    /// Custom Endpoint Behavior to provide a Client Client behavior
    /// </summary>
    public class PasswordDigestBehavior : IEndpointBehavior
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public PasswordDigestBehavior(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

        #region IEndpointBehavior Members

        public void AddBindingParameters(ServiceEndpoint endpoint, System.ServiceModel.Channels.BindingParameterCollection bindingParameters)
        {
            //throw new NotImplementedException();
        }

        public void ApplyClientBehavior(ServiceEndpoint endpoint, System.ServiceModel.Dispatcher.ClientRuntime clientRuntime)
        {
            clientRuntime.MessageInspectors.Add(new PasswordDigestMessageInspector(this.Username, this.Password));
        }

        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, System.ServiceModel.Dispatcher.EndpointDispatcher endpointDispatcher)
        {
            //throw new NotImplementedException();
        }

        public void Validate(ServiceEndpoint endpoint)
        {
            //throw new NotImplementedException();
        }

        #endregion
    }

    #endregion
    public class CamOnvif : CameraBase
    {
        #region [ Prop ]

        public int SubStreamWidth { get; set; } = 640;

        private Onvif_Media2.Media2Client mediaClient = null;
        private Onvif_PTZ.PTZClient ptzClient = null;
        private Onvif_Media2.MediaProfile[] mediaProfiles = null;
        private Onvif_Media2.MediaProfile MainStreamProfile = null;
        private Onvif_Media2.MediaProfile SubStreamProfile = null;

        #endregion

        public CamOnvif()
        {

        }  
        
        /// <summary>
        /// CamOnvif의 경우 객체 생성 후 IP, ID, PW를 입력하고 해당 함수를 반드시 실행시켜야 합니다.
        /// </summary>
        public void InitClient()
        {
            var httpBinding = new HttpTransportBindingElement
            {
                AuthenticationScheme = AuthenticationSchemes.Digest
            };

            var messageElement = new TextMessageEncodingBindingElement
            {
                MessageVersion = MessageVersion.CreateVersion(EnvelopeVersion.Soap12, AddressingVersion.None)
            };

            var bind = new CustomBinding(messageElement, httpBinding);

            string url = $"http://{IP}/onvif/device_service";

            mediaClient = new Onvif_Media2.Media2Client(bind, new EndpointAddress(url));
            ptzClient = new Onvif_PTZ.PTZClient(bind, new EndpointAddress(url));
            if (!string.IsNullOrWhiteSpace(UserID) && !string.IsNullOrWhiteSpace(UserPwd))
            {
                var behavior = new PasswordDigestBehavior(UserID, UserPwd);
                mediaClient.Endpoint.EndpointBehaviors.Add(behavior);
                ptzClient.Endpoint.EndpointBehaviors.Add(behavior);
            }

            mediaProfiles = mediaClient.GetProfiles(null, new string[] { "All" });

            mediaProfiles = mediaClient.GetProfiles(null, new string[] { "All" });

            int maxWidth = 0; // 가장 큰 너비를 추적
            int minWidth = int.MaxValue; // 가장 작은 너비를 추적
            Onvif_Media2.MediaProfile minProfile = null; // 가장 작은 너비를 가진 프로필

            foreach (var profile in mediaProfiles)
            {
                int width = profile.Configurations.VideoEncoder.Resolution.Width;

                // SubStreamProfile 설정
                if (SubStreamProfile == null && width == SubStreamWidth)
                {
                    SubStreamProfile = profile;
                }

                // MainStreamProfile 설정
                if (width > maxWidth)
                {
                    maxWidth = width;
                    MainStreamProfile = profile;
                }

                // 가장 작은 너비를 가진 프로필 찾기
                if (width < minWidth)
                {
                    minWidth = width;
                    minProfile = profile;
                }
            }

            // SubStreamProfile이 설정되지 않은 경우, 가장 작은 너비를 가진 프로필을 사용
            if (SubStreamProfile == null)
            {
                SubStreamProfile = minProfile;
            }
        }
        public override string GetRtspUrl(VideoStreamType sType = VideoStreamType.SubStream)
        {
            Onvif_Media2.MediaProfile selectedProfile = null;

            switch (sType)
            {
                case VideoStreamType.MainStream:
                    selectedProfile = MainStreamProfile;
                    break;
                case VideoStreamType.SubStream:
                    selectedProfile = SubStreamProfile;
                    break;
            }

            if (selectedProfile != null)
            {
                string url = mediaClient.GetStreamUri("RTSP", selectedProfile.token);
                return url;
            }

            return null;
        }


        public override void GetSnapshot(string filepath)
        {
            
        }

        public override string GetSnapshotUrl()
        {
            string url = mediaClient.GetSnapshotUri(MainStreamProfile.token);
            return url;
        }

        public override string GetPTZPosition()
        {
            string Ret = String.Empty;

            try
            {
                Onvif_PTZ.PTZStatus status = ptzClient.GetStatus(MainStreamProfile.token);

                float pan = status.Position.PanTilt.x;
                float tilt = status.Position.PanTilt.y;
                float zoom = status.Position.Zoom.x;

                Ret = String.Format("{0},{1},{2}", pan, tilt, zoom);
            }
            catch (Exception ex)
            {
                LogFile.WriteLog("[SendPtzCommand] Exception ==> " + ex.Message);
                return Ret;
            }

            return Ret;
        }



        public override string MakePtzUri(PTZCommand cmd, int nV1, int nV2, int nV3, int nV4, int nV5, int nV6)
        {
            /*
                - 입력값의 속도는 10 ~ 100의 범위
                - Onvif는 0 ~ 1 의 범위 값을 가짐
             */
            string strRet = $@"http://{IP}";
            string strPanTiltCmd = "";
            string strDir = String.Empty;
            string strZoomCmd = String.Empty;

            float maxSpeed = 100;
            float panSpeed = 0, tiltSpeed = 0, zoomSpeed = 0, focusSpeed = 0;


            switch (cmd)
            {
                case PTZCommand.PTZ_LeftUp:
                case PTZCommand.PTZ_Up:
                case PTZCommand.PTZ_RightUp:
                case PTZCommand.PTZ_Left:
                case PTZCommand.PTZ_Right:
                case PTZCommand.PTZ_LeftDown:
                case PTZCommand.PTZ_Down:
                case PTZCommand.PTZ_RightDown:
                    {
                        panSpeed = (float)nV1 / maxSpeed;
                        tiltSpeed = (float)nV2 / maxSpeed;

                        Onvif_PTZ.PTZSpeed speed = new Onvif_PTZ.PTZSpeed();
                        speed.PanTilt = new Onvif_PTZ.Vector2D();
                        speed.PanTilt.x = panSpeed;
                        speed.PanTilt.y = tiltSpeed;

                        ptzClient.ContinuousMove(MainStreamProfile.token, speed, null);
                    }
                    break;
                case PTZCommand.PTZ_ZoomIn:
                case PTZCommand.PTZ_ZoomOut:
                    {
                        zoomSpeed = (float)nV1 / maxSpeed;

                        Onvif_PTZ.PTZSpeed speed = new Onvif_PTZ.PTZSpeed();
                        speed.Zoom = new Onvif_PTZ.Vector1D();
                        speed.Zoom.x = zoomSpeed;

                        ptzClient.ContinuousMove(MainStreamProfile.token, speed, null);
                    }
                    break;
                case PTZCommand.PTZ_PresetGo:
                    {
                        Onvif_PTZ.PTZPreset[] presets = ptzClient.GetPresets(MainStreamProfile.token);

                        // presets 배열에서 nV1AsString과 일치하는 name을 가진 프리셋 찾기
                        Onvif_PTZ.PTZPreset targetPreset = null;
                        foreach (var preset in presets)
                        {
                            if (preset.Name == nV1.ToString())
                            {
                                targetPreset = preset;
                                break;
                            }
                        }

                        // 일치하는 프리셋이 있는 경우, 해당 프리셋으로 이동
                        if (targetPreset != null)
                        {
                            ptzClient.GotoPreset(MainStreamProfile.token, targetPreset.token, null);
                        }
                    }
                    break;
                case PTZCommand.PTZ_PresetSet:
                    {
                        string empty = null;
                        ptzClient.SetPreset(MainStreamProfile.token, nV1.ToString(), ref empty);
                    }
                    break;
                case PTZCommand.PTZ_PresetClear:
                    {
                        Onvif_PTZ.PTZPreset[] presets = ptzClient.GetPresets(MainStreamProfile.token);

                        foreach (var preset in presets)
                        {
                            ptzClient.RemovePreset(MainStreamProfile.token, preset.token);
                        }
                    }
                    break;
                case PTZCommand.PTZ_FocusFar:
                case PTZCommand.PTZ_FocusNear:
                    {
                        
                    }
                    break;

                case PTZCommand.PTZ_AreaZoom:
                    {
                        /*
                            nV1 : 전체 너비
                            nV2 : 전체 높이
                            nV3 : Area Left
                            nV4 : Area Top
                            nV5 : Area Right
                            nV6 : Area Bottom
                         */

                        int ImageWidth = nV1;
                        int ImageHeight = nV2;
                        int AreaLeft = nV3;
                        int AreaTop = nV4;
                        int AreaRight = nV5;
                        int AreaBottom = nV6;
                        int AreaWidth = AreaRight - AreaLeft;
                        int AreaHeight = AreaBottom - AreaTop;

                        float CenterX = AreaLeft + ((float)(AreaWidth) / (float)2);
                        float CenterY = AreaTop + ((float)(AreaHeight) / (float)2);

                        float CenterX_Ratio = CenterX / (float)ImageWidth;
                        float CenterY_Ratio = CenterY / (float)ImageHeight;

                        float OnvifPan = CenterX_Ratio * 2 - 1;
                        float OnvifTilt = (CenterY_Ratio * 2 - 1) * -1;

                        /*
                                Zoom 비율 구하기
                         */
                        //float OnvifZoom = (float)(1 - (AreaWidth > AreaHeight ? (float)AreaWidth / (float)ImageWidth : (float)AreaHeight / (float)ImageHeight))/(float)2;

                        // D = √(X^2 + Y^2)
                        float ImageCornerToCenter = (float)Math.Sqrt((double)Math.Pow((float)ImageWidth / (float)2, 2) + (double)Math.Pow((float)ImageHeight / (float)2, 2));

                        float ImageCornerToAreaCornerRatio = 0;
                        if (AreaWidth > AreaHeight)
                        {
                            float AreaRatio = (float)AreaWidth / (float)ImageWidth;
                            float Height_AtAreaRatio = (float)AreaHeight * AreaRatio;
                            float ImageCornerToAreaCorner = (float)Math.Sqrt((double)Math.Pow((float)(ImageWidth - AreaWidth) / (float)2, 2) + (double)Math.Pow((float)(ImageHeight - Height_AtAreaRatio) / (float)2, 2));
                            ImageCornerToAreaCornerRatio = ImageCornerToAreaCorner / ImageCornerToCenter;
                        }
                        else
                        {
                            float AreaRatio = (float)AreaHeight / (float)ImageHeight;
                            float Width_AtAreaRatio = (float)AreaWidth * AreaRatio;
                            float ImageCornerToAreaCorner = (float)Math.Sqrt((double)Math.Pow((float)(ImageWidth - Width_AtAreaRatio) / (float)2, 2) + (double)Math.Pow((float)(ImageHeight - AreaHeight) / (float)2, 2));
                            ImageCornerToAreaCornerRatio = ImageCornerToAreaCorner / ImageCornerToCenter;
                        }



                        //float OnvifZoom = (float)(1 - (AreaWidth < AreaHeight ? (float)AreaHeight / (float)ImageHeight : (float)AreaWidth / (float)ImageWidth)) /(float)2;
                        float OnvifZoom = ImageCornerToAreaCornerRatio;


                        Onvif_PTZ.PTZVector ptzVec = new Onvif_PTZ.PTZVector();
                       

                        ptzVec.PanTilt = new Onvif_PTZ.Vector2D();
                        ptzVec.PanTilt.x = OnvifPan;
                        ptzVec.PanTilt.y = OnvifTilt;
                        ptzVec.PanTilt.space = "http://www.onvif.org/ver10/tptz/PanTiltSpaces/TranslationSpaceFov";

                        //ptzVec.Zoom = new Onvif_PTZ.Vector1D();
                        //ptzVec.Zoom.x = OnvifZoom;
                        //ptzVec.Zoom.space = "http://www.avigilon.com/ver10/tptz/ZoomSpaces/TranslationSpaceFov";

                        ptzClient.RelativeMove(MainStreamProfile.token, ptzVec, null);

                    }
                    break;
                case PTZCommand.PTZ_Centering:
                    {
                        // 센터링
                        //int nX = GetCenter(nV1, nV3);
                        //int nY = GetCenter(nV2, nV4);

                        //strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_CENTERING={0},{1}", nX, nY);
                    }
                    break;
                case PTZCommand.PTZ_AbsoluteMove:
                    {
                        // 절대값 이동
                        strRet += String.Format("/httpapi/SendPTZ?action=sendptz&PTZ_ABSOLUTEPOSITION={0},{1},{2},-1", nV1, nV2, nV3);
                    }
                    break;
                case PTZCommand.PTZ_Stop:
                default:
                    {
                        ptzClient.Stop(MainStreamProfile.token, true, true);
                    }
                    break;
            }



            return strRet;
        }

        public override void Start()
        {
            //throw new NotImplementedException();
        }

        public override void Stop()
        {
            //throw new NotImplementedException();
        }
    }
}
