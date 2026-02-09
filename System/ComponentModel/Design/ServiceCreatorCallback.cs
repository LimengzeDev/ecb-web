using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005FC RID: 1532
	// (Invoke) Token: 0x06003868 RID: 14440
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate object ServiceCreatorCallback(IServiceContainer container, Type serviceType);
}
