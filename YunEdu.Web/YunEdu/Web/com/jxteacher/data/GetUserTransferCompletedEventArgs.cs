using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002B7 RID: 695
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetUserTransferCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600148C RID: 5260 RVA: 0x0015B7C9 File Offset: 0x001599C9
		internal GetUserTransferCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x0015B7DC File Offset: 0x001599DC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400216C RID: 8556
		private object[] results;
	}
}
