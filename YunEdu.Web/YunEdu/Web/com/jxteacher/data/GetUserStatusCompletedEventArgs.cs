using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002C4 RID: 708
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetUserStatusCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014B4 RID: 5300 RVA: 0x0015B8B9 File Offset: 0x00159AB9
		internal GetUserStatusCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0015B8CC File Offset: 0x00159ACC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002172 RID: 8562
		private object[] results;
	}
}
