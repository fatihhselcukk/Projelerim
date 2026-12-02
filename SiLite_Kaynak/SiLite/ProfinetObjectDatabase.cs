using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace SiLite
{
	[Serializable]
	public class ProfinetObjectDatabase
	{
		public List<ProfinetObject> listProfinetObjects = new List<ProfinetObject>();

		public static ProfinetObjectDatabase db;

		public static ProfinetObjectDatabase CreateAsSingleton()
		{
			if (db == null)
			{
				db = new ProfinetObjectDatabase();
			}
			return db;
		}

		public static void SaveConfigurations()
		{
			IFormatter formatter = new BinaryFormatter();
			using (Stream serializationStream = new FileStream("ProfinetDatabase.dtb", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, db);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		public static void ReadDatabase()
		{
			IFormatter formatter = new BinaryFormatter();
			if (!File.Exists("ProfinetDatabase.dtb"))
			{
				return;
			}
			using (Stream stream = new FileStream("ProfinetDatabase.dtb", FileMode.Open, FileAccess.ReadWrite))
			{
				try
				{
					if (stream.Length > 0)
					{
						db = (ProfinetObjectDatabase)formatter.Deserialize(stream);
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
