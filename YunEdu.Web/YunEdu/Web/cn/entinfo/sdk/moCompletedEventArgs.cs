using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200028C RID: 652
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class moCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001389 RID: 5001 RVA: 0x0015995B File Offset: 0x00157B5B
		internal moCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x0015996E File Offset: 0x00157B6E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400212C RID: 8492
		private object[] results;
	}
}
