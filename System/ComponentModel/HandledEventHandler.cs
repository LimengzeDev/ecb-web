using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000555 RID: 1365
	// (Invoke) Token: 0x0600334F RID: 13135
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void HandledEventHandler(object sender, HandledEventArgs e);
}
