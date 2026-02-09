using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200057E RID: 1406
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class LicenseProvider
	{
		// Token: 0x0600340A RID: 13322
		public abstract License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions);
	}
}
