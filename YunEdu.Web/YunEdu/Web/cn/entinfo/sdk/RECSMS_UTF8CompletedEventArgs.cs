using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200026C RID: 620
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class RECSMS_UTF8CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001329 RID: 4905 RVA: 0x001596DB File Offset: 0x001578DB
		internal RECSMS_UTF8CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x001596EE File Offset: 0x001578EE
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x0400211C RID: 8476
		private object[] results;
	}
}
