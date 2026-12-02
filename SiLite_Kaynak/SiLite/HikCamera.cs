using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using Emgu.CV;
using Emgu.CV.Structure;
using MvCameraControl;
using Newtonsoft.Json.Linq;

namespace SiLite
{
    /// <summary>
    /// Hikrobot (Hikvision machine vision) GigE camera driven through the MVS SDK.
    /// It derives from PiCamera so it can be selected and used anywhere a Pi camera
    /// is used (pattern, data matrix, measurement, live view). The camera runs in
    /// software-trigger mode; every TriggerCapture fires one exposure and waits for
    /// that frame. It has no built-in light, so the light colour arguments are ignored.
    /// </summary>
    [Serializable]
    public class HikCamera : PiCamera
    {
        public string SerialNumber = "";

        public string ModelName = "";

        public int GrabTimeoutMs = 3000;

        [NonSerialized]
        private IDevice _device;

        [NonSerialized]
        private object _devLock;

        [NonSerialized]
        private volatile bool _hikLive;

        [NonSerialized]
        private Thread _liveThread;

        [NonSerialized]
        private float _appliedExposure = -1f;

        private static readonly object SdkLock = new object();

        private static bool _sdkReady;

        private const uint LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR = 0x00000100;

        private const uint LOAD_LIBRARY_SEARCH_DEFAULT_DIRS = 0x00001000;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

        public HikCamera(string name, string ip)
            : base(name, ip)
        {
            width = 3072;
            height = 2048;
            exposureTime = 20000.0;
        }

        public HikCamera()
        {
        }

        private object DevLock
        {
            get
            {
                if (_devLock == null)
                {
                    Interlocked.CompareExchange(ref _devLock, new object(), null);
                }
                return _devLock;
            }
        }

        public override bool IsLiveStreaming => _hikLive;

        // ---------------------------------------------------------------- PiCamera overrides

        public override Image TriggerCapture(string camera = "MAIN_CAM", uint exposureUs = 9000u, bool jpeg = true, int jpegQuality = 90, int r = 255, int g = 255, int b = 255)
        {
            Image<Gray, byte> img = GrabOne(exposureUs);
            if (img == null)
            {
                return null;
            }
            Bitmap bmp = img.ToBitmap();
            SetCachedImage(img);
            return bmp;
        }

        public override Image GetImage(string camera = "MAIN_CAM", uint exposureUs = 9000u, bool jpeg = true, int jpegQuality = 90)
        {
            return TriggerCapture(camera, exposureUs, jpeg, jpegQuality);
        }

        public override bool SetCapture(uint exposureUs, bool hdrEnable, float hdrBrightness = 0f, float hdrContrast = 1f, bool jpeg = true, int jpegQuality = 90)
        {
            HdrEnable = hdrEnable;
            HdrBrightness = hdrBrightness;
            HdrContrast = hdrContrast;
            lock (DevLock)
            {
                if (!EnsureOpen())
                {
                    return false;
                }
                return ApplyExposure(exposureUs);
            }
        }

        public override bool SetLight(int r, int g, int b)
        {
            return true;
        }

        public override JObject GetStatus()
        {
            lock (DevLock)
            {
                bool ok = EnsureOpen();
                isDeviceOnline = ok;
                return new JObject
                {
                    ["status"] = ok ? "ok" : "error",
                    ["state"] = ok ? "READY" : "ERROR",
                    ["model"] = ModelName ?? "",
                    ["serial"] = SerialNumber ?? "",
                    ["ip"] = Ip ?? ""
                };
            }
        }

        public override bool RestartService()
        {
            Log("[" + Name + "] Hikrobot kamera yeniden bağlanıyor...", fault: false);
            lock (DevLock)
            {
                CloseDevice();
                bool ok = EnsureOpen();
                Log("[" + Name + "] " + (ok ? "Kamera hazır." : "Kamera bağlanamadı."), fault: !ok);
                return ok;
            }
        }

        public override bool StartLive(uint exposureUs = 0u, int jpegQuality = 80)
        {
            if (_hikLive)
            {
                return true;
            }
            if (exposureUs != 0)
            {
                exposureTime = exposureUs;
            }
            _hikLive = true;
            _liveThread = new Thread(LiveLoop)
            {
                IsBackground = true,
                Name = "HikLive-" + Name
            };
            _liveThread.Start();
            return true;
        }

        public override void StopLive()
        {
            _hikLive = false;
            Thread t = _liveThread;
            _liveThread = null;
            if (t != null && t != Thread.CurrentThread)
            {
                t.Join(3000);
            }
        }

        // ---------------------------------------------------------------- acquisition

