using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000B5 RID: 181
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class RegisterCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007A5 RID: 1957 RVA: 0x0008F98E File Offset: 0x0008DB8E
		internal RegisterCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0008F9A4 File Offset: 0x0008DBA4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000395 RID: 917
		private object[] results;
	}
}
