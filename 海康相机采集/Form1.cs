using MvCameraControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 海康相机采集
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //初始化SDK
            SDKSystem.Initialize();
            //默认就把可用的相机列出来
            RefreshDeviceList();
        }


        /// <summary>
        /// 相机类型
        /// </summary>
        private readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;
        /// <summary>
        /// 可用设备列表
        /// </summary>
        private List<IDeviceInfo> deviceInfoList = new List<IDeviceInfo>();
        //当前设备
        IDevice device;

        /// <summary>
        /// 枚举可用设备
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnEnumDevice_Click(object sender, EventArgs e)
        {
            RefreshDeviceList();
        }


        /// <summary>
        /// 刷新可用设备
        /// </summary>
        private void RefreshDeviceList()
        {
            //清楚下拉列表的数据
            cbDeviceList.Items.Clear();
            //扫描当前连接的设备
            int nRet = DeviceEnumerator.EnumDevices(enumTLayerType, out deviceInfoList);
            if (nRet != MvError.MV_OK)
            {
                MessageBox.Show("枚举设备失败");
                return;
            }
            if (deviceInfoList == null || deviceInfoList.Count <= 0)
            {
                MessageBox.Show("没有可用的设备");
                return;
            }
            //在下拉列表中显示设备名称
            for (int i = 0; i < deviceInfoList.Count; i++)
            {
                IDeviceInfo deviceInfo = deviceInfoList[i];
                if (deviceInfo.UserDefinedName != "")
                {
                    cbDeviceList.Items.Add(deviceInfo.TLayerType.ToString() + ";" + deviceInfo.UserDefinedName + "(" + deviceInfo.SerialNumber + ")");
                }
                else
                {
                    cbDeviceList.Items.Add(deviceInfo.TLayerType.ToString() + ";" + deviceInfo.ManufacturerName + "(" + deviceInfo.SerialNumber + ")");
                }
                //默认选择第一项
                if (deviceInfoList.Count != 0)
                {
                    cbDeviceList.SelectedIndex = 0;
                }
            }
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            if (deviceInfoList.Count == 0 || cbDeviceList.SelectedIndex == -1)
            {
                MessageBox.Show("没有可用的设备");
                return;
            }

            //下拉框设备中选择的设备
            IDeviceInfo deviceInfo = deviceInfoList[cbDeviceList.SelectedIndex];
            try
            {
                device = DeviceFactory.CreateDevice(deviceInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("打开设备失败:" + ex.Message);
                return;
            }
            int result = device.Open();
            if (result != MvError.MV_OK)
            {
                MessageBox.Show("打开设备失败");
                return;
            }

            //判断设备的类型
            if (device is IGigEDevice)
            {
                //转换成IGigEDevice
                IGigEDevice gigEDevice = (IGigEDevice)device;
                //探测网络最佳包大小
                result = gigEDevice.GetOptimalPacketSize(out int optionPacketSize);
                if (result != MvError.MV_OK)
                {
                    MessageBox.Show("获取网络最佳包大小失败");
                }
                else
                {
                    result = device.Parameters.SetIntValue("GevSCPSPacketSize", optionPacketSize);
                    if (result != MvError.MV_OK)
                    {
                        MessageBox.Show("设置网络最佳包大小失败");
                    }
                }
            }
            //设置采集的连续模式
            device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
            device.Parameters.SetEnumValueByString("TriggerMode", "Off");


            //默认查询设备参数
            BtnGetParameter_Click(null, null);
            MessageBox.Show("打开设备成功");
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (device != null)
            {
                device.Close();
                device.Dispose();
            }
            MessageBox.Show("关闭设备成功");
        }

        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnGetParameter_Click(object sender, EventArgs e)
        {
            IFloatValue value;
            //获取曝光时间
            int result = device.Parameters.GetFloatValue("ExposureTime", out value);
            if (result == MvError.MV_OK)
            {
                txtExposureTime.Text = value.CurValue.ToString("F1");
            }
            //获取增益
            result = device.Parameters.GetFloatValue("Gain", out value);
            if (result == MvError.MV_OK)
            {
                txtGain.Text = value.CurValue.ToString("F1");
            }
            //获取帧率
            result = device.Parameters.GetFloatValue("ResultingFrameRate", out value);
            if (result == MvError.MV_OK)
            {
                txtFrameRate.Text = value.CurValue.ToString("F1");
            }
            //获取像素格式
            cbPixelFormat.Items.Clear();
            result = device.Parameters.GetEnumValue("PixelFormat", out IEnumValue enumValue);
            if (result == MvError.MV_OK)
            {
                //赋值
                foreach (var item in enumValue.SupportEnumEntries)
                {
                    cbPixelFormat.Items.Add(item.Symbolic);
                    if (item.Symbolic == enumValue.CurEnumEntry.Symbolic)
                    {
                        cbPixelFormat.SelectedIndex = cbPixelFormat.Items.Count - 1;
                    }
                }
            }
        }

        /// <summary>
        /// 设置参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSetParameter_Click(object sender, EventArgs e)
        {
            try
            {
                float.Parse(txtExposureTime.Text);
                float.Parse(txtFrameRate.Text);
                float.Parse(txtGain.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("请输入正确的参数");
                return;
            }
            //设置曝光时间
            device.Parameters.SetEnumValue("ExposureAuto", 0);
            int result = device.Parameters.SetFloatValue("ExposureTime", float.Parse(txtExposureTime.Text));
            if (result != MvError.MV_OK)
            {
                MessageBox.Show("设置曝光时间失败");
            }
            //设置增益
            device.Parameters.SetEnumValue("ExposureAuto", 0);
            result = device.Parameters.SetFloatValue("Gain", float.Parse(txtGain.Text));
            if (result != MvError.MV_OK)
            {
                MessageBox.Show("设置增益失败");
            }
            result = device.Parameters.SetBoolValue("AcquisitionFrameRateEnable", true);
            if (result != MvError.MV_OK)
            {
                MessageBox.Show("设置采集帧启用失败");
            }
            else
            {
                device.Parameters.SetFloatValue("AcquisitionFrameRate", float.Parse(txtFrameRate.Text));
                if (result != MvError.MV_OK)
                {
                    MessageBox.Show("设置帧率失败");
                }
            }
            MessageBox.Show("设置帧率成功");
        }

        /// <summary>
        /// 接收图像函数
        /// </summary>
        private void ReceiveThreadProcess()
        {
            int nRet;
            while (isGrabbing)
            {
                IFrameOut frameOut;
                nRet = device.StreamGrabber.GetImageBuffer(1000, out frameOut);
                if (nRet == MvError.MV_OK)
                {
                    //记录
                    lock (saveImageLock)
                    {
                        try
                        {
                            frmeForSave = frameOut.Clone() as IFrameOut;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("IFrameOut复制失败:" + ex.Message);
                            return;
                        }
                    }
                    this.Invoke(new Action(() =>////
                    {
                        //把结果展示在控件上
                        device.ImageRender.DisplayOneFrame(pictureBox1.Handle, frameOut.Image);
                    }));

                    device.StreamGrabber.FreeImageBuffer(frameOut);
                }
                else
                {
                    Thread.Sleep(5);
                }

            }
        }
        //接收图像的线程
        Thread receiveThread;
        bool isGrabbing = false;
        static object saveImageLock = new object();
        IFrameOut frmeForSave;
        /// <summary>
        /// 开始采集
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStartGrab_Click(object sender, EventArgs e)
        {
            try
            {
                isGrabbing = true;
                //准备一个线程去接收处理图形的数据
                receiveThread = new Thread(ReceiveThreadProcess);
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("创建线程失败:" + ex.Message);
            }
            int result = device.StreamGrabber.StartGrabbing();
            if (result != MvError.MV_OK)
            {
                receiveThread.Join();
                MessageBox.Show("开始采集失败");
                return;
            }
        }

        /// <summary>
        /// 停止采集
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnStopGrab_Click(object sender, EventArgs e)
        {
            isGrabbing = false;
            //receiveThread.Join();

            //相机停止采集
            int result = device.StreamGrabber.StopGrabbing();
            if (result != MvError.MV_OK)
            {
                MessageBox.Show("停止采集失败");
            }
        }
    }
}
