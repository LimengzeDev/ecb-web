using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002F9 RID: 761
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetAuditCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015E0 RID: 5600 RVA: 0x0015D9E1 File Offset: 0x0015BBE1
		internal GetAuditCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0015D9F4 File Offset: 0x0015BBF4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021B9 RID: 8633
		private object[] results;
	}
}
