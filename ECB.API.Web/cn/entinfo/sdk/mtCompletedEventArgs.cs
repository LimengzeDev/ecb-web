using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000C5 RID: 197
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mtCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007D5 RID: 2005 RVA: 0x0008FB6E File Offset: 0x0008DD6E
		internal mtCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0008FB84 File Offset: 0x0008DD84
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400039D RID: 925
		private object[] results;
	}
}
