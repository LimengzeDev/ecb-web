using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000F7 RID: 247
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class MongateCsGetStatusReportExExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600086B RID: 2155 RVA: 0x0009014A File Offset: 0x0008E34A
		internal MongateCsGetStatusReportExExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x00090160 File Offset: 0x0008E360
		public string[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string[])this.results[0];
			}
		}

		// Token: 0x040003B6 RID: 950
		private object[] results;
	}
}
