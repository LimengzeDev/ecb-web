using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000A9 RID: 169
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class UDPSIGNCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000781 RID: 1921 RVA: 0x0008F826 File Offset: 0x0008DA26
		internal UDPSIGNCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0008F83C File Offset: 0x0008DA3C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400038F RID: 911
		private object[] results;
	}
}
