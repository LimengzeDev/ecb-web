using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000A7 RID: 167
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class UDPPwdCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600077B RID: 1915 RVA: 0x0008F7EA File Offset: 0x0008D9EA
		internal UDPPwdCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0008F800 File Offset: 0x0008DA00
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400038E RID: 910
		private object[] results;
	}
}
