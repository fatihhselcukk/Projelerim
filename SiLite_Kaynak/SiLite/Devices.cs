using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace SiLite
{
	[Serializable]
	public class Devices
	{
		public static Devices dev;

		public List<Scanner3D> listScanners;

		public List<PiCamera> listPiCameras;

		public static Devices CreateAsSingleton()
		{
			if (dev == null)
			{
				dev = new Devices();
			}
			return dev;
		}

		public bool AddScanner3D(string name_, string ip)
		{
			if (listScanners == null)
			{
				listScanners = new List<Scanner3D>();
			}
			Scanner3D item = new Scanner3D(name_, ip);
			listScanners.Add(item);
			return true;
		}

		public bool AddScanner3D(Scanner3D scanner)
		{
			if (listScanners == null)
			{
				listScanners = new List<Scanner3D>();
			}
			listScanners.Add(scanner);
			return true;
		}

		public bool AddPiCamera(PiCamera piCam)
		{
			if (listPiCameras == null)
			{
				listPiCameras = new List<PiCamera>();
			}
			listPiCameras.Add(piCam);
			return true;
		}

		public static void SaveDevices()
		{
			IFormatter formatter = new BinaryFormatter();
			using (Stream serializationStream = new FileStream("Devices.dev", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, dev);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		public static void ReadDevices()
		{
			IFormatter formatter = new BinaryFormatter();
			if (!File.Exists("Devices.dev"))
			{
				return;
			}
			using (Stream stream = new FileStream("Devices.dev", FileMode.Open, FileAccess.ReadWrite))
			{
				try
				{
					if (stream.Length > 0)
					{
						dev = (Devices)formatter.Deserialize(stream);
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
