using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200057B RID: 1403
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class LicenseContext : IServiceProvider
	{
		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060033E9 RID: 13289 RVA: 0x000E37D9 File Offset: 0x000E19D9
		public virtual LicenseUsageMode UsageMode
		{
			get
			{
				return LicenseUsageMode.Runtime;
			}
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000E37DC File Offset: 0x000E19DC
		public virtual string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			return null;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000E37DF File Offset: 0x000E19DF
		public virtual object GetService(Type type)
		{
			return null;
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x000E37E2 File Offset: 0x000E19E2
		public virtual void SetSavedLicenseKey(Type type, string key)
		{
		}
	}
}
