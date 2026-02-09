using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002E4 RID: 740
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetUserTransferCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015A0 RID: 5536 RVA: 0x0015D851 File Offset: 0x0015BA51
		internal GetUserTransferCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0015D864 File Offset: 0x0015BA64
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021AF RID: 8623
		private object[] results;
	}
}
