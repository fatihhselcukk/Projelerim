using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace SiLite
{
	[Serializable]
	public class Interpolation
	{
		public static Interpolation inter;

		public List<Layer> layers = new List<Layer>();

		public static Interpolation CreateAsSingleton()
		{
			if (inter == null)
			{
				inter = new Interpolation();
			}
			return inter;
		}

		public static void SaveConfigurations()
		{
			IFormatter formatter = new BinaryFormatter();
			using (Stream serializationStream = new FileStream("Interpolation.data", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, inter);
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
			if (!File.Exists("Interpolation.data"))
			{
				return;
			}
			using (Stream stream = new FileStream("Interpolation.data", FileMode.Open, FileAccess.ReadWrite))
			{
				try
				{
					if (stream.Length > 0)
					{
						inter = (Interpolation)formatter.Deserialize(stream);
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
