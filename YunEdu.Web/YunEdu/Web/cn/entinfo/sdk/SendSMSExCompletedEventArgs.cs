using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000254 RID: 596
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class SendSMSExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012E1 RID: 4833 RVA: 0x001594FB File Offset: 0x001576FB
		internal SendSMSExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0015950E File Offset: 0x0015770E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002110 RID: 8464
		private object[] results;
	}
}
