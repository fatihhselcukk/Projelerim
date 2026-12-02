using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	[Serializable]
	public class OCR
	{
		public StringBuilder ResultString = new StringBuilder();

		public int acceptenceLevel = 70;

		public int numberOfPatternFind;

		public ROI roi;

		public string ocrPath = "";

		public string patternFileName;

		public PointF[] edgePoints;

		public PointF centerPoint;

		public double result;

		public string name;

		private double center_x;

		private double center_y;

		public PointF[] points;

		public bool isPatternNeedUpdate;

		public CamInfo whichCamera;

		public bool useHdrImage;

		public int CHAR_CELL_SIZE_X = 19;

		public int CHAR_CELL_SIZE_Y = 30;

		public int CHAR_OFFSET_X = 2;

		public int CHAR_OFFSET_Y = 2;

		public int CHAR_SIZE_X = 17;

		public int CHAR_SIZE_Y = 28;

		public int CHAR_THICKNESS = 3;

		public int CHAR_SIZE_Y_STEP = 25;

		public int MAX_CHARACTER = 25;

		public double DefineOCR(Image<Gray, byte> image)
		{
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_ID FontContextOcrIdPtr = MIL.M_NULL;
			MIL_ID ResultOcrIdPtr = MIL.M_NULL;
			int ResultPtr = 0;
			double num = 0.0;
			m_NULL = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
			MIL.MocrAllocFont(StartMeasurement.MilSystem, 268435456L, MAX_CHARACTER, CHAR_CELL_SIZE_X, CHAR_CELL_SIZE_Y, CHAR_OFFSET_X, CHAR_OFFSET_Y, CHAR_SIZE_X, CHAR_SIZE_Y, CHAR_THICKNESS, MAX_CHARACTER, 256L, ref FontContextOcrIdPtr);
			MIL.MocrAllocResult(StartMeasurement.MilSystem, 268435456L, ref ResultOcrIdPtr);
			MIL.MocrPreprocess(FontContextOcrIdPtr, 268435456L);
			MIL.MocrReadString(m_NULL, FontContextOcrIdPtr, ResultOcrIdPtr);
			MIL.MocrGetResult(ResultOcrIdPtr, 549755813962L, ref ResultPtr);
			numberOfPatternFind = ResultPtr;
			if (ResultPtr >= 1)
			{
				if (!Directory.Exists("Database/Temp"))
				{
					Directory.CreateDirectory("Database/Temp");
				}
				MIL.MocrSaveFont("Database/Temp/ocr" + name + ".MFO", FontContextOcrIdPtr, 268435456);
				ocrPath = "Database/Temp/ocr" + name + ".MFO";
				MIL.MocrFree(ResultOcrIdPtr);
				MIL.MocrFree(FontContextOcrIdPtr);
				MIL.MbufFree(m_NULL);
				return num;
			}
			MessageBox.Show("Hiç Bir eşleşme Bulunamadı ! \n, Lütfen ROI alanını uniqe olarak seçim yapınız.");
			return 0.0;
		}

		public double RunOCR(Image<Gray, byte> image)
		{
			MIL_ID FontContextOcrIdPtr = MIL.M_NULL;
			MIL_ID ResultOcrIdPtr = MIL.M_NULL;
			MIL_ID m_NULL = MIL.M_NULL;
			int ResultPtr = 0;
			double num = 0.0;
			if (File.Exists("Database/" + DahsBoardForm.reff.referenceName + name + ".MFO"))
			{
				MIL.MocrRestoreFont("Database/" + DahsBoardForm.reff.referenceName + name + ".MFO", StartMeasurement.MilSystem, 268435456, ref FontContextOcrIdPtr);
				MIL.MocrAllocResult(StartMeasurement.MilSystem, 268435456L, ref ResultOcrIdPtr);
				m_NULL = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
				MIL.MocrPreprocess(FontContextOcrIdPtr, 268435456L);
				MIL.MocrReadString(m_NULL, FontContextOcrIdPtr, ResultOcrIdPtr);
				MIL.MocrGetResult(ResultOcrIdPtr, 549755813962L, ref ResultPtr);
				if (ResultPtr < 1)
				{
					UpdateErrorInfo.ShowOnRunInfo("Hiç Bir eşleşme Bulunamadı ! \n, Lütfen ROI alanını uniqe olarak seçim yapınız.", clearBeforeText: false, isFault: false);
					return 0.0;
				}
				MIL.MocrFree(ResultOcrIdPtr);
				MIL.MocrFree(FontContextOcrIdPtr);
				MIL.MbufFree(m_NULL);
				return num;
			}
			return 0.0;
		}
	}
}
