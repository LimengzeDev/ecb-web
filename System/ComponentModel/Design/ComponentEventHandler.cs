using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005CF RID: 1487
	// (Invoke) Token: 0x06003766 RID: 14182
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void ComponentEventHandler(object sender, ComponentEventArgs e);
}
