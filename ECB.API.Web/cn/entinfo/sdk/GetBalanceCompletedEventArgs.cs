using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000A1 RID: 161
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetBalanceCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000769 RID: 1897 RVA: 0x0008F736 File Offset: 0x0008D936
		internal GetBalanceCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0008F74C File Offset: 0x0008D94C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400038B RID: 907
		private object[] results;
	}
}
