using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000548 RID: 1352
	// (Invoke) Token: 0x060032D8 RID: 13016
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void DoWorkEventHandler(object sender, DoWorkEventArgs e);
}
