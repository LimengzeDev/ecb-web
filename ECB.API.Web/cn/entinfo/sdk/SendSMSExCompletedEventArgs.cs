using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000099 RID: 153
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class SendSMSExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x0008F646 File Offset: 0x0008D846
		internal SendSMSExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0008F65C File Offset: 0x0008D85C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000387 RID: 903
		private object[] results;
	}
}
