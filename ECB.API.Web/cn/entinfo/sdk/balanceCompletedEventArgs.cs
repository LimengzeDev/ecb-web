using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000DD RID: 221
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class balanceCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x0008FE3E File Offset: 0x0008E03E
		internal balanceCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0008FE54 File Offset: 0x0008E054
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A9 RID: 937
		private object[] results;
	}
}
