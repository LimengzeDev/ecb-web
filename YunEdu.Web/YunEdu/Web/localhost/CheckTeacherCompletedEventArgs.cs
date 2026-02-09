using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x02000305 RID: 773
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class CheckTeacherCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001604 RID: 5636 RVA: 0x0015DAD1 File Offset: 0x0015BCD1
		internal CheckTeacherCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x0015DAE4 File Offset: 0x0015BCE4
		public int Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (int)this.results[0];
			}
		}

		// Token: 0x040021BF RID: 8639
		private object[] results;
	}
}
