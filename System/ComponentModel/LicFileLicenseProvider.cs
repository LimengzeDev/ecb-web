using System;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000581 RID: 1409
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class LicFileLicenseProvider : LicenseProvider
	{
		// Token: 0x06003414 RID: 13332 RVA: 0x000E3EF2 File Offset: 0x000E20F2
		protected virtual bool IsKeyValid(string key, Type type)
		{
			return key != null && key.StartsWith(this.GetKey(type));
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000E3F06 File Offset: 0x000E2106
		protected virtual string GetKey(Type type)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} is a licensed component.", new object[]
			{
				type.FullName
			});
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x000E3F28 File Offset: 0x000E2128
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			LicFileLicenseProvider.LicFileLicense licFileLicense = null;
			if (context != null)
			{
				if (context.UsageMode == LicenseUsageMode.Runtime)
				{
					string savedLicenseKey = context.GetSavedLicenseKey(type, null);
					if (savedLicenseKey != null && this.IsKeyValid(savedLicenseKey, type))
					{
						licFileLicense = new LicFileLicenseProvider.LicFileLicense(this, savedLicenseKey);
					}
				}
				if (licFileLicense == null)
				{
					string text = null;
					if (context != null)
					{
						ITypeResolutionService typeResolutionService = (ITypeResolutionService)context.GetService(typeof(ITypeResolutionService));
						if (typeResolutionService != null)
						{
							text = typeResolutionService.GetPathOfAssembly(type.Assembly.GetName());
						}
					}
					if (text == null)
					{
						text = type.Module.FullyQualifiedName;
					}
					string directoryName = Path.GetDirectoryName(text);
					string path = directoryName + "\\" + type.FullName + ".lic";
					if (File.Exists(path))
					{
						Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
						StreamReader streamReader = new StreamReader(stream);
						string key = streamReader.ReadLine();
						streamReader.Close();
						if (this.IsKeyValid(key, type))
						{
							licFileLicense = new LicFileLicenseProvider.LicFileLicense(this, this.GetKey(type));
						}
					}
					if (licFileLicense != null)
					{
						context.SetSavedLicenseKey(type, licFileLicense.LicenseKey);
					}
				}
			}
			return licFileLicense;
		}

		// Token: 0x02000892 RID: 2194
		private class LicFileLicense : License
		{
			// Token: 0x06004575 RID: 17781 RVA: 0x0012228B File Offset: 0x0012048B
			public LicFileLicense(LicFileLicenseProvider owner, string key)
			{
				this.owner = owner;
				this.key = key;
			}

			// Token: 0x17000FB3 RID: 4019
			// (get) Token: 0x06004576 RID: 17782 RVA: 0x001222A1 File Offset: 0x001204A1
			public override string LicenseKey
			{
				get
				{
					return this.key;
				}
			}

			// Token: 0x06004577 RID: 17783 RVA: 0x001222A9 File Offset: 0x001204A9
			public override void Dispose()
			{
				GC.SuppressFinalize(this);
			}

			// Token: 0x040037B2 RID: 14258
			private LicFileLicenseProvider owner;

			// Token: 0x040037B3 RID: 14259
			private string key;
		}
	}
}
