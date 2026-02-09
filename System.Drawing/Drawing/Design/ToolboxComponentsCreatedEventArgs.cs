using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Drawing.Design
{
	// Token: 0x0200007B RID: 123
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ToolboxComponentsCreatedEventArgs : EventArgs
	{
		// Token: 0x0600086A RID: 2154 RVA: 0x00020E0D File Offset: 0x0001F00D
		public ToolboxComponentsCreatedEventArgs(IComponent[] components)
		{
			this.comps = components;
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00020E1C File Offset: 0x0001F01C
		public IComponent[] Components
		{
			get
			{
				return (IComponent[])this.comps.Clone();
			}
		}

		// Token: 0x0400070B RID: 1803
		private readonly IComponent[] comps;
	}
}
