using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000C9 RID: 201
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mdSmsSend_uCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x0008FBE6 File Offset: 0x0008DDE6
		internal mdSmsSend_uCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0008FBFC File Offset: 0x0008DDFC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400039F RID: 927
		private object[] results;
	}
}
