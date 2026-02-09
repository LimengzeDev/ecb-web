using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000292 RID: 658
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class report2CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600139B RID: 5019 RVA: 0x001599D3 File Offset: 0x00157BD3
		internal report2CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x001599E6 File Offset: 0x00157BE6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400212F RID: 8495
		private object[] results;
	}
}
