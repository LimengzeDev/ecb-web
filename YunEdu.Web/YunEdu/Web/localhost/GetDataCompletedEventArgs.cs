using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002ED RID: 749
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class GetDataCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015BC RID: 5564 RVA: 0x0015D8F1 File Offset: 0x0015BAF1
		internal GetDataCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x0015D904 File Offset: 0x0015BB04
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x040021B3 RID: 8627
		private object[] results;
	}
}
