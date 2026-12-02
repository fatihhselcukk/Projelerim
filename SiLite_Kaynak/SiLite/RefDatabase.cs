using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace SiLite
{
	[Serializable]
	public class RefDatabase
	{
		public static RefDatabase dataBase;

		public List<Reference> listReferences = new List<Reference>();

		private string[] refFiles;

		public static RefDatabase CreateAsSingleton()
		{
			if (dataBase == null)
			{
				dataBase = new RefDatabase();
			}
			return dataBase;
		}

		public void ReadReferences()
		{
			ReadReferenceFiles();
			DeserializeReferenceFiles();
		}

		public void RemoveReference(Reference reff)
		{
			try
			{
				File.Delete("Database/" + reff.referenceID + ".ref");
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		public void AddDatabase(Reference reff)
		{
			listReferences.Add(reff);
		}

		private void ReadReferenceFiles()
		{
			try
			{
				refFiles = Directory.GetFiles("Database/", "*.ref").Select(Path.GetFileName).ToArray();
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		private void DeserializeReferenceFiles()
		{
			if (refFiles == null || refFiles.Length == 0)
			{
				return;
			}
			string[] array = refFiles;
			foreach (string text in array)
			{
				IFormatter formatter = new BinaryFormatter();
				if (!File.Exists("Database/" + text))
				{
					continue;
				}
				using (Stream stream = new FileStream("Database/" + text, FileMode.Open, FileAccess.ReadWrite))
				{
					try
					{
						if (stream.Length > 0)
						{
							AddDatabase((Reference)formatter.Deserialize(stream));
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
	}
}
