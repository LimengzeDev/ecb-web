using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005A6 RID: 1446
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class RunWorkerCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060035FF RID: 13823 RVA: 0x000EB9C8 File Offset: 0x000E9BC8
		[__DynamicallyInvokable]
		public RunWorkerCompletedEventArgs(object result, Exception error, bool cancelled) : base(error, cancelled, null)
		{
			this.result = result;
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06003600 RID: 13824 RVA: 0x000EB9DA File Offset: 0x000E9BDA
		[__DynamicallyInvokable]
		public object Result
		{
			[__DynamicallyInvokable]
			get
			{
				base.RaiseExceptionIfNecessary();
				return this.result;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x000EB9E8 File Offset: 0x000E9BE8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[__DynamicallyInvokable]
		public new object UserState
		{
			[__DynamicallyInvokable]
			get
			{
				return base.UserState;
			}
		}

		// Token: 0x04002A75 RID: 10869
		private object result;
	}
}
