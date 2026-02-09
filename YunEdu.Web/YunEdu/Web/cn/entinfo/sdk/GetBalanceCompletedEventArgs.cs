using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200025C RID: 604
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetBalanceCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x0015959B File Offset: 0x0015779B
		internal GetBalanceCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x001595AE File Offset: 0x001577AE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002114 RID: 8468
		private object[] results;
	}
}
