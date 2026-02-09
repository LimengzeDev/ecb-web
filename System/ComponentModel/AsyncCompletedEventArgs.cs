using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200050F RID: 1295
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class AsyncCompletedEventArgs : EventArgs
	{
		// Token: 0x06003115 RID: 12565 RVA: 0x000DE347 File Offset: 0x000DC547
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public AsyncCompletedEventArgs()
		{
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x000DE34F File Offset: 0x000DC54F
		[__DynamicallyInvokable]
		public AsyncCompletedEventArgs(Exception error, bool cancelled, object userState)
		{
			this.error = error;
			this.cancelled = cancelled;
			this.userState = userState;
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x000DE36C File Offset: 0x000DC56C
		[SRDescription("Async_AsyncEventArgs_Cancelled")]
		[__DynamicallyInvokable]
		public bool Cancelled
		{
			[__DynamicallyInvokable]
			get
			{
				return this.cancelled;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06003118 RID: 12568 RVA: 0x000DE374 File Offset: 0x000DC574
		[SRDescription("Async_AsyncEventArgs_Error")]
		[__DynamicallyInvokable]
		public Exception Error
		{
			[__DynamicallyInvokable]
			get
			{
				return this.error;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06003119 RID: 12569 RVA: 0x000DE37C File Offset: 0x000DC57C
		[SRDescription("Async_AsyncEventArgs_UserState")]
		[__DynamicallyInvokable]
		public object UserState
		{
			[__DynamicallyInvokable]
			get
			{
				return this.userState;
			}
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x000DE384 File Offset: 0x000DC584
		[__DynamicallyInvokable]
		protected void RaiseExceptionIfNecessary()
		{
			if (this.Error != null)
			{
				throw new TargetInvocationException(SR.GetString("Async_ExceptionOccurred"), this.Error);
			}
			if (this.Cancelled)
			{
				throw new InvalidOperationException(SR.GetString("Async_OperationCancelled"));
			}
		}

		// Token: 0x040028E9 RID: 10473
		private readonly Exception error;

		// Token: 0x040028EA RID: 10474
		private readonly bool cancelled;

		// Token: 0x040028EB RID: 10475
		private readonly object userState;
	}
}
