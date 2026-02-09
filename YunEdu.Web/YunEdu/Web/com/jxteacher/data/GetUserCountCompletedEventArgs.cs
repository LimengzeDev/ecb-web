using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002CA RID: 714
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetUserCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014C6 RID: 5318 RVA: 0x0015B931 File Offset: 0x00159B31
		internal GetUserCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0015B944 File Offset: 0x00159B44
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002175 RID: 8565
		private object[] results;
	}
}
