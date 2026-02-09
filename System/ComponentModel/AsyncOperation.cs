using System;
using System.Security.Permissions;
using System.Threading;

namespace System.ComponentModel
{
	// Token: 0x02000511 RID: 1297
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public sealed class AsyncOperation
	{
		// Token: 0x0600311F RID: 12575 RVA: 0x000DE3BC File Offset: 0x000DC5BC
		private AsyncOperation(object userSuppliedState, SynchronizationContext syncContext)
		{
			this.userSuppliedState = userSuppliedState;
			this.syncContext = syncContext;
			this.alreadyCompleted = false;
			this.syncContext.OperationStarted();
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x000DE3E4 File Offset: 0x000DC5E4
		~AsyncOperation()
		{
			if (!this.alreadyCompleted && this.syncContext != null)
			{
				this.syncContext.OperationCompleted();
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06003121 RID: 12577 RVA: 0x000DE428 File Offset: 0x000DC628
		[__DynamicallyInvokable]
		public object UserSuppliedState
		{
			[__DynamicallyInvokable]
			get
			{
				return this.userSuppliedState;
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06003122 RID: 12578 RVA: 0x000DE430 File Offset: 0x000DC630
		[__DynamicallyInvokable]
		public SynchronizationContext SynchronizationContext
		{
			[__DynamicallyInvokable]
			get
			{
				return this.syncContext;
			}
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x000DE438 File Offset: 0x000DC638
		[__DynamicallyInvokable]
		public void Post(SendOrPostCallback d, object arg)
		{
			this.VerifyNotCompleted();
			this.VerifyDelegateNotNull(d);
			this.syncContext.Post(d, arg);
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x000DE454 File Offset: 0x000DC654
		[__DynamicallyInvokable]
		public void PostOperationCompleted(SendOrPostCallback d, object arg)
		{
			this.Post(d, arg);
			this.OperationCompletedCore();
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x000DE464 File Offset: 0x000DC664
		[__DynamicallyInvokable]
		public void OperationCompleted()
		{
			this.VerifyNotCompleted();
			this.OperationCompletedCore();
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x000DE474 File Offset: 0x000DC674
		private void OperationCompletedCore()
		{
			try
			{
				this.syncContext.OperationCompleted();
			}
			finally
			{
				this.alreadyCompleted = true;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x000DE4AC File Offset: 0x000DC6AC
		private void VerifyNotCompleted()
		{
			if (this.alreadyCompleted)
			{
				throw new InvalidOperationException(SR.GetString("Async_OperationAlreadyCompleted"));
			}
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000DE4C6 File Offset: 0x000DC6C6
		private void VerifyDelegateNotNull(SendOrPostCallback d)
		{
			if (d == null)
			{
				throw new ArgumentNullException(SR.GetString("Async_NullDelegate"), "d");
			}
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x000DE4E0 File Offset: 0x000DC6E0
		internal static AsyncOperation CreateOperation(object userSuppliedState, SynchronizationContext syncContext)
		{
			return new AsyncOperation(userSuppliedState, syncContext);
		}

		// Token: 0x040028EC RID: 10476
		private SynchronizationContext syncContext;

		// Token: 0x040028ED RID: 10477
		private object userSuppliedState;

		// Token: 0x040028EE RID: 10478
		private bool alreadyCompleted;
	}
}
