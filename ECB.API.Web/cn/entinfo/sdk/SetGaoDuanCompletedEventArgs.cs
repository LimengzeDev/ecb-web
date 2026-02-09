using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000C1 RID: 193
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class SetGaoDuanCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007C9 RID: 1993 RVA: 0x0008FAF6 File Offset: 0x0008DCF6
		internal SetGaoDuanCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0008FB0C File Offset: 0x0008DD0C
		public double Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (double)this.results[0];
			}
		}

		// Token: 0x0400039B RID: 923
		private object[] results;
	}
}
