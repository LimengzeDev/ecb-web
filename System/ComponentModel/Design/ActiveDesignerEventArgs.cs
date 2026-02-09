using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005C6 RID: 1478
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ActiveDesignerEventArgs : EventArgs
	{
		// Token: 0x06003740 RID: 14144 RVA: 0x000EF7C0 File Offset: 0x000ED9C0
		public ActiveDesignerEventArgs(IDesignerHost oldDesigner, IDesignerHost newDesigner)
		{
			this.oldDesigner = oldDesigner;
			this.newDesigner = newDesigner;
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x000EF7D6 File Offset: 0x000ED9D6
		public IDesignerHost OldDesigner
		{
			get
			{
				return this.oldDesigner;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06003742 RID: 14146 RVA: 0x000EF7DE File Offset: 0x000ED9DE
		public IDesignerHost NewDesigner
		{
			get
			{
				return this.newDesigner;
			}
		}

		// Token: 0x04002AC6 RID: 10950
		private readonly IDesignerHost oldDesigner;

		// Token: 0x04002AC7 RID: 10951
		private readonly IDesignerHost newDesigner;
	}
}
