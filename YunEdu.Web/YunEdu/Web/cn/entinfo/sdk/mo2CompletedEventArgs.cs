using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200028E RID: 654
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class mo2CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600138F RID: 5007 RVA: 0x00159983 File Offset: 0x00157B83
		internal mo2CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x00159996 File Offset: 0x00157B96
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400212D RID: 8493
		private object[] results;
	}
}
