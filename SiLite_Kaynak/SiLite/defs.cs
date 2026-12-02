using System.Configuration;

namespace SiLite
{
	internal class defs
	{
		public static string _connectionLocal = ConfigurationManager.ConnectionStrings["connectionLocal"].ConnectionString;

		public static string _transactionErrorMessage;
	}
}
