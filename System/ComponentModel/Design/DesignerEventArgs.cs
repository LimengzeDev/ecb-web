using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005DC RID: 1500
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerEventArgs : EventArgs
	{
		// Token: 0x060037BB RID: 14267 RVA: 0x000F0396 File Offset: 0x000EE596
		public DesignerEventArgs(IDesignerHost host)
		{
			this.host = host;
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060037BC RID: 14268 RVA: 0x000F03A5 File Offset: 0x000EE5A5
		public IDesignerHost Designer
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x04002AE1 RID: 10977
		private readonly IDesignerHost host;
	}
}
