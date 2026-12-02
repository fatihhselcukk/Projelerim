using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace SiLite
{
	internal class funcs
	{
		public static object _scalarQuery(string sorgu, string nullDeger = "-1")
		{
			object obj;
			using (SqlConnection sqlConnection = new SqlConnection(defs._connectionLocal))
			{
				using (SqlCommand sqlCommand = new SqlCommand(sorgu, sqlConnection))
				{
					sqlConnection.Open();
					obj = sqlCommand.ExecuteScalar();
				}
			}
			if (obj == null || obj == DBNull.Value)
			{
				obj = nullDeger;
			}
			return obj;
		}

		public static TransactionScope CreateTransactionScope()
		{
			TransactionOptions transactionOptions = new TransactionOptions
			{
				IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
				Timeout = TransactionManager.MaximumTimeout
			};
			return new TransactionScope(TransactionScopeOption.Required, transactionOptions);
		}

		public static bool _transactionNonQuery(string query)
		{
			try
			{
				using (TransactionScope transactionScope = CreateTransactionScope())
				{
					using (SqlConnection sqlConnection = new SqlConnection(defs._connectionLocal))
					{
						using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
						{
							sqlConnection.Open();
							sqlCommand.ExecuteNonQuery();
						}
					}
					transactionScope.Complete();
					return true;
				}
			}
			catch (TransactionAbortedException ex)
			{
				defs._transactionErrorMessage = ex.Message;
				try
				{
					File.AppendAllText(Application.StartupPath + "\\MesTecErrorLog.txt", DateTime.Now.ToString() + Environment.NewLine + ex.ToString() + Environment.NewLine);
				}
				catch
				{
				}
				return false;
			}
			catch (Exception ex2)
			{
				defs._transactionErrorMessage = ex2.Message;
				try
				{
					File.AppendAllText(Application.StartupPath + "\\MesTecErrorLog.txt", DateTime.Now.ToString() + Environment.NewLine + ex2.ToString() + Environment.NewLine);
				}
				catch
				{
				}
				return false;
			}
		}

		public static DataTable _dtDoldur(string sorgu)
		{
			using (SqlConnection selectConnection = new SqlConnection(defs._connectionLocal))
			{
				using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sorgu, selectConnection))
				{
					using (DataTable dataTable = new DataTable())
					{
						try
						{
							sqlDataAdapter.Fill(dataTable);
						}
						catch (InvalidOperationException ex)
						{
							InvalidOperationException ex2 = ex;
							InvalidOperationException ex3 = ex2;
							Task.Run(() =>
							{
								UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
							});
						}
						return dataTable;
					}
				}
			}
		}

		public static string _queryMalzemeID(string malzemeKod)
		{
			return $"Select ID from Malzeme Where Kod = '{malzemeKod}'";
		}

		public static string _queryMalzemeKod(string malzemeKod)
		{
			return $"Select Kod from Malzeme Where ID = {malzemeKod}";
		}

		public static string _queryOlcuKontrolList(int malzemeID)
		{
			return $"Select ID, KontrolAd, Olcu, AltLimit, UstLimit, Aktif from OlcuKontrolGSVView Where MalzemeID = {malzemeID} order by ID ";
		}

		public static string _queryMalzemeProgramInsert(int malzemeID, int personelID)
		{
			return $"Insert into GSV_MalzemeProgram (MalzemeID, ProgramTarih, PersonelID) Values ({malzemeID}, Getdate(), {personelID}) ";
		}

		public static string _queryOlcuProgramInsert(int olcuKontrolID, decimal olcu, decimal altLimit, decimal ustLimit, int personelID)
		{
			return $"Insert into GSV_OlcuProgram (OlcuKontrolID, Olcu, AltLimit, UstLimit, ProgramTarih, PersonelID) Values ({olcuKontrolID}, '{olcu.ToString().Replace(',', '.')}', '{altLimit.ToString().Replace(',', '.')}', '{ustLimit.ToString().Replace(',', '.')}', Getdate(), {personelID}) ";
		}
	}
}
