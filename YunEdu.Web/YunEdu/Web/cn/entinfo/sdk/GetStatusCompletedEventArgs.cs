using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200025E RID: 606
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetStatusCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012FF RID: 4863 RVA: 0x001595C3 File Offset: 0x001577C3
		internal GetStatusCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x001595D6 File Offset: 0x001577D6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002115 RID: 8469
		private object[] results;
	}
}
