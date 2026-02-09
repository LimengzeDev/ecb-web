using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005C7 RID: 1479
	// (Invoke) Token: 0x06003744 RID: 14148
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public delegate void ActiveDesignerEventHandler(object sender, ActiveDesignerEventArgs e);
}
