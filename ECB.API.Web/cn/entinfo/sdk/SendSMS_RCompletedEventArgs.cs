using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000097 RID: 151
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class SendSMS_RCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600074B RID: 1867 RVA: 0x0008F60A File Offset: 0x0008D80A
		internal SendSMS_RCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0008F620 File Offset: 0x0008D820
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000386 RID: 902
		private object[] results;
	}
}
