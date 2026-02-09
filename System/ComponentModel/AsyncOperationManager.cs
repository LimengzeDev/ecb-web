using System;
using System.Security.Permissions;
using System.Threading;

namespace System.ComponentModel
{
	// Token: 0x02000512 RID: 1298
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public static class AsyncOperationManager
	{
		// Token: 0x0600312A RID: 12586 RVA: 0x000DE4F6 File Offset: 0x000DC6F6
		[__DynamicallyInvokable]
		public static AsyncOperation CreateOperation(object userSuppliedState)
		{
			return AsyncOperation.CreateOperation(userSuppliedState, AsyncOperationManager.SynchronizationContext);
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x000DE503 File Offset: 0x000DC703
		// (set) Token: 0x0600312C RID: 12588 RVA: 0x000DE51B File Offset: 0x000DC71B
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[__DynamicallyInvokable]
		public static SynchronizationContext SynchronizationContext
		{
			[__DynamicallyInvokable]
			get
			{
				if (SynchronizationContext.Current == null)
				{
					SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
				}
				return SynchronizationContext.Current;
			}
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			set
			{
				SynchronizationContext.SetSynchronizationContext(value);
			}
		}
	}
}
