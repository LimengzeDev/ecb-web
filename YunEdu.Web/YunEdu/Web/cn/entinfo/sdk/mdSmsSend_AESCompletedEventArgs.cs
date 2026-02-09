using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000288 RID: 648
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdSmsSend_AESCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600137D RID: 4989 RVA: 0x0015990B File Offset: 0x00157B0B
		internal mdSmsSend_AESCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0015991E File Offset: 0x00157B1E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400212A RID: 8490
		private object[] results;
	}
}
