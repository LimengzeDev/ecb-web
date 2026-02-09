using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x0200008E RID: 142
	public interface IApplicationSettingsProvider
	{
		// Token: 0x06000564 RID: 1380
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property);

		// Token: 0x06000565 RID: 1381
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		void Reset(SettingsContext context);

		// Token: 0x06000566 RID: 1382
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		void Upgrade(SettingsContext context, SettingsPropertyCollection properties);
	}
}
