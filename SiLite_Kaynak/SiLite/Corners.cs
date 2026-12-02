using System;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace SiLite
{
	[Serializable]
	public class Corners
	{
		public static Corners corners;

		public PointF[][] imageCornersL;

		public PointF[][] imageCornersR;

		public Corners(PointF[][] PointsL, PointF[][] PointsR)
		{
			imageCornersL = PointsL;
			imageCornersR = PointsR;
			corners = this;
		}

		public static void ReadConfigurations()
		{
			IFormatter formatter = new BinaryFormatter();
			if (!File.Exists("Corners.dat"))
			{
				return;
			}
			using (Stream stream = new FileStream("Corners.dat", FileMode.Open, FileAccess.ReadWrite))
			{
				try
				{
					if (stream.Length > 0)
					{
						corners = (Corners)formatter.Deserialize(stream);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		public static void SaveConfigurations(string name)
		{
			IFormatter formatter = new BinaryFormatter();
			using (Stream serializationStream = new FileStream(name, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, corners);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}
	}
}
