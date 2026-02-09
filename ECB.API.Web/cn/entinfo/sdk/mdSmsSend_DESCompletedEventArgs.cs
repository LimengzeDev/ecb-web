using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000CB RID: 203
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mdSmsSend_DESCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007E7 RID: 2023 RVA: 0x0008FC22 File Offset: 0x0008DE22
		internal mdSmsSend_DESCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0008FC38 File Offset: 0x0008DE38
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A0 RID: 928
		private object[] results;
	}
}
