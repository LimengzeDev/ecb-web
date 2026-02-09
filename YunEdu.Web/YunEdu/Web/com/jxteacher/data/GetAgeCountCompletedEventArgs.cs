using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002D2 RID: 722
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetAgeCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014DE RID: 5342 RVA: 0x0015B9D1 File Offset: 0x00159BD1
		internal GetAgeCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x0015B9E4 File Offset: 0x00159BE4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002179 RID: 8569
		private object[] results;
	}
}
