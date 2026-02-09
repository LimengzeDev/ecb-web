using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000282 RID: 642
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdSmsSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600136B RID: 4971 RVA: 0x00159893 File Offset: 0x00157A93
		internal mdSmsSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x001598A6 File Offset: 0x00157AA6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002127 RID: 8487
		private object[] results;
	}
}
