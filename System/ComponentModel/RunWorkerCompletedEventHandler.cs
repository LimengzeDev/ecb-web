using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005A7 RID: 1447
	// (Invoke) Token: 0x06003603 RID: 13827
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void RunWorkerCompletedEventHandler(object sender, RunWorkerCompletedEventArgs e);
}
