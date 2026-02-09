using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000296 RID: 662
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class msgidCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013A7 RID: 5031 RVA: 0x00159A23 File Offset: 0x00157C23
		internal msgidCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x00159A36 File Offset: 0x00157C36
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002131 RID: 8497
		private object[] results;
	}
}
