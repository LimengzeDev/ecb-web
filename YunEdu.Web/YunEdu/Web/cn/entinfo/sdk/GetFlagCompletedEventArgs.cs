using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000272 RID: 626
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetFlagCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600133B RID: 4923 RVA: 0x00159753 File Offset: 0x00157953
		internal GetFlagCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00159766 File Offset: 0x00157966
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400211F RID: 8479
		private object[] results;
	}
}
