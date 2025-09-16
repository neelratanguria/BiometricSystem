using Demo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;

namespace BiometricEnroller.Services
{

    public class HikvisionDeviceService : IDeviceService
    {
        static FPMsg.FpMessageHandler? FpMessageHandler;
        byte[] bmp = new byte[FPutils.FP_IMAGE_WIDTH * FPutils.FP_IMAGE_HEIGHT + FPutils.FP_BMP_HEADER];

        public event EventHandler<BiometricImageEventArgs>? ImageProduced;

        public HikvisionDeviceService()
        {
            FpMessageHandler = new FPMsg.FpMessageHandler(FpMessageCallback);
            FPutils.FPModule_InstallMessageHandler(FpMessageHandler);
            GC.KeepAlive(FpMessageHandler);
        }

        // events that we get back from the device - to do with enrolment actions
        void FpMessageCallback(FPMsg.FP_MSG_TYPE_T enMsgType, IntPtr pMsgData)
        {
            byte[] image = new byte[FPutils.FP_IMAGE_WIDTH * FPutils.FP_IMAGE_HEIGHT];

            if (enMsgType == FPMsg.FP_MSG_TYPE_T.FP_MSG_RISE_FINGER)
            {
                //MsgBox.Text = "Lift and rest your finger";
            }
            else if (enMsgType == FPMsg.FP_MSG_TYPE_T.FP_MSG_PRESS_FINGER)
            {
                //MsgBox.Text = "Place Your Finger";
            }
            else if (enMsgType == FPMsg.FP_MSG_TYPE_T.FP_MSG_ENROLL_TIME)
            {
                int[] time = new int[1];
                Marshal.Copy(pMsgData, time, 0, 1);
                //MsgBox.Text = "Enroll Time" + time[0];
            }
            else if (enMsgType == FPMsg.FP_MSG_TYPE_T.FP_MSG_CAPTURED_IMAGE)
            {
                object obj = Marshal.PtrToStructure(pMsgData, typeof(FPutils.FP_IMAGE_DATA));
                var pInfos = (FPutils.FP_IMAGE_DATA)obj;

                Marshal.Copy(pInfos.pbyImage, image, 0, pInfos.dwWidth * pInfos.dwHeight);
                FPutils.ImgBufferToBmpBuffer(image, pInfos.dwWidth, pInfos.dwHeight, bmp);

                using (MemoryStream ms = new MemoryStream(bmp, true))
                {
                    var imageSource = new BitmapImage();
                    imageSource.BeginInit();
                    imageSource.StreamSource = ms;
                    imageSource.EndInit();

                    ImageProduced?.Invoke(this, new BiometricImageEventArgs
                    {
                        Image = imageSource
                    });
                }
            }
        }

        public bool ConnectToDevice()
        {
            return FPutils.FPModule_OpenDevice() == FPutils.FP_SUCCESS;
        }

        public DeviceInfo GetDeviceInfo()
        {
            byte[] info = new byte[64];
            // this mutates info
            bool success = FPutils.FPModule_GetDeviceInfo(info) == FPutils.FP_SUCCESS;

            return new DeviceInfo
            {
                IsConnected = success,
                Message = success ? Encoding.Default.GetString(info) : "Error connecting to device"
            };
        }

        public async Task<EnrolmentResult> Enrol()
        {
            // byte array with enrolment results
            byte[] data = new byte[FPutils.FP_FTP_MAX];
            byte[] tempArray = new byte[FPutils.FP_FTP_MAX * 1000];
            int nTemp = 0;
            int quality = 0;

            // set the number of times a fingerprint must be captured for enrolment
            FPutils.FPModule_SetCollectTimes(3);

            if (FPutils.FPModule_FpEnroll(data) != FPutils.FP_SUCCESS)
            {
                return new EnrolmentResult
                {
                    Result = Enums.EnrolmentResultType.Timeout,
                    Quality = quality, // 0
                    Payload = "Problem with device",
                    Manufacturer = "Hikvision"
                };
            }

            Buffer.BlockCopy(data, 0, tempArray, nTemp * FPutils.FP_FTP_MAX, FPutils.FP_FTP_MAX);
            quality = FPutils.FPModule_GetQuality(data);

            if (quality < 70)
            {
                return new EnrolmentResult
                {
                    Result = Enums.EnrolmentResultType.LowQuality,
                    Quality = quality,
                    Payload = "Fingerprint quality too low",
                    Manufacturer = "Hikvision"
                };
            }

            string fingerprintData = Convert.ToBase64String(data);

            return new EnrolmentResult
            {
                Result = Enums.EnrolmentResultType.Success,
                Quality = quality,
                Payload = fingerprintData,
                Manufacturer = "Hikvision"
            };
        }
    }
}
