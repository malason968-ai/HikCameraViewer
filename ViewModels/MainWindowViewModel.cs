using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Commands;
using Prism.Ioc;
using System.Windows.Input;
using Prism.Mvvm;
using System.Windows;

namespace Simbo.ToolBox.HikCamera
{
    //internal class MainWindowViewModel : BindableBase
    //{
    //        private uint iLastErr = 0;
    //        private Int32 m_lUserID = -1;
    //        private bool m_bInitSDK = false;
    //        private bool m_bRecord = false;
    //        private Int32 m_lRealHandle = -1;
    //        private string str;

    //        private MainWindow mainwindow;

    //        public string OperationLogStr { get; set; }

    //        public ICommand LoginCommand { get; set; }
    //        public ICommand LiveViewCommand { get; set; }
    //        public ICommand CaptureBMPCommand { get; set; }
    //        public ICommand CaptureJPEGCommand { get; set; }
    //        public ICommand StartRecordCommand { get; set; }
    //        public ICommand PTZCommand { get; set; }
    //        public ICommand ExitCommand { get; set; }

    //        public int CaptureChannel { get; set; }

    //        public string DeviceIp { get; set; }
    //        public string DevicePort { get; set; }
    //        public string DeviceUserName { get; set; }
    //        public string DevicePassword { get; set; }

    //        public MainWindowViewModel(Window win)
    //        {
    //            this.mainwindow = (MainWindow?)win;
    //            //mainwindow = container.Resolve<CameraRunView>();

    //            LoginCommand = new DelegateCommand(LoginCommandProcess);
    //            LiveViewCommand = new DelegateCommand(LiveViewCommandProcess);
    //            CaptureBMPCommand = new DelegateCommand(CaptureBMPCommandProcess);
    //            CaptureJPEGCommand = new DelegateCommand(CaptureJPEGCommandProcess);
    //            StartRecordCommand = new DelegateCommand(StartRecordCommandProcess);
    //            PTZCommand = new DelegateCommand(PTZCommandProcess);
    //            ExitCommand = new DelegateCommand(ExitCommandProcess);
    //            ////
    //            //m_bInitSDK = CHCNetSDK.NET_DVR_Init();
    //            //if (m_bInitSDK == false)
    //            //{
    //            //    SetOperationLog("NET_DVR_Init error!");
    //            //    return;
    //            //}
    //            //else
    //            //{
    //            //    //保存SDK日志 To save the SDK log
    //            //    CHCNetSDK.NET_DVR_SetLogToFile(3, "SdkLog\\", true);
    //            //    SetOperationLog("NET_DVR_Init OK！");
    //            //}
    //            ////
    //            //LoadDeviceInfo();
    //        }

    //        private void LoadDeviceInfo()
    //        {
    //            DeviceIp = "192.168.1.64";
    //            DevicePort = "8000";
    //            DeviceUserName = "admin";
    //            DevicePassword = "Ikv88888@";
    //            CaptureChannel = 1;
    //        }


    //        private void ExitCommandProcess()
    //        {
    //            //停止预览 Stop live view 
    //            if (m_lRealHandle >= 0)
    //            {
    //                CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle);
    //                m_lRealHandle = -1;
    //            }

    //            //注销登录 Logout the device
    //            if (m_lUserID >= 0)
    //            {
    //                CHCNetSDK.NET_DVR_Logout(m_lUserID);
    //                m_lUserID = -1;
    //            }

    //            CHCNetSDK.NET_DVR_Cleanup();

    //           System.Windows.Application.Current.Shutdown();
    //        }

    //        private void PTZCommandProcess()
    //        {
    //            //new PTZUserControl(m_lUserID, m_lRealHandle, 1).ShowDialog();
    //        }

    //        private void StartRecordCommandProcess()
    //        {
    //            //录像保存路径和文件名 the path and file name to save
    //            string sVideoFileName;
    //            sVideoFileName = "Record_test.mp4";

    //            if (m_bRecord == false)
    //            {
    //                //强制I帧 Make a I frame
    //                int lChannel = CaptureChannel; //通道号 Channel number
    //                CHCNetSDK.NET_DVR_MakeKeyFrame(m_lUserID, lChannel);

    //                //开始录像 Start recording
    //                if (!CHCNetSDK.NET_DVR_SaveRealData(m_lRealHandle, sVideoFileName))
    //                {
    //                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                    str = "NET_DVR_SaveRealData failed, error code= " + iLastErr;
    //                    SetOperationLog(str);
    //                    return;
    //                }
    //                else
    //                {
    //                    mainwindow.btnStartRecord.Content = "Stop Record";
    //                    m_bRecord = true;
    //                }
    //            }
    //            else
    //            {
    //                //停止录像 Stop recording
    //                if (!CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle))
    //                {
    //                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                    str = "NET_DVR_StopSaveRealData failed, error code= " + iLastErr;
    //                    SetOperationLog(str);
    //                    return;
    //                }
    //                else
    //                {
    //                    str = "Successful to stop recording and the saved file is " + sVideoFileName;
    //                    SetOperationLog(str);
    //                    mainwindow.btnStartRecord.Content = "Start Record";
    //                    m_bRecord = false;
    //                }
    //            }

    //            return;
    //        }

    //        private void CaptureJPEGCommandProcess()
    //        {
    //            string sJpegPicFileName;
    //            //图片保存路径和文件名 the path and file name to save
    //            sJpegPicFileName = "JPEG_test.jpg";

