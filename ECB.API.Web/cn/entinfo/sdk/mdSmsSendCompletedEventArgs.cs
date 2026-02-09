using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000C7 RID: 199
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class mdSmsSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x0008FBAA File Offset: 0x0008DDAA
		internal mdSmsSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0008FBC0 File Offset: 0x0008DDC0
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400039E RID: 926
		private object[] results;
	}
}
