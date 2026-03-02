using System;
using HandyControl.Controls;
using HandyControl.Data;
using Point = System.Windows.Point;
using System.Windows;
using Window = System.Windows.Window;
using MessageBox = HandyControl.Controls.MessageBox;
using HandyControlDemo.UserControl;
using System.IO;
using Microsoft.Extensions.Configuration;
using DryIoc;
using ImTools;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

namespace HikCamera
{
    /// <summary>
    /// Win1.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            _previewBoxes = new System.Windows.Forms.PictureBox[]
            {
                RealPlayWnd1,
                RealPlayWnd2,
                RealPlayWnd3,
                RealPlayWnd4
            };

            for (int idx = 0; idx < _previewBoxes.Length; idx++)
            {
                _realHandles[idx] = -1;
            }

            InitHik();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoginCommandProcess();
                LiveViewCommandProcess();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region 窗口移动
        private bool _isDragging;
        private Point _dragStartPoint;

        private void PictureBox_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                _isDragging = true;
                _dragStartPoint = new Point(e.X, e.Y);
            }
        }

        private void PictureBox_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (_isDragging)
            {
                Point currentPos = PointToScreen(new Point(e.X, e.Y));
                Left = currentPos.X - _dragStartPoint.X;
                Top = currentPos.Y - _dragStartPoint.Y;
            }
        }

        private void PictureBox_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            _isDragging = false;
        }
        #endregion

        #region 摄像机配置

        private bool m_bInitSDK = false;
        private bool m_bRecord = false;
        private uint iLastErr = 0;
        private Int32 m_lUserID = -1;
        private Int32 m_lRealHandle = -1;
        private string str1;
        private string str2;
        private Int32 i = 0;
        private Int32 m_lTree = 0;
        private string str;
        private long iSelIndex = 0;
        private uint dwAChanTotalNum = 0;
        private uint dwDChanTotalNum = 0;
        private Int32 m_lPort = -1;
        private IntPtr m_ptrRealHandle;
        private int[] iIPDevID = new int[96];
        private int[] iChannelNum = new int[96];
        private readonly System.Windows.Forms.PictureBox[] _previewBoxes;
        private readonly Int32[] _realHandles = new Int32[4];

        private CHCNetSDK.REALDATACALLBACK RealData = null;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo;
        public CHCNetSDK.NET_DVR_IPPARACFG_V40 m_struIpParaCfgV40;
        public CHCNetSDK.NET_DVR_STREAM_MODE m_struStreamMode;
        public CHCNetSDK.NET_DVR_IPCHANINFO m_struChanInfo;
        public CHCNetSDK.NET_DVR_PU_STREAM_URL m_struStreamURL;
        public CHCNetSDK.NET_DVR_IPCHANINFO_V40 m_struChanInfoV40;
        private PlayCtrl.DECCBFUN m_fDisplayFun = null;
        public delegate void MyDebugInfo(string str);

        string strDic = "D:\\BioBank\\Configs\\Data\\Images\\HikCameraViewer";       

        public string OperationLogStr { get; set; }
        public string DeviceIp { get; set; }
        public string DevicePort { get; set; }
        public string DeviceUserName { get; set; }
        public string DevicePassword { get; set; }
        public int CaptureChannel { get; set; }

        private void InitHik()
        {
            try
            {
                m_bInitSDK = CHCNetSDK.NET_DVR_Init();
                if (m_bInitSDK == false)
                {
                    MessageBox.Show("NET_DVR_Init error!");
                    return;
                }
                else
                {
                    //保存SDK日志 To save the SDK log
                    CHCNetSDK.NET_DVR_SetLogToFile(3, "C:\\SdkLog\\", true);
                    SetOperationLog("NET_DVR_Init OK！");

                    for (int i = 0; i < 64; i++)
                    {
                        iIPDevID[i] = -1;
                        iChannelNum[i] = -1;
                    }
                }              
                LoadDeviceInfo();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void LoadDeviceInfo()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            DeviceIp = config["DeviceIp"] ?? string.Empty;
            DevicePort = config["DevicePort"] ?? string.Empty;
            DeviceUserName = config["DeviceUserName"] ?? string.Empty;
            DevicePassword = config["DevicePassword"] ?? string.Empty;
            CaptureChannel = 1;
        }

        private void LoginCommandProcess()
        {
            if (m_lUserID < 0)
            {
                string DVRIPAddress = DeviceIp; //设备IP地址或者域名 Device IP
                Int16 DVRPortNumber = Int16.Parse(DevicePort);//设备服务端口号 Device Port
                string DVRUserName = DeviceUserName;//设备登录用户名 User name to login
                string DVRPassword = DevicePassword;//设备登录密码 Password to login
                               

                //登录设备 Login the device
                m_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo);
                if (m_lUserID < 0)
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_Login_V30 failed, error code= " + iLastErr; //登录失败，输出错误号 Failed to login and output the error code                  
                    return;
                }
                else
                {
                    //登录成功
                    SetOperationLog("NET_DVR_Login_V30 succ!");

                    dwAChanTotalNum = (uint)DeviceInfo.byChanNum;
                    dwDChanTotalNum = (uint)DeviceInfo.byIPChanNum + 256 * (uint)DeviceInfo.byHighDChanNum;
                    if (dwDChanTotalNum > 0)
                    {
                        InfoIPChannel();
                    }
                    else
                    {
                        for (i = 0; i < dwAChanTotalNum; i++)
                        {
                            ListAnalogChannel(i + 1, 1);
                            iChannelNum[i] = i + (int)DeviceInfo.byStartChan;
                        }
                    }
                }
            }
            else
            {
                //注销登录 Logout the device
                if (m_lRealHandle >= 0)
                {
                    SetOperationLog("Please stop live view firstly"); //登出前先停止预览 Stop live view before logout
                    return;
                }

                if (!CHCNetSDK.NET_DVR_Logout(m_lUserID))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_Logout failed, error code= " + iLastErr;
                    SetOperationLog(str);
                    return;
                }
                SetOperationLog("NET_DVR_Logout succ!");
                listViewIPChannel.Items.Clear();//清空通道列表 Clean up the channel list
                m_lUserID = -1;
            }
            return;
        }

        public void InfoIPChannel()
        {
            uint dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40);

            IntPtr ptrIpParaCfgV40 = Marshal.AllocHGlobal((Int32)dwSize);
            Marshal.StructureToPtr(m_struIpParaCfgV40, ptrIpParaCfgV40, false);

            uint dwReturn = 0;
            int iGroupNo = 0;  //该Demo仅获取第一组64个通道，如果设备IP通道大于64路，需要按组号0~i多次调用NET_DVR_GET_IPPARACFG_V40获取

            if (!CHCNetSDK.NET_DVR_GetDVRConfig(m_lUserID, CHCNetSDK.NET_DVR_GET_IPPARACFG_V40, iGroupNo, ptrIpParaCfgV40, dwSize, ref dwReturn))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = "NET_DVR_GET_IPPARACFG_V40 failed, error code= " + iLastErr;
                //获取IP资源配置信息失败，输出错误号 Failed to get configuration of IP channels and output the error code
                SetOperationLog(str);
            }
            else
            {
                SetOperationLog("NET_DVR_GET_IPPARACFG_V40 succ!");

                m_struIpParaCfgV40 = (CHCNetSDK.NET_DVR_IPPARACFG_V40)Marshal.PtrToStructure(ptrIpParaCfgV40, typeof(CHCNetSDK.NET_DVR_IPPARACFG_V40));

                for (i = 0; i < dwAChanTotalNum; i++)
                {
                    ListAnalogChannel(i + 1, m_struIpParaCfgV40.byAnalogChanEnable[i]);
                    iChannelNum[i] = i + (int)DeviceInfo.byStartChan;
                }

                byte byStreamType = 0;
                uint iDChanNum = 64;

                if (dwDChanTotalNum < 64)
                {
                    iDChanNum = dwDChanTotalNum; //如果设备IP通道小于64路，按实际路数获取
                }

                for (i = 0; i < iDChanNum; i++)
                {
                    iChannelNum[i + dwAChanTotalNum] = i + (int)m_struIpParaCfgV40.dwStartDChan;
                    byStreamType = m_struIpParaCfgV40.struStreamMode[i].byGetStreamType;

                    dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40.struStreamMode[i].uGetStream);
                    switch (byStreamType)
                    {
                        //目前NVR仅支持直接从设备取流 NVR supports only the mode: get stream from device directly
                        case 0:
                            IntPtr ptrChanInfo = Marshal.AllocHGlobal((Int32)dwSize);
                            Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrChanInfo, false);
                            m_struChanInfo = (CHCNetSDK.NET_DVR_IPCHANINFO)Marshal.PtrToStructure(ptrChanInfo, typeof(CHCNetSDK.NET_DVR_IPCHANINFO));

                            //列出IP通道 List the IP channel
                            ListIPChannel(i + 1, m_struChanInfo.byEnable, m_struChanInfo.byIPID);
                            iIPDevID[i] = m_struChanInfo.byIPID + m_struChanInfo.byIPIDHigh * 256 - iGroupNo * 64 - 1;

                            Marshal.FreeHGlobal(ptrChanInfo);
                            break;
                        case 4:
                            IntPtr ptrStreamURL = Marshal.AllocHGlobal((Int32)dwSize);
                            Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrStreamURL, false);
                            m_struStreamURL = (CHCNetSDK.NET_DVR_PU_STREAM_URL)Marshal.PtrToStructure(ptrStreamURL, typeof(CHCNetSDK.NET_DVR_PU_STREAM_URL));

                            //列出IP通道 List the IP channel
                            ListIPChannel(i + 1, m_struStreamURL.byEnable, m_struStreamURL.wIPID);
                            iIPDevID[i] = m_struStreamURL.wIPID - iGroupNo * 64 - 1;

                            Marshal.FreeHGlobal(ptrStreamURL);
                            break;
                        case 6:
                            IntPtr ptrChanInfoV40 = Marshal.AllocHGlobal((Int32)dwSize);
                            Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrChanInfoV40, false);
                            m_struChanInfoV40 = (CHCNetSDK.NET_DVR_IPCHANINFO_V40)Marshal.PtrToStructure(ptrChanInfoV40, typeof(CHCNetSDK.NET_DVR_IPCHANINFO_V40));

                            //列出IP通道 List the IP channel
                            ListIPChannel(i + 1, m_struChanInfoV40.byEnable, m_struChanInfoV40.wIPID);
                            iIPDevID[i] = m_struChanInfoV40.wIPID - iGroupNo * 64 - 1;

                            Marshal.FreeHGlobal(ptrChanInfoV40);
                            break;
                        default:
                            break;
                    }
                }
            }
            Marshal.FreeHGlobal(ptrIpParaCfgV40);

        }

        public void ListIPChannel(Int32 iChanNo, byte byOnline, int byIPID)
        {
            str1 = String.Format("IPCamera {0}", iChanNo);
            m_lTree++;

            if (byIPID == 0)
            {
                str2 = "X"; //通道空闲，没有添加前端设备 the channel is idle                  
            }
            else
            {
                if (byOnline == 0)
                {
                    str2 = "offline"; //通道不在线 the channel is off-line
                }
                else
                    str2 = "online"; //通道在线 The channel is on-line
            }

            listViewIPChannel.Items.Add(new string[] { str1, str2 });//将通道添加到列表中 add the channel to the list
        }
        public void ListAnalogChannel(Int32 iChanNo, byte byEnable)
        {
            str1 = String.Format("Camera {0}", iChanNo);
            m_lTree++;

            if (byEnable == 0)
            {
                str2 = "Disabled"; //通道已被禁用 This channel has been disabled               
            }
            else
            {
                str2 = "Enabled"; //通道处于启用状态 This channel has been enabled
            }

            listViewIPChannel.Items.Add(new string[] { str1, str2 });//将通道添加到列表中 add the channel to the list
        }

        private void LiveViewCommandProcess()
        {
            if (m_lUserID < 0)
            {
                //MessageBox.Show("Please login the device firstly!");
                return;
            }

            if (m_bRecord)
            {
                //MessageBox.Show("Please stop recording firstly!");
                return;
            }

            bool isPlaying = false;
            for (int idx = 0; idx < _realHandles.Length; idx++)
            {
                if (_realHandles[idx] >= 0)
                {
                    isPlaying = true;
                    break;
                }
            }

            if (!isPlaying)
            {
                var channels = GetPreviewChannels();
                int viewCount = Math.Min(_previewBoxes.Length, channels.Count);

                for (int idx = 0; idx < _realHandles.Length; idx++)
                {
                    _realHandles[idx] = -1;
                }

                for (int idx = 0; idx < viewCount; idx++)
                {
                    CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
                    lpPreviewInfo.hPlayWnd = _previewBoxes[idx].Handle;//预览窗口 live view window
                    lpPreviewInfo.lChannel = channels[idx];//预览的设备通道 the device channel number
                    lpPreviewInfo.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
                    lpPreviewInfo.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
                    lpPreviewInfo.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
                    lpPreviewInfo.dwDisplayBufNum = 15; //播放库显示缓冲区最大帧数

                    IntPtr pUser = IntPtr.Zero;//用户数据 user data 

                    //打开预览 Start live view 
                    _realHandles[idx] = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, null/*RealData*/, pUser);
                    if (_realHandles[idx] < 0)
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = "NET_DVR_RealPlay_V40 failed, error code= " + iLastErr; //预览失败，输出错误号 failed to start live view, and output the error code.
                        SetOperationLog(str);
                    }
                }

                m_lRealHandle = _realHandles[0];
                SetOperationLog("NET_DVR_RealPlay_V40 succ!");
            }
            else
            {
                //停止预览 Stop live view 
                for (int idx = 0; idx < _realHandles.Length; idx++)
                {
                    if (_realHandles[idx] >= 0)
                    {
                        if (!CHCNetSDK.NET_DVR_StopRealPlay(_realHandles[idx]))
                        {
                            iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                            str = "NET_DVR_StopRealPlay failed, error code= " + iLastErr;
                            SetOperationLog(str);
                            return;
                        }
                        _realHandles[idx] = -1;
                    }
                }

                SetOperationLog("NET_DVR_StopRealPlay succ!");
                m_lRealHandle = -1;
                foreach (var box in _previewBoxes)
                {
                    box.Invalidate();//刷新窗口 refresh the window
                }
            }
            return;          
        }

        private List<int> GetPreviewChannels()
        {
            var channels = new List<int>();

            if (dwDChanTotalNum > 0)
            {
                for (int idx = 0; idx < dwDChanTotalNum; idx++)
                {
                    channels.Add(iChannelNum[(int)dwAChanTotalNum + idx]);
                }
            }
            else
            {
                for (int idx = 0; idx < dwAChanTotalNum; idx++)
                {
                    channels.Add(iChannelNum[idx]);
                }
            }

            return channels;
        }

        private void CaptureJPEGCommandProcess()
        {
            string sJpegPicFileName;
            //图片保存路径和文件名 the path and file name to save
            //sJpegPicFileName = "JPEG_test.jpg";

            string dic = Path.Combine(strDic, "JPEG");
            CreateSystemDir(dic);
            string str = DateTime.Now.ToString("yyyyMMddHHmmss");
            sJpegPicFileName = Path.Combine(dic, $"{str}.jpg");

            int lChannel = CaptureChannel; //通道号 Channel number

            CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
            lpJpegPara.wPicQuality = 0; //图像质量 Image quality
            lpJpegPara.wPicSize = 0xff; //抓图分辨率 Picture size: 2- 4CIF，0xff- Auto(使用当前码流分辨率)，抓图分辨率需要设备支持，更多取值请参考SDK文档

            //JPEG抓图 Capture a JPEG picture
            if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = "NET_DVR_CaptureJPEGPicture failed, error code= " + iLastErr;
                SetOperationLog(str);
                return;
            }
            else
            {
                str = "Successful to capture the JPEG file and the saved file is " + sJpegPicFileName;
                SetOperationLog(str);
            }
            return;
        }

        private void CaptureBMPCommandProcess()
        {
            string sBmpPicFileName;
            //图片保存路径和文件名 the path and file name to save
           // sBmpPicFileName = "BMP_test.bmp";
          
            string dic = Path.Combine(strDic, "BMP");
            CreateSystemDir(dic);
            string str = DateTime.Now.ToString("yyyyMMddHHmmss");
            sBmpPicFileName = Path.Combine(dic, $"{str}.bmp");

            //BMP抓图 Capture a BMP picture
            if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle, sBmpPicFileName))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = "NET_DVR_CapturePicture failed, error code= " + iLastErr;
                SetOperationLog(str);
                return;
            }
            else
            {
                str = "Successful to capture the BMP file and the saved file is " + sBmpPicFileName;
                SetOperationLog(str);
            }
            return;
        }

        private void StartRecordCommandProcess()
        {
            //录像保存路径和文件名 the path and file name to save
            string sVideoFileName;
            //sVideoFileName = "Record_test.mp4";

            string dic = Path.Combine(strDic, "MP4");
            CreateSystemDir(dic);
            string str = DateTime.Now.ToString("yyyyMMddHHmmss");
            sVideoFileName = Path.Combine(dic, $"{str}.mp4");

            if (m_bRecord == false)
            {
                //强制I帧 Make a I frame
                int lChannel = CaptureChannel; //通道号 Channel number
                CHCNetSDK.NET_DVR_MakeKeyFrame(m_lUserID, lChannel);

                //开始录像 Start recording
                if (!CHCNetSDK.NET_DVR_SaveRealData(m_lRealHandle, sVideoFileName))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_SaveRealData failed, error code= " + iLastErr;
                    SetOperationLog(str);
                    return;
                }
                else
                {
                    m_bRecord = true;

                    btnStartRecord.Content = "结束录像";
                }
            }
            else
            {
                //停止录像 Stop recording
                if (!CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = "NET_DVR_StopSaveRealData failed, error code= " + iLastErr;
                    SetOperationLog(str);
                    return;
                }
                else
                {
                    str = "Successful to stop recording and the saved file is " + sVideoFileName;
                    SetOperationLog(str);
                    m_bRecord = false;

                    btnStartRecord.Content = "开始录像";

                    var noti = new AppNotification();
                    noti.FilePath = Path.Combine(strDic, "MP4");
                    noti.MsgTxt.Text = noti.FilePath;
                    Notification.Show(noti, ShowAnimation.Fade, true);
                }
            }

            return;
        }

        public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        {
            //下面数据处理建议使用委托的方式
            //MyDebugInfo AlarmInfo = new MyDebugInfo(DebugInfo);
            switch (dwDataType)
            {
                case CHCNetSDK.NET_DVR_SYSHEAD:     // sys head
                    if (dwBufSize > 0)
                    {
                        if (m_lPort >= 0)
                        {
                            return; //同一路码流不需要多次调用开流接口
                        }

                        //获取播放句柄 Get the port to play
                        if (!PlayCtrl.PlayM4_GetPort(ref m_lPort))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_GetPort failed, error code= " + iLastErr;
                            
                            break;
                        }

                        //设置流播放模式 Set the stream mode: real-time stream mode
                        if (!PlayCtrl.PlayM4_SetStreamOpenMode(m_lPort, PlayCtrl.STREAME_REALTIME))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "Set STREAME_REALTIME mode failed, error code= " + iLastErr;
                         
                        }

                        //打开码流，送入头数据 Open stream
                        if (!PlayCtrl.PlayM4_OpenStream(m_lPort, pBuffer, dwBufSize, 2 * 1024 * 1024))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_OpenStream failed, error code= " + iLastErr;
                          
                            break;
                        }


                        //设置显示缓冲区个数 Set the display buffer number
                        if (!PlayCtrl.PlayM4_SetDisplayBuf(m_lPort, 15))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_SetDisplayBuf failed, error code= " + iLastErr;
                            
                        }

                        //设置显示模式 Set the display mode
                        if (!PlayCtrl.PlayM4_SetOverlayMode(m_lPort, 0, 0/* COLORREF(0)*/)) //play off screen 
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_SetOverlayMode failed, error code= " + iLastErr;
                          
                        }

                        //设置解码回调函数，获取解码后音视频原始数据 Set callback function of decoded data
                        m_fDisplayFun = new PlayCtrl.DECCBFUN(DecCallbackFUN);
                        if (!PlayCtrl.PlayM4_SetDecCallBackEx(m_lPort, m_fDisplayFun, IntPtr.Zero, 0))
                        {
                            
                        }

                        //开始解码 Start to play                       
                        if (!PlayCtrl.PlayM4_Play(m_lPort, m_ptrRealHandle))
                        {
                            iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                            str = "PlayM4_Play failed, error code= " + iLastErr;
                         
                            break;
                        }
                    }
                    break;
                case CHCNetSDK.NET_DVR_STREAMDATA:     // video stream data
                    if (dwBufSize > 0 && m_lPort != -1)
                    {
                        for (int i = 0; i < 999; i++)
                        {
                            //送入码流数据进行解码 Input the stream data to decode
                            if (!PlayCtrl.PlayM4_InputData(m_lPort, pBuffer, dwBufSize))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_InputData failed, error code= " + iLastErr;
                                Thread.Sleep(2);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    break;
                default:
                    if (dwBufSize > 0 && m_lPort != -1)
                    {
                        //送入其他数据 Input the other data
                        for (int i = 0; i < 999; i++)
                        {
                            if (!PlayCtrl.PlayM4_InputData(m_lPort, pBuffer, dwBufSize))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_InputData failed, error code= " + iLastErr;
                                Thread.Sleep(2);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    break;
            }
        }

        //解码回调函数
        private void DecCallbackFUN(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nReserved1, int nReserved2)
        {
            // 将pBuf解码后视频输入写入文件中（解码后YUV数据量极大，尤其是高清码流，不建议在回调函数中处理）
            if (pFrameInfo.nType == 3) //#define T_YV12	3
            {
                //    FileStream fs = null;
                //    BinaryWriter bw = null;
                //    try
                //    {
                //        fs = new FileStream("DecodedVideo.yuv", FileMode.Append);
                //        bw = new BinaryWriter(fs);
                //        byte[] byteBuf = new byte[nSize];
                //        Marshal.Copy(pBuf, byteBuf, 0, nSize);
                //        bw.Write(byteBuf);
                //        bw.Flush();
                //    }
                //    catch (System.Exception ex)
                //    {
                //        MessageBox.Show(ex.ToString());
                //    }
                //    finally
                //    {
                //        bw.Close();
                //        fs.Close();
                //    }
            }
        }

        private void SetOperationLog(string oper)
        {
            this.OperationLogStr = string.Format("{0}==>{1}", DateTime.Now.ToString(), oper);
        }


        private void CreateSystemDir(string path)
        {
            if (!string.IsNullOrEmpty(path))
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }
        }
        #endregion


        private void OpenDrawer(object sender, EventArgs e)
        {
            if (drawerHost.IsBottomDrawerOpen)
            {
                drawerHost.IsBottomDrawerOpen = false;
            }
            else
            {
                drawerHost.IsBottomDrawerOpen = true;
            }
        }

        private void btnCaptureBMP_Click(object sender, RoutedEventArgs e)
        {
            CaptureBMPCommandProcess();
            var noti = new AppNotification();
            noti.FilePath =Path.Combine(strDic,"BMP");
            noti.MsgTxt.Text = noti.FilePath;
            Notification.Show(noti, ShowAnimation.Fade, true);
        }

        private void btnCaptureJPEG_Click(object sender, RoutedEventArgs e)
        {
            CaptureJPEGCommandProcess();
            var noti = new AppNotification();
            noti.FilePath = Path.Combine(strDic, "JPEG");
            noti.MsgTxt.Text = noti.FilePath;
            Notification.Show(noti, ShowAnimation.Fade, true);
        }

        private void btnStartRecord_Click(object sender, RoutedEventArgs e)
        {
            StartRecordCommandProcess();          
        }

        private void btnPTZ_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            var ask = Ask("确定退出程序？", "退出确认");
            if (ask == MessageBoxResult.OK) Application.Current.Shutdown(); 
        }

        public static MessageBoxResult Ask(string content, string title = "确认")
        {
            var ret = Show(content, title, ResourceToken.AskGeometry, MessageBoxButton.OKCancel);
            return ret;
        }

        public static MessageBoxResult Show(string content, string title = "消息", string iconKey = "", MessageBoxButton button = MessageBoxButton.OK)
        {
            var ret = MessageBox.Show(new MessageBoxInfo
            {
                Message = content,
                //Caption = title,
                Caption = string.Empty,
                Button = button,
                IconBrushKey = ResourceToken.AccentBrush,
                IconKey = iconKey,
                StyleKey = "MessageBoxCustom",
            });

            return ret;
        }

    }
}
