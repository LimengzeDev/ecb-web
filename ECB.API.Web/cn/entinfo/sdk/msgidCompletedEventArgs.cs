using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000DB RID: 219
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class msgidCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000817 RID: 2071 RVA: 0x0008FE02 File Offset: 0x0008E002
		internal msgidCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0008FE18 File Offset: 0x0008E018
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A8 RID: 936
		private object[] results;
	}
}
