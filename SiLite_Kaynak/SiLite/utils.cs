using System;
using System.Drawing;
using System.Drawing.Imaging;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	public static class utils
	{
		public static MIL_ID ConvertToMILBuffer(Bitmap Bmp, MIL_ID MilSystem)
		{
			MIL_ID BufIdPtr = MIL.M_NULL;
			_ = (MIL_INT)0;
			IntPtr scan = Bmp.LockBits(new Rectangle(0, 0, Bmp.Width, Bmp.Height), ImageLockMode.ReadWrite, PixelFormat.Format8bppIndexed).Scan0;
			MIL.MbufCreate2d(MilSystem, Bmp.Width, Bmp.Height, 8, 20L, 65536L, 268435456, (ulong)(long)scan, ref BufIdPtr);
			return BufIdPtr;
		}
	}
}
