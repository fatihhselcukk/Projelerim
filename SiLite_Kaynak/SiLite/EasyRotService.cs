using System;
using System.Windows.Forms;

namespace SiLite
{
	public class EasyRotService : IEasyRotService
	{
		public void CallProgram(int malzemeID, int user)
		{
			Program.userRightsArg = user;
			if (Form1.form1 != null)
			{
				Form1.form1.SetUserRights(user);
			}
			DahsBoardForm.dashBoardForm.CallMeasProgram(malzemeID.ToString());
		}

		public void EditProgram(int malzemeID, int personelID, int user)
		{
			Program.userRightsArg = user;
			if (Form1.form1 != null)
			{
				Form1.form1.SetUserRights(user);
			}
			DahsBoardForm.dashBoardForm.PassToEditRefProgrammingOverSQL(malzemeID, personelID);
		}

		public void CheckUserRights(int user)
		{
			Program.userRightsArg = user;
			if (Form1.form1 != null)
			{
				Form1.form1.SetUserRights(user);
			}
		}

		public double[][] GetMeasResults()
		{
			return new double[0][];
		}

		public void NewProgram(int malzemeID, int personelID, int user)
		{
			Program.userRightsArg = user;
			if (Form1.form1 != null)
			{
				Form1.form1.SetUserRights(user);
			}
			string text = "";
			try
			{
				text = Convert.ToString(funcs._scalarQuery(funcs._queryMalzemeKod(malzemeID.ToString())));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				return;
			}
			try
			{
				NewReferenceForm.dtToleranceTable = funcs._dtDoldur(funcs._queryOlcuKontrolList(malzemeID));
				NewReferenceForm.dtToleranceTableTemp = funcs._dtDoldur(funcs._queryOlcuKontrolList(malzemeID));
			}
			catch (Exception ex2)
			{
				MessageBox.Show(ex2.Message);
				return;
			}
			if (DahsBoardForm.dashBoardForm != null)
			{
				DahsBoardForm.dashBoardForm.PassToNewRefProgramming(text, malzemeID, personelID);
			}
		}
	}
}
