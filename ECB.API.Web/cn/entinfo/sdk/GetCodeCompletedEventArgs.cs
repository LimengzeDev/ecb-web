using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000A5 RID: 165
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetCodeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000775 RID: 1909 RVA: 0x0008F7AE File Offset: 0x0008D9AE
		internal GetCodeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0008F7C4 File Offset: 0x0008D9C4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400038D RID: 909
		private object[] results;
	}
}
