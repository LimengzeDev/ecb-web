using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002B0 RID: 688
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class MongateCsGetSmsExExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013F5 RID: 5109 RVA: 0x00159C2B File Offset: 0x00157E2B
		internal MongateCsGetSmsExExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00159C3E File Offset: 0x00157E3E
		public string[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string[])this.results[0];
			}
		}

		// Token: 0x0400213E RID: 8510
		private object[] results;
	}
}
