using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000D5 RID: 213
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class reportCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000805 RID: 2053 RVA: 0x0008FD4E File Offset: 0x0008DF4E
		internal reportCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0008FD64 File Offset: 0x0008DF64
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A5 RID: 933
		private object[] results;
	}
}
