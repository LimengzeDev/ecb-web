using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002AE RID: 686
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class MongateCsSpSendSmsNewCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013EF RID: 5103 RVA: 0x00159C03 File Offset: 0x00157E03
		internal MongateCsSpSendSmsNewCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x00159C16 File Offset: 0x00157E16
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400213D RID: 8509
		private object[] results;
	}
}
