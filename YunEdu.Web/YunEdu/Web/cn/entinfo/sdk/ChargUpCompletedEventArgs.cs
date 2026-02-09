using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200025A RID: 602
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class ChargUpCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060012F3 RID: 4851 RVA: 0x00159573 File Offset: 0x00157773
		internal ChargUpCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00159586 File Offset: 0x00157786
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002113 RID: 8467
		private object[] results;
	}
}
