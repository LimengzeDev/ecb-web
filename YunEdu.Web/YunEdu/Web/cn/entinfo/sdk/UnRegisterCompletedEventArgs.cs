using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000258 RID: 600
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class UnRegisterCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012ED RID: 4845 RVA: 0x0015954B File Offset: 0x0015774B
		internal UnRegisterCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x0015955E File Offset: 0x0015775E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002112 RID: 8466
		private object[] results;
	}
}
