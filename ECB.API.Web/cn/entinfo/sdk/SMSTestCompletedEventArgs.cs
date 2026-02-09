using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000B9 RID: 185
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class SMSTestCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007B1 RID: 1969 RVA: 0x0008FA06 File Offset: 0x0008DC06
		internal SMSTestCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0008FA1C File Offset: 0x0008DC1C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000397 RID: 919
		private object[] results;
	}
}
