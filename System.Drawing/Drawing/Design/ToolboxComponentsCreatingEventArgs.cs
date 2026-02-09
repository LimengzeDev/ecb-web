using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Drawing.Design
{
	// Token: 0x0200007D RID: 125
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ToolboxComponentsCreatingEventArgs : EventArgs
	{
		// Token: 0x06000870 RID: 2160 RVA: 0x00020E2E File Offset: 0x0001F02E
		public ToolboxComponentsCreatingEventArgs(IDesignerHost host)
		{
			this.host = host;
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00020E3D File Offset: 0x0001F03D
		public IDesignerHost DesignerHost
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x0400070C RID: 1804
		private readonly IDesignerHost host;
	}
}
