using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002B2 RID: 690
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class MongateCsGetStatusReportExExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013FB RID: 5115 RVA: 0x00159C53 File Offset: 0x00157E53
		internal MongateCsGetStatusReportExExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x00159C66 File Offset: 0x00157E66
		public string[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string[])this.results[0];
			}
		}

		// Token: 0x0400213F RID: 8511
		private object[] results;
	}
}
