using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000280 RID: 640
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mtCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001365 RID: 4965 RVA: 0x0015986B File Offset: 0x00157A6B
		internal mtCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0015987E File Offset: 0x00157A7E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002126 RID: 8486
		private object[] results;
	}
}
