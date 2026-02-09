using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000525 RID: 1317
	// (Invoke) Token: 0x060031E9 RID: 12777
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void CollectionChangeEventHandler(object sender, CollectionChangeEventArgs e);
}
