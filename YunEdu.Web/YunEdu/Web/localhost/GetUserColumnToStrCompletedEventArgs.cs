using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002F3 RID: 755
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetUserColumnToStrCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015CE RID: 5582 RVA: 0x0015D969 File Offset: 0x0015BB69
		internal GetUserColumnToStrCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x0015D97C File Offset: 0x0015BB7C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021B6 RID: 8630
		private object[] results;
	}
}
