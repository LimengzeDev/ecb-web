using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000290 RID: 656
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class reportCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001395 RID: 5013 RVA: 0x001599AB File Offset: 0x00157BAB
		internal reportCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x001599BE File Offset: 0x00157BBE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400212E RID: 8494
		private object[] results;
	}
}
