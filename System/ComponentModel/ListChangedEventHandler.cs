using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000584 RID: 1412
	// (Invoke) Token: 0x06003428 RID: 13352
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void ListChangedEventHandler(object sender, ListChangedEventArgs e);
}
