using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000250 RID: 592
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class SendSMSCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012D5 RID: 4821 RVA: 0x001594AB File Offset: 0x001576AB
		internal SendSMSCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x001594BE File Offset: 0x001576BE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400210E RID: 8462
		private object[] results;
	}
}
