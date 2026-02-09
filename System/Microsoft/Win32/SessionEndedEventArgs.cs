using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000016 RID: 22
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SessionEndedEventArgs : EventArgs
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x0000D498 File Offset: 0x0000B698
		public SessionEndedEventArgs(SessionEndReasons reason)
		{
			this.reason = reason;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000D4A7 File Offset: 0x0000B6A7
		public SessionEndReasons Reason
		{
			get
			{
				return this.reason;
			}
		}

		// Token: 0x04000300 RID: 768
		private readonly SessionEndReasons reason;
	}
}
