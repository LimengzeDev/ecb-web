using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000E9 RID: 233
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mdMmsSend_uexCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000841 RID: 2113 RVA: 0x0008FFA6 File Offset: 0x0008E1A6
		internal mdMmsSend_uexCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x0008FFBC File Offset: 0x0008E1BC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003AF RID: 943
		private object[] results;
	}
}
