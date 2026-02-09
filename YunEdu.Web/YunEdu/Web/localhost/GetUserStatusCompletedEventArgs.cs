using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002F1 RID: 753
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetUserStatusCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015C8 RID: 5576 RVA: 0x0015D941 File Offset: 0x0015BB41
		internal GetUserStatusCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x0015D954 File Offset: 0x0015BB54
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021B5 RID: 8629
		private object[] results;
	}
}
