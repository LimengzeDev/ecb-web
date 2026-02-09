using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200029C RID: 668
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class fileMTCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013B9 RID: 5049 RVA: 0x00159A9B File Offset: 0x00157C9B
		internal fileMTCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00159AAE File Offset: 0x00157CAE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002134 RID: 8500
		private object[] results;
	}
}
