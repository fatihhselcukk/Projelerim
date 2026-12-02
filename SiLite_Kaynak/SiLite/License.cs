using System;

namespace SiLite
{
	[Serializable]
	public class License
	{
		private string LicenseOwnerID;

		private string LicenseID;

		public ExpDate expirationDate;

		private enumLicenseTypes licenseType;

		public string getLicenseID => LicenseID;

		public string getLicenseOwnerID => LicenseOwnerID;

		public enumLicenseTypes getLicenseType => licenseType;

		public License(string key, string ownerID, ExpDate date)
		{
			LicenseID = key;
			LicenseOwnerID = ownerID;
			expirationDate = date;
		}
	}
}
