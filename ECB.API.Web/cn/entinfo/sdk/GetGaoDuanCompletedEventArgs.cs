using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000C3 RID: 195
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetGaoDuanCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007CF RID: 1999 RVA: 0x0008FB32 File Offset: 0x0008DD32
		internal GetGaoDuanCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0008FB48 File Offset: 0x0008DD48
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400039C RID: 924
		private object[] results;
	}
}