        private void LiveLoop()
        {
            while (_hikLive)
            {
                Image<Gray, byte> img = GrabOne((uint)Math.Max(1.0, exposureTime), quiet: true);
                if (img != null)
                {
                    SetCachedImage(img);
                    Thread.Sleep(15);
                }
                else
                {
                    Thread.Sleep(500);
                }
            }
        }

        private Image<Gray, byte> GrabOne(uint exposureUs, bool quiet = false)
        {
            lock (DevLock)
            {
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    if (!EnsureOpen(quiet))
                    {
                        return null;
                    }
                    try
                    {
                        if (exposureUs != 0)
                        {
                            ApplyExposure(exposureUs);
                        }
                        _device.StreamGrabber.ClearImageBuffer();
                        Check(_device.Parameters.SetCommandValue("TriggerSoftware"), "TriggerSoftware");
                        uint timeout = (uint)(GrabTimeoutMs + (int)(Math.Max(0.0, exposureTime) / 1000.0));
                        IFrameOut frame;
                        Check(_device.StreamGrabber.GetImageBuffer(timeout, out frame), "GetImageBuffer");
                        try
                        {
                            return ToGray(frame.Image);
                        }
                        finally
                        {
                            _device.StreamGrabber.FreeImageBuffer(frame);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!quiet || attempt == 1)
                        {
                            Log("[" + Name + "] Hikrobot görüntü alınamadı: " + ex.Message + (attempt == 0 ? " (yeniden bağlanılıyor)" : ""), fault: true);
                        }
                        CloseDevice();
                        isDeviceOnline = false;
                    }
                }
                return null;
            }
        }

        private static Image<Gray, byte> ToGray(MvCameraControl.IImage src)
        {
            int w = (int)src.Width;
            int h = (int)src.Height;
            if (src.PixelType == MvGvspPixelType.PixelType_Gvsp_Mono8)
            {
                byte[] data = src.PixelData;
                if (data != null && data.Length >= w * h)
                {
                    Image<Gray, byte> gray = new Image<Gray, byte>(w, h);
                    int step = gray.MIplImage.WidthStep;
                    IntPtr dst = gray.MIplImage.ImageData;
                    for (int y = 0; y < h; y++)
                    {
                        Marshal.Copy(data, y * w, dst + y * step, w);
                    }
                    return gray;
                }
            }
            using (Bitmap bmp = src.ToBitmap())
            {
                return new Image<Gray, byte>(bmp);
            }
        }

        private bool ApplyExposure(uint exposureUs)
        {
            if (exposureUs == 0 || _device == null)
            {
                return _device != null;
            }
            if (Math.Abs(_appliedExposure - exposureUs) < 0.5f)
            {
                exposureTime = exposureUs;
                return true;
            }
            int ret = _device.Parameters.SetFloatValue("ExposureTime", exposureUs);
            if (ret != MvError.MV_OK)
            {
                Log("[" + Name + "] Pozlama ayarlanamadı (" + exposureUs + " us): " + ErrText(ret), fault: true);
                return false;
            }
            _appliedExposure = exposureUs;
            exposureTime = exposureUs;
            return true;
        }

        // ---------------------------------------------------------------- device lifetime

        private bool EnsureOpen(bool quiet = false)
        {
            if (_device != null && _device.IsConnected)
            {
                return true;
            }
            CloseDevice();
            if (!EnsureSdk(quiet))
            {
                isDeviceOnline = false;
                return false;
            }
            IDevice dev = null;
            try
            {
                dev = DeviceFactory.CreateDeviceByIp(Ip, GetLocalIpFor(Ip));
                if (dev == null)
                {
                    throw new Exception("kamera nesnesi oluşturulamadı");
                }
                int ret = dev.Open();
                if (ret != MvError.MV_OK)
                {
                    throw new Exception("açılamadı: " + ErrText(ret) + ((ret == MvError.MV_E_ACCESS_DENIED) ? " (kamera başka bir programda, örn. MVS'de açık olabilir)" : ""));
                }
                IGigEDevice gige = dev as IGigEDevice;
                if (gige != null)
                {
                    int packetSize;
                    if (gige.GetOptimalPacketSize(out packetSize) == MvError.MV_OK && packetSize > 0)
                    {
                        dev.Parameters.SetIntValue("GevSCPSPacketSize", packetSize);
                    }
                }
                dev.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
                Check(dev.Parameters.SetEnumValueByString("TriggerMode", "On"), "TriggerMode=On");
                Check(dev.Parameters.SetEnumValueByString("TriggerSource", "Software"), "TriggerSource=Software");
                dev.Parameters.SetEnumValueByString("ExposureAuto", "Off");
                IIntValue w;
                IIntValue h;
                if (dev.Parameters.GetIntValue("Width", out w) == MvError.MV_OK)
                {
                    width = (int)w.CurValue;
                }
                if (dev.Parameters.GetIntValue("Height", out h) == MvError.MV_OK)
                {
                    height = (int)h.CurValue;
                }
                SerialNumber = dev.DeviceInfo.SerialNumber;
                ModelName = dev.DeviceInfo.ModelName;
                IStringValue model;
                if (string.IsNullOrEmpty(ModelName) && dev.Parameters.GetStringValue("DeviceModelName", out model) == MvError.MV_OK)
                {
                    ModelName = model.CurValue;
                }
                Check(dev.StreamGrabber.StartGrabbing(), "StartGrabbing");
                _device = dev;
                _appliedExposure = -1f;
                isDeviceOnline = true;
                if (!quiet)
                {
                    Log("[" + Name + "] Hikrobot " + ModelName + " (" + SerialNumber + ") bağlandı: " + Ip, fault: false);
                }
                return true;
            }
            catch (Exception ex)
            {
                if (!quiet)
                {
                    Log("[" + Name + "] Hikrobot kamera (" + Ip + ") " + ex.Message, fault: true);
                }
                ReleaseDevice(dev);
                isDeviceOnline = false;
                return false;
            }
        }

