using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000E7 RID: 231
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdMmsSend_exCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600083B RID: 2107 RVA: 0x0008FF6A File Offset: 0x0008E16A
		internal mdMmsSend_exCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0008FF80 File Offset: 0x0008E180
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003AE RID: 942
		private object[] results;
	}
}
