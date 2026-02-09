using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200027C RID: 636
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class SetGaoDuanCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001359 RID: 4953 RVA: 0x0015981B File Offset: 0x00157A1B
		internal SetGaoDuanCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x0015982E File Offset: 0x00157A2E
		public double Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (double)this.results[0];
			}
		}

		// Token: 0x04002124 RID: 8484
		private object[] results;
	}
}
