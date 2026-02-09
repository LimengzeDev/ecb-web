using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000023 RID: 35
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class UserPreferenceChangedEventArgs : EventArgs
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0000F394 File Offset: 0x0000D594
		public UserPreferenceChangedEventArgs(UserPreferenceCategory category)
		{
			this.category = category;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000F3A3 File Offset: 0x0000D5A3
		public UserPreferenceCategory Category
		{
			get
			{
				return this.category;
			}
		}

		// Token: 0x0400038C RID: 908
		private readonly UserPreferenceCategory category;
	}
}
