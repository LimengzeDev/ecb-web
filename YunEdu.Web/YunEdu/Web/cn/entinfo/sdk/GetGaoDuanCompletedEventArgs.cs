using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200027E RID: 638
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetGaoDuanCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600135F RID: 4959 RVA: 0x00159843 File Offset: 0x00157A43
		internal GetGaoDuanCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x00159856 File Offset: 0x00157A56
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002125 RID: 8485
		private object[] results;
	}
}
