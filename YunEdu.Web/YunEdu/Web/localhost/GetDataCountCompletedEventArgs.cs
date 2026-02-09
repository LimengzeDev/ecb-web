using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002EF RID: 751
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetDataCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015C2 RID: 5570 RVA: 0x0015D919 File Offset: 0x0015BB19
		internal GetDataCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x0015D92C File Offset: 0x0015BB2C
		public int Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (int)this.results[0];
			}
		}

		// Token: 0x040021B4 RID: 8628
		private object[] results;
	}
}
