using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;

namespace SiLite
{
	internal class ExportData
	{
		public void Export(List<double> halat1Farklar, List<double> halat2Farklar)
		{
			Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
			if (application == null)
			{
				MessageBox.Show("Excel Bilgisayarda Mevcut Değil");
				return;
			}
			object value = Missing.Value;
			Workbook workbook = application.Workbooks.Add(value);
			Worksheet worksheet = (Worksheet)(dynamic)workbook.Worksheets.get_Item((object)1);
			worksheet.Cells[1, 1] = "Halat 1 Min-Max Fark";
			worksheet.Cells[1, 2] = "Halat 2 Min-Max Fark";
			for (int i = 2; i < halat1Farklar.Count; i++)
			{
				worksheet.Cells[i, 1] = halat1Farklar[i];
				worksheet.Cells[i, 2] = halat2Farklar[i];
			}
			application.Visible = true;
			Marshal.ReleaseComObject(worksheet);
			Marshal.ReleaseComObject(workbook);
			Marshal.ReleaseComObject(application);
		}
	}
}
