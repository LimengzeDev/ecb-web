using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002F5 RID: 757
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetSchoolCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015D4 RID: 5588 RVA: 0x0015D991 File Offset: 0x0015BB91
		internal GetSchoolCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x0015D9A4 File Offset: 0x0015BBA4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021B7 RID: 8631
		private object[] results;
	}
}
