using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000EF RID: 239
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class mdFaxSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000853 RID: 2131 RVA: 0x0009005A File Offset: 0x0008E25A
		internal mdFaxSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00090070 File Offset: 0x0008E270
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003B2 RID: 946
		private object[] results;
	}
}
