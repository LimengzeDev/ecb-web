using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000CF RID: 207
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdSmsSend_gCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x0008FC9A File Offset: 0x0008DE9A
		internal mdSmsSend_gCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0008FCB0 File Offset: 0x0008DEB0
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A2 RID: 930
		private object[] results;
	}
}
