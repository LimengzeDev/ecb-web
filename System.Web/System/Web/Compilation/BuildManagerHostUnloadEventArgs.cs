using System;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x0200082A RID: 2090
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class BuildManagerHostUnloadEventArgs : EventArgs
	{
		// Token: 0x060063E9 RID: 25577 RVA: 0x0015DE71 File Offset: 0x0015C071
		public BuildManagerHostUnloadEventArgs(ApplicationShutdownReason reason)
		{
			this._reason = reason;
		}

		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x060063EA RID: 25578 RVA: 0x0015DE80 File Offset: 0x0015C080
		public ApplicationShutdownReason Reason
		{
			get
			{
				return this._reason;
			}
		}

		// Token: 0x040033B8 RID: 13240
		private ApplicationShutdownReason _reason;
	}
}
