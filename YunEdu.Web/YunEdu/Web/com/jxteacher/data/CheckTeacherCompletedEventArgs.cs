using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002D8 RID: 728
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class CheckTeacherCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014F0 RID: 5360 RVA: 0x0015BA49 File Offset: 0x00159C49
		internal CheckTeacherCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x0015BA5C File Offset: 0x00159C5C
		public int Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (int)this.results[0];
			}
		}

		// Token: 0x0400217C RID: 8572
		private object[] results;
	}
}
