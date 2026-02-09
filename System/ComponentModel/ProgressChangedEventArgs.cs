using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000594 RID: 1428
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ProgressChangedEventArgs : EventArgs
	{
		// Token: 0x06003512 RID: 13586 RVA: 0x000E7114 File Offset: 0x000E5314
		[__DynamicallyInvokable]
		public ProgressChangedEventArgs(int progressPercentage, object userState)
		{
			this.progressPercentage = progressPercentage;
			this.userState = userState;
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06003513 RID: 13587 RVA: 0x000E712A File Offset: 0x000E532A
		[SRDescription("Async_ProgressChangedEventArgs_ProgressPercentage")]
		[__DynamicallyInvokable]
		public int ProgressPercentage
		{
			[__DynamicallyInvokable]
			get
			{
				return this.progressPercentage;
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x000E7132 File Offset: 0x000E5332
		[SRDescription("Async_ProgressChangedEventArgs_UserState")]
		[__DynamicallyInvokable]
		public object UserState
		{
			[__DynamicallyInvokable]
			get
			{
				return this.userState;
			}
		}

		// Token: 0x04002A1C RID: 10780
		private readonly int progressPercentage;

		// Token: 0x04002A1D RID: 10781
		private readonly object userState;
	}
}
