using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002FD RID: 765
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetSexCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015EC RID: 5612 RVA: 0x0015DA31 File Offset: 0x0015BC31
		internal GetSexCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x0015DA44 File Offset: 0x0015BC44
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021BB RID: 8635
		private object[] results;
	}
}
