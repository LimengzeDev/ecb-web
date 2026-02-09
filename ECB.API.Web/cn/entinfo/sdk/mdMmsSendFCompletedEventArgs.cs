using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000EB RID: 235
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdMmsSendFCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x0008FFE2 File Offset: 0x0008E1E2
		internal mdMmsSendFCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x0008FFF8 File Offset: 0x0008E1F8
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003B0 RID: 944
		private object[] results;
	}
}
