using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200029A RID: 666
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class gxmtCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013B3 RID: 5043 RVA: 0x00159A73 File Offset: 0x00157C73
		internal gxmtCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00159A86 File Offset: 0x00157C86
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002133 RID: 8499
		private object[] results;
	}
}
