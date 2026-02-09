using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000012 RID: 18
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class PowerModeChangedEventArgs : EventArgs
	{
		// Token: 0x06000199 RID: 409 RVA: 0x0000D431 File Offset: 0x0000B631
		public PowerModeChangedEventArgs(PowerModes mode)
		{
			this.mode = mode;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000D440 File Offset: 0x0000B640
		public PowerModes Mode
		{
			get
			{
				return this.mode;
			}
		}

		// Token: 0x040002F1 RID: 753
		private readonly PowerModes mode;
	}
}
