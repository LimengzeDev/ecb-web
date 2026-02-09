using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000095 RID: 149
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class SendSMSCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000745 RID: 1861 RVA: 0x0008F5CE File Offset: 0x0008D7CE
		internal SendSMSCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x0008F5E4 File Offset: 0x0008D7E4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000385 RID: 901
		private object[] results;
	}
}
