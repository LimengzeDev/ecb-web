using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x02000301 RID: 769
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetSubjectCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015F8 RID: 5624 RVA: 0x0015DA81 File Offset: 0x0015BC81
		internal GetSubjectCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x0015DA94 File Offset: 0x0015BC94
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021BD RID: 8637
		private object[] results;
	}
}
