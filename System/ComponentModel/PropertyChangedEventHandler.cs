using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000597 RID: 1431
	// (Invoke) Token: 0x0600351C RID: 13596
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void PropertyChangedEventHandler(object sender, PropertyChangedEventArgs e);
}