    //            int lChannel = CaptureChannel; //通道号 Channel number

    //            CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
    //            lpJpegPara.wPicQuality = 0; //图像质量 Image quality
    //            lpJpegPara.wPicSize = 0xff; //抓图分辨率 Picture size: 2- 4CIF，0xff- Auto(使用当前码流分辨率)，抓图分辨率需要设备支持，更多取值请参考SDK文档

    //            //JPEG抓图 Capture a JPEG picture
    //            if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName))
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                str = "NET_DVR_CaptureJPEGPicture failed, error code= " + iLastErr;
    //                SetOperationLog(str);
    //                return;
    //            }
    //            else
    //            {
    //                str = "Successful to capture the JPEG file and the saved file is " + sJpegPicFileName;
    //                SetOperationLog(str);
    //            }
    //            return;
    //        }

    //        private void CaptureBMPCommandProcess()
    //        {
    //            string sBmpPicFileName;
    //            //图片保存路径和文件名 the path and file name to save
    //            sBmpPicFileName = "BMP_test.bmp";

    //            //BMP抓图 Capture a BMP picture
    //            if (!CHCNetSDK.NET_DVR_CapturePicture(m_lRealHandle, sBmpPicFileName))
    //            {
    //                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                str = "NET_DVR_CapturePicture failed, error code= " + iLastErr;
    //                SetOperationLog(str);
    //                return;
    //            }
    //            else
    //            {
    //                str = "Successful to capture the BMP file and the saved file is " + sBmpPicFileName;
    //                SetOperationLog(str);
    //            }
    //            return;
    //        }

    //        private void LiveViewCommandProcess()
    //        {
    //            if (m_lUserID < 0)
    //            {
    //                SetOperationLog("Please login the device firstly");
    //                return;
    //            }

    //            if (m_lRealHandle < 0)
    //            {
    //                CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
    //                lpPreviewInfo.hPlayWnd = mainwindow.RealPlayWnd.Handle;//预览窗口
    //                lpPreviewInfo.lChannel = CaptureChannel;//预te览的设备通道
    //                lpPreviewInfo.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
    //                lpPreviewInfo.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
    //                lpPreviewInfo.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
    //                lpPreviewInfo.dwDisplayBufNum = 15; //播放库播放缓冲区最大缓冲帧数

    //                CHCNetSDK.REALDATACALLBACK RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);//预览实时流回调函数
    //                IntPtr pUser = new IntPtr();//用户数据

    //                //打开预览 Start live view 
    //                m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, null/*RealData*/, pUser);
    //                if (m_lRealHandle < 0)
    //                {
    //                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                    str = "NET_DVR_RealPlay_V40 failed, error code= " + iLastErr; //预览失败，输出错误号
    //                    SetOperationLog(str);
    //                    return;
    //                }
    //                else
    //                {
    //                    //预览成功
    //                    mainwindow.btnLiveView.Content = "Stop Live View";
    //                }
    //            }
    //            else
    //            {
    //                //停止预览 Stop live view 
    //                if (!CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle))
    //                {
    //                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                    str = "NET_DVR_StopRealPlay failed, error code= " + iLastErr;
    //                    SetOperationLog(str);
    //                    return;
    //                }
    //                m_lRealHandle = -1;
    //                mainwindow.btnLiveView.Content = "Live View";

    //            }
    //            return;
    //        }

    //        private void RealDataCallBack(int lRealHandle, uint dwDataType, ref byte pBuffer, uint dwBufSize, IntPtr pUser)
    //        {

    //        }

    //        private void LoginCommandProcess()
    //        {
    //            if (DeviceIp == "" || DevicePort == "" ||
    //                DeviceUserName == "" || DevicePassword == "")
    //            {
    //                SetOperationLog("Please input IP, Port, User name and Password!");
    //                return;
    //            }
    //            if (m_lUserID < 0)
    //            {
    //                string DVRIPAddress = DeviceIp; //设备IP地址或者域名
    //                Int16 DVRPortNumber = Int16.Parse(DevicePort);//设备服务端口号
    //                string DVRUserName = DeviceUserName;//设备登录用户名
    //                string DVRPassword = mainwindow.pbPassword.Password;//设备登录密码

    //                CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V30();

    //                //登录设备 Login the device
    //                m_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo);
    //                if (m_lUserID < 0)
    //                {
    //                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                    str = "NET_DVR_Login_V30 failed, error code= " + iLastErr; //登录失败，输出错误号
    //                    SetOperationLog(str);
    //                    return;
    //                }
    //                else
    //                {
    //                    //登录成功
    //                    SetOperationLog("Login Success!");
    //                    mainwindow.btnLogin.Content = "Logout";
    //                }

    //            }
    //            else
    //            {
    //                //注销登录 Logout the device
    //                if (m_lRealHandle >= 0)
    //                {
    //                    SetOperationLog("Please stop live view firstly");
    //                    return;
    //                }

    //                if (!CHCNetSDK.NET_DVR_Logout(m_lUserID))
    //                {
    //                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
    //                    str = "NET_DVR_Logout failed, error code= " + iLastErr;
    //                    SetOperationLog(str);
    //                    return;
    //                }
    //                m_lUserID = -1;
    //                mainwindow.btnLogin.Content = "Login";
    //            }
    //            return;
    //        }

    //        private void SetOperationLog(string oper)
    //        {
    //            this.OperationLogStr = string.Format("{0}==>{1}", DateTime.Now.ToString(), oper);
    //        }
        
    //}
}
