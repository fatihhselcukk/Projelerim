using System.ServiceModel;

namespace SiLite
{
	[ServiceContract]
	public interface IEasyRotService
	{
		[OperationContract]
		void CallProgram(int malzemeID, int user);

		[OperationContract]
		void NewProgram(int malzemeID, int personelID, int user);

		[OperationContract]
		double[][] GetMeasResults();

		[OperationContract]
		void EditProgram(int malzemeID, int personelID, int user);

		[OperationContract]
		void CheckUserRights(int user);
	}
}
