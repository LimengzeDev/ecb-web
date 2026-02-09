using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002CC RID: 716
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetAuditCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014CC RID: 5324 RVA: 0x0015B959 File Offset: 0x00159B59
		internal GetAuditCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x0015B96C File Offset: 0x00159B6C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002176 RID: 8566
		private object[] results;
	}
}
