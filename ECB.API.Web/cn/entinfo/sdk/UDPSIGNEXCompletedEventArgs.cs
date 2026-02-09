using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000AB RID: 171
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class UDPSIGNEXCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x0008F862 File Offset: 0x0008DA62
		internal UDPSIGNEXCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0008F878 File Offset: 0x0008DA78
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000390 RID: 912
		private object[] results;
	}
}