        private void CloseDevice()
        {
            IDevice dev = _device;
            _device = null;
            ReleaseDevice(dev);
        }

        private static void ReleaseDevice(IDevice dev)
        {
            if (dev == null)
            {
                return;
            }
            try
            {
                dev.StreamGrabber?.StopGrabbing();
            }
            catch
            {
            }
            try
            {
                dev.Close();
            }
            catch
            {
            }
            try
            {
                (dev as IDisposable)?.Dispose();
            }
            catch
            {
            }
        }

        private static bool EnsureSdk(bool quiet)
        {
            lock (SdkLock)
            {
                if (_sdkReady)
                {
                    return true;
                }
                string rtDir = FindRuntimeDir();
                if (rtDir == null)
                {
                    if (!quiet)
                    {
                        Log("Hikrobot MVS çalışma zamanı (MvCameraControl.dll) bulunamadı. Hikrobot MVS kurulu olmalı.", fault: true);
                    }
                    return false;
                }
                string path = Environment.GetEnvironmentVariable("PATH") ?? "";
                if (path.IndexOf(rtDir, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    Environment.SetEnvironmentVariable("PATH", rtDir + ";" + path);
                }
                LoadLibraryEx(Path.Combine(rtDir, "MvCameraControl.dll"), IntPtr.Zero, LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | LOAD_LIBRARY_SEARCH_DEFAULT_DIRS);
                int ret = SDKSystem.Initialize();
                if (ret != MvError.MV_OK)
                {
                    if (!quiet)
                    {
                        Log("Hikrobot SDK başlatılamadı: " + ErrText(ret), fault: true);
                    }
                    return false;
                }
                _sdkReady = true;
                return true;
            }
        }

        private static string FindRuntimeDir()
        {
            List<string> candidates = new List<string>();
            foreach (EnvironmentVariableTarget target in new[] { EnvironmentVariableTarget.Process, EnvironmentVariableTarget.Machine })
            {
                foreach (string p in (Environment.GetEnvironmentVariable("PATH", target) ?? "").Split(';'))
                {
                    if (p.IndexOf("MVS", StringComparison.OrdinalIgnoreCase) >= 0 && p.IndexOf("Win64", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        candidates.Add(p.Trim().Trim('"'));
                    }
                }
            }
            candidates.Add(@"C:\Program Files (x86)\Common Files\MVS\Runtime\Win64_x64");
            foreach (string dir in candidates)
            {
                try
                {
                    if (File.Exists(Path.Combine(dir, "MvCameraControl.dll")))
                    {
                        return dir;
                    }
                }
                catch
                {
                }
            }
            return null;
        }

        private static string GetLocalIpFor(string remoteIp)
        {
            try
            {
                using (Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    s.Connect(IPAddress.Parse(remoteIp), 3956);
                    return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
                }
            }
            catch
            {
                return "";
            }
        }

        // ---------------------------------------------------------------- helpers

        private static void Check(int ret, string what)
        {
            if (ret != MvError.MV_OK)
            {
                throw new Exception(what + " başarısız: " + ErrText(ret));
            }
        }

        private static string ErrText(int ret)
        {
            return "0x" + ret.ToString("X8");
        }

        private static void Log(string message, bool fault)
        {
            try
            {
                UpdateErrorInfo.ShowOnRunInfo(message, clearBeforeText: true, isFault: fault);
            }
            catch
            {
            }
        }
    }
}
