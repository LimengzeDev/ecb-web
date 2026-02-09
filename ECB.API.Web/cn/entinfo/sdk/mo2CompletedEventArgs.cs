using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000D3 RID: 211
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mo2CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x0008FD12 File Offset: 0x0008DF12
		internal mo2CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0008FD28 File Offset: 0x0008DF28
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A4 RID: 932
		private object[] results;
	}
}
