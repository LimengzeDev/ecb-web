using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x0200009D RID: 157
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class UnRegisterCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600075D RID: 1885 RVA: 0x0008F6BE File Offset: 0x0008D8BE
		internal UnRegisterCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0008F6D4 File Offset: 0x0008D8D4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000389 RID: 905
		private object[] results;
	}
}
