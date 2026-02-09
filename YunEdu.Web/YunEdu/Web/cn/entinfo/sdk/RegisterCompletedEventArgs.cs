using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000270 RID: 624
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class RegisterCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001335 RID: 4917 RVA: 0x0015972B File Offset: 0x0015792B
		internal RegisterCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0015973E File Offset: 0x0015793E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400211E RID: 8478
		private object[] results;
	}
}
