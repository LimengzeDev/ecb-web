using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005CE RID: 1486
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ComponentEventArgs : EventArgs
	{
		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06003763 RID: 14179 RVA: 0x000EF971 File Offset: 0x000EDB71
		public virtual IComponent Component
		{
			get
			{
				return this.component;
			}
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000EF979 File Offset: 0x000EDB79
		public ComponentEventArgs(IComponent component)
		{
			this.component = component;
		}

		// Token: 0x04002AD1 RID: 10961
		private IComponent component;
	}
}
