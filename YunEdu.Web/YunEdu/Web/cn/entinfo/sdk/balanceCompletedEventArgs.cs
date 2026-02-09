using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000298 RID: 664
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class balanceCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013AD RID: 5037 RVA: 0x00159A4B File Offset: 0x00157C4B
		internal balanceCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x00159A5E File Offset: 0x00157C5E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002132 RID: 8498
		private object[] results;
	}
}
