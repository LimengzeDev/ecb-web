using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000F1 RID: 241
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdMmsReceiveCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x00090096 File Offset: 0x0008E296
		internal mdMmsReceiveCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x000900AC File Offset: 0x0008E2AC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003B3 RID: 947
		private object[] results;
	}
}
