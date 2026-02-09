using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200050B RID: 1291
	// (Invoke) Token: 0x060030FC RID: 12540
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void AddingNewEventHandler(object sender, AddingNewEventArgs e);
}
