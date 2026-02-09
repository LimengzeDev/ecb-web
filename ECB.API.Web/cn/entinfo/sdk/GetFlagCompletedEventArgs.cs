using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000B7 RID: 183
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetFlagCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007AB RID: 1963 RVA: 0x0008F9CA File Offset: 0x0008DBCA
		internal GetFlagCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x0008F9E0 File Offset: 0x0008DBE0
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000396 RID: 918
		private object[] results;
	}
}
