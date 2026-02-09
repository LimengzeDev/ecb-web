using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000256 RID: 598
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class SendSMSEx_RCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012E7 RID: 4839 RVA: 0x00159523 File Offset: 0x00157723
		internal SendSMSEx_RCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x00159536 File Offset: 0x00157736
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002111 RID: 8465
		private object[] results;
	}
}
