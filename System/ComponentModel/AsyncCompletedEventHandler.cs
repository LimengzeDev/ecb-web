using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000510 RID: 1296
	// (Invoke) Token: 0x0600311C RID: 12572
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void AsyncCompletedEventHandler(object sender, AsyncCompletedEventArgs e);
}
