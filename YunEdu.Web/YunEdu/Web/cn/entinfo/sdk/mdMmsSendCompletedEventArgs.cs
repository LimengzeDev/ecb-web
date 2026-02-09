using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002A0 RID: 672
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdMmsSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013C5 RID: 5061 RVA: 0x00159AEB File Offset: 0x00157CEB
		internal mdMmsSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060013C6 RID: 5062 RVA: 0x00159AFE File Offset: 0x00157CFE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002136 RID: 8502
		private object[] results;
	}
}
