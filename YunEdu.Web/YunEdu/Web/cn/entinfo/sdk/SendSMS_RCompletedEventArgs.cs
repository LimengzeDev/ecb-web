using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000252 RID: 594
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class SendSMS_RCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012DB RID: 4827 RVA: 0x001594D3 File Offset: 0x001576D3
		internal SendSMS_RCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x001594E6 File Offset: 0x001576E6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400210F RID: 8463
		private object[] results;
	}
}
