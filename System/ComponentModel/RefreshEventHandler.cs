using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005A4 RID: 1444
	// (Invoke) Token: 0x060035F6 RID: 13814
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void RefreshEventHandler(RefreshEventArgs e);
}
