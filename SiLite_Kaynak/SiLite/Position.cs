using System;

namespace SiLite
{
	[Serializable]
	public class Position : IDisposable
	{
		public double xPosition;

		public double zPosition;

		public double yPosition;

		public bool yPosEnable;

		~Position()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}
	}
}
