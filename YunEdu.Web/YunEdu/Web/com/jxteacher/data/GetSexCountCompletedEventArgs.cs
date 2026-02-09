using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002D0 RID: 720
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetSexCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014D8 RID: 5336 RVA: 0x0015B9A9 File Offset: 0x00159BA9
		internal GetSexCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x0015B9BC File Offset: 0x00159BBC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002178 RID: 8568
		private object[] results;
	}
}
