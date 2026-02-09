using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000520 RID: 1312
	// (Invoke) Token: 0x060031C9 RID: 12745
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void CancelEventHandler(object sender, CancelEventArgs e);
}
