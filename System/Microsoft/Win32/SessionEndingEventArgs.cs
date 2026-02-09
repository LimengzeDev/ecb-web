using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000018 RID: 24
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SessionEndingEventArgs : EventArgs
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x0000D4AF File Offset: 0x0000B6AF
		public SessionEndingEventArgs(SessionEndReasons reason)
		{
			this.reason = reason;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000D4BE File Offset: 0x0000B6BE
		// (set) Token: 0x060001BB RID: 443 RVA: 0x0000D4C6 File Offset: 0x0000B6C6
		public bool Cancel
		{
			get
			{
				return this.cancel;
			}
			set
			{
				this.cancel = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000D4CF File Offset: 0x0000B6CF
		public SessionEndReasons Reason
		{
			get
			{
				return this.reason;
			}
		}

		// Token: 0x04000301 RID: 769
		private bool cancel;

		// Token: 0x04000302 RID: 770
		private readonly SessionEndReasons reason;
	}
}
