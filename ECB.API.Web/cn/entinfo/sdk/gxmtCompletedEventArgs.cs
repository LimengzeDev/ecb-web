using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000DF RID: 223
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class gxmtCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000823 RID: 2083 RVA: 0x0008FE7A File Offset: 0x0008E07A
		internal gxmtCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0008FE90 File Offset: 0x0008E090
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003AA RID: 938
		private object[] results;
	}
}
