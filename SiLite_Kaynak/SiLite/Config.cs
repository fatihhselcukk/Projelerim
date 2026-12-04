using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace SiLite
{
	[Serializable]
	internal class Config
	{
		public static Config conf;

		public int milPeakWidthDelta;

		public int milPeakWidthNominal;

		public int milMinContrast;

		public string cuPortName;

		public string cuBaudRate;

		public int softLimNeg;

		public int softLimPos;

		public uint measurementSpeed;

		public bool linearPositioning;

		public bool angularPositioning;

		public float chessBoardSquareSize;

		public float chessBoardWidth;

		public float chessBoardHeight;

		public string lastCalibrationDate;

		public float cameraAxisMisAlignment;

		public double pixelToWorldCoeffficient;

		public string measResolution;

		public int measRound;

		public bool wcfStatus;

		public int servicePort;

		public float defaultEdgeStrength;

		public float sphereTolerance;

		public int measDelay;

		public string scalePortName;

		public string scaleBaudrate;

		public int noiseFilterLimit;

		public double rotaryPulseDeg;

		public double calibExpTime;

		public double calibShortExpTime;

		public double autoCalPosX;

		public double autoCalPosY;

		public double autoCalPosZ;

		public double axisRotateAngle;

		public bool warpAutoEnable;

		public double laserOffsetVal;

		public double calibSphereDiameter;

		public int cAxisReductionRatio;

		public int loadPartPos;

		public bool offlineMode;

		public bool debugMode;

		public double sphereCenterPointX;

		public double sphereCenterPointY;

		public double laserOffsetXMinus45;

		public double laserOffsetYMinus45;

		public double laserOffsetX45;

		public double laserOffsetY45;

		public bool autoCloseFormAlignResults;

		public bool eliminateFilters;

		public string profinetPlcType;

		public int profinetReadCycleTime;

		public string profinetIpAdress;

		public int profinetRack;

		public int profinetSlot;

		public bool profinetEnabled;

		public double maxXValueInWorld;

		public double maxYValueInWorld;

		public double angleCoefficient;

		public double diaCoefficient;

		public double lengthCoefficient;

		public int peakLocatorEdgeSize;

		public string scanDirection;

		public string[] CameraCalibrations = new string[2];

		public double disparityCoeff;

		public int modelSearchOffset;

		public bool hdrImageEnable;

		// Varsayılan HDR: 5 poz, 0.0025 s -> 0.04 s (her adım 2 kat; normal pozlama 0.01 s ortada)
		public int hdrImageSize = 5;

		public double hdrLowExposure = 0.0025;

		public double hdrHighExposure = 0.04;

		public float expTimeProjector;

		public float expTimeLaser;

		public float circleMarkerInnerOuterOffset;

		public double hdrPixelCoeff;

		public bool autoLoadRef;

		public string saveImagePath;

		public int nokCounter;

		public int profinetReadyToSendWaitTime = 300;

		public bool saveResultsToXML;

		public int image_counter;

		public bool exitWhenNOK;

		public List<CamInfo> cameraInfos;

		public int laserWarmingTime;

		public bool whenMeasFinishedShowImage;

		// 0..1 arası oran (yalnız MIL HDR birleştirmesi kullanır; OpenCV yolu kullanmaz)
		public double hdrFusionCoverage = 0.5;

		public bool dlServerEnabled;

		public static Config CreateAsSingleton()
		{
			if (conf == null)
			{
				conf = new Config();
			}
			return conf;
		}

		public static void SaveConfigurations()
		{
			IFormatter formatter = new BinaryFormatter();
			using (Stream serializationStream = new FileStream("Config.cfg", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, conf);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		public static void ReadConfigurations()
		{
			IFormatter formatter = new BinaryFormatter();
			if (!File.Exists("Config.cfg"))
			{
				return;
			}
			using (Stream stream = new FileStream("Config.cfg", FileMode.Open, FileAccess.ReadWrite))
			{
				try
				{
					if (stream.Length > 0)
					{
						conf = (Config)formatter.Deserialize(stream);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}
	}
}
