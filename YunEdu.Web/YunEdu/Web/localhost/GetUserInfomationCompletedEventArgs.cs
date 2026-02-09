using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002E6 RID: 742
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetUserInfomationCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015A6 RID: 5542 RVA: 0x0015D879 File Offset: 0x0015BA79
		internal GetUserInfomationCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0015D88C File Offset: 0x0015BA8C
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x040021B0 RID: 8624
		private object[] results;
	}
}
