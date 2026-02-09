using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000595 RID: 1429
	// (Invoke) Token: 0x06003516 RID: 13590
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void ProgressChangedEventHandler(object sender, ProgressChangedEventArgs e);
}
