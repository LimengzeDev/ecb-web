using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000025 RID: 37
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class UserPreferenceChangingEventArgs : EventArgs
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0000F3AB File Offset: 0x0000D5AB
		public UserPreferenceChangingEventArgs(UserPreferenceCategory category)
		{
			this.category = category;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000F3BA File Offset: 0x0000D5BA
		public UserPreferenceCategory Category
		{
			get
			{
				return this.category;
			}
		}

		// Token: 0x0400038D RID: 909
		private readonly UserPreferenceCategory category;
	}
}
