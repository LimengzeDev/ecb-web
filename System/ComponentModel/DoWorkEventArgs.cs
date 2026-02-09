using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000547 RID: 1351
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DoWorkEventArgs : CancelEventArgs
	{
		// Token: 0x060032D3 RID: 13011 RVA: 0x000E2139 File Offset: 0x000E0339
		[__DynamicallyInvokable]
		public DoWorkEventArgs(object argument)
		{
			this.argument = argument;
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060032D4 RID: 13012 RVA: 0x000E2148 File Offset: 0x000E0348
		[SRDescription("BackgroundWorker_DoWorkEventArgs_Argument")]
		[__DynamicallyInvokable]
		public object Argument
		{
			[__DynamicallyInvokable]
			get
			{
				return this.argument;
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x000E2150 File Offset: 0x000E0350
		// (set) Token: 0x060032D6 RID: 13014 RVA: 0x000E2158 File Offset: 0x000E0358
		[SRDescription("BackgroundWorker_DoWorkEventArgs_Result")]
		[__DynamicallyInvokable]
		public object Result
		{
			[__DynamicallyInvokable]
			get
			{
				return this.result;
			}
			[__DynamicallyInvokable]
			set
			{
				this.result = value;
			}
		}

		// Token: 0x04002981 RID: 10625
		private object result;

		// Token: 0x04002982 RID: 10626
		private object argument;
	}
}
