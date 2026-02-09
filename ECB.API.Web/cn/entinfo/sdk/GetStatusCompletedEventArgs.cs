using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000A3 RID: 163
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetStatusCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600076F RID: 1903 RVA: 0x0008F772 File Offset: 0x0008D972
		internal GetStatusCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0008F788 File Offset: 0x0008D988
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400038C RID: 908
		private object[] results;
	}
}
