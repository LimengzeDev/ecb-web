using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000286 RID: 646
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class mdSmsSend_DESCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001377 RID: 4983 RVA: 0x001598E3 File Offset: 0x00157AE3
		internal mdSmsSend_DESCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x001598F6 File Offset: 0x00157AF6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002129 RID: 8489
		private object[] results;
	}
}
