using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000D7 RID: 215
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class report2CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600080B RID: 2059 RVA: 0x0008FD8A File Offset: 0x0008DF8A
		internal report2CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0008FDA0 File Offset: 0x0008DFA0
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A6 RID: 934
		private object[] results;
	}
}
