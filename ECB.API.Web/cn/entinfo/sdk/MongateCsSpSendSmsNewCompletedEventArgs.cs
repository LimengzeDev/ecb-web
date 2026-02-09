using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000F3 RID: 243
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class MongateCsSpSendSmsNewCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x000900D2 File Offset: 0x0008E2D2
		internal MongateCsSpSendSmsNewCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x000900E8 File Offset: 0x0008E2E8
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003B4 RID: 948
		private object[] results;
	}
}
