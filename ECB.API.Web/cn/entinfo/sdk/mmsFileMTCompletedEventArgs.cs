using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000E3 RID: 227
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mmsFileMTCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600082F RID: 2095 RVA: 0x0008FEF2 File Offset: 0x0008E0F2
		internal mmsFileMTCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x0008FF08 File Offset: 0x0008E108
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003AC RID: 940
		private object[] results;
	}
}
