using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000D1 RID: 209
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class moCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007F9 RID: 2041 RVA: 0x0008FCD6 File Offset: 0x0008DED6
		internal moCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0008FCEC File Offset: 0x0008DEEC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A3 RID: 931
		private object[] results;
	}
}
