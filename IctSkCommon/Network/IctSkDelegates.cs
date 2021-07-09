using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkUtils.Network
{
    /// <summary>
    /// 소켓 연결 수신용 딜리게이트
    /// </summary>
    /// <param name="e"></param>
    public delegate void DelOnSocketEvent(EventSocketData e);

    /// <summary>
    /// 바이트 데이터 수신용 딜리게이트
    /// </summary>
    /// <param name="data"></param>
    public delegate void DelReceiveBytesData(byte[] data, int nLen);

    /// <summary>
    /// 서버용 바이트 데이터 수신 딜리게이트
    /// </summary>
    /// <param name="sock"></param>
    /// <param name="data"></param>
    /// <param name="nLen"></param>
    public delegate void DelServerReceiveData(AsyncClientSocket sock, byte[] data, int nLen);


    /// <summary>
    /// 서버 연결 성공 딜리게이트
    /// </summary>
    /// <param name="serverIP"></param>
    public delegate void DelOnConnectedServer(string serverIP);

    /// <summary>
    /// 서버 연결 성공 딜리게이트
    /// </summary>
    /// <param name="serverIP"></param>
    public delegate void DelOnDisconnectedServer(string serverIP);


    /// <summary>
    /// 클라이언트용 바이트 데이터 수신 딜리게이트
    /// </summary>
    /// <param name="sock"></param>
    /// <param name="data"></param>
    /// <param name="nLen"></param>
    public delegate void DelReceiveData(AsyncClientSocket sock, byte[] data, int nLen);

    /// <summary>
    /// 클라이언트용 연결종료 딜리게이트
    /// </summary>
    /// <param name="sock"></param>
    public delegate void DelDisconnect(AsyncClientSocket sock);
}
