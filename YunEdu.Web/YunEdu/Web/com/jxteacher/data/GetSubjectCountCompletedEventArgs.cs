using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002D4 RID: 724
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetSubjectCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014E4 RID: 5348 RVA: 0x0015B9F9 File Offset: 0x00159BF9
		internal GetSubjectCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x0015BA0C File Offset: 0x00159C0C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400217A RID: 8570
		private object[] results;
	}
}
