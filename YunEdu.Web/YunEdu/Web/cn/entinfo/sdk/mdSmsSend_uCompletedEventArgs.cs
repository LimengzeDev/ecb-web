using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000284 RID: 644
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mdSmsSend_uCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001371 RID: 4977 RVA: 0x001598BB File Offset: 0x00157ABB
		internal mdSmsSend_uCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x001598CE File Offset: 0x00157ACE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002128 RID: 8488
		private object[] results;
	}
}
