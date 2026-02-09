using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200051F RID: 1311
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class CancelEventArgs : EventArgs
	{
		// Token: 0x060031C4 RID: 12740 RVA: 0x000DF925 File Offset: 0x000DDB25
		[__DynamicallyInvokable]
		public CancelEventArgs() : this(false)
		{
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x000DF92E File Offset: 0x000DDB2E
		[__DynamicallyInvokable]
		public CancelEventArgs(bool cancel)
		{
			this.cancel = cancel;
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060031C6 RID: 12742 RVA: 0x000DF93D File Offset: 0x000DDB3D
		// (set) Token: 0x060031C7 RID: 12743 RVA: 0x000DF945 File Offset: 0x000DDB45
		[__DynamicallyInvokable]
		public bool Cancel
		{
			[__DynamicallyInvokable]
			get
			{
				return this.cancel;
			}
			[__DynamicallyInvokable]
			set
			{
				this.cancel = value;
			}
		}

		// Token: 0x04002921 RID: 10529
		private bool cancel;
	}
}
