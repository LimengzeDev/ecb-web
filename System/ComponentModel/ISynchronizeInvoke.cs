using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000577 RID: 1399
	public interface ISynchronizeInvoke
	{
		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060033DB RID: 13275
		bool InvokeRequired { get; }

		// Token: 0x060033DC RID: 13276
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
		IAsyncResult BeginInvoke(Delegate method, object[] args);

		// Token: 0x060033DD RID: 13277
		object EndInvoke(IAsyncResult result);

		// Token: 0x060033DE RID: 13278
		object Invoke(Delegate method, object[] args);
	}
}
