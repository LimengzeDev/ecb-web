using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000274 RID: 628
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class SMSTestCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001341 RID: 4929 RVA: 0x0015977B File Offset: 0x0015797B
		internal SMSTestCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x0015978E File Offset: 0x0015798E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002120 RID: 8480
		private object[] results;
	}
}
