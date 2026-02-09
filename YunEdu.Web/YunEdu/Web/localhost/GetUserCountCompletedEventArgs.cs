using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002F7 RID: 759
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class GetUserCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015DA RID: 5594 RVA: 0x0015D9B9 File Offset: 0x0015BBB9
		internal GetUserCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x0015D9CC File Offset: 0x0015BBCC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021B8 RID: 8632
		private object[] results;
	}
}
