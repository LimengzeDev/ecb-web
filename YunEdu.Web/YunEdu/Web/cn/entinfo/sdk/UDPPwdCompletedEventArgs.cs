using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000262 RID: 610
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class UDPPwdCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600130B RID: 4875 RVA: 0x00159613 File Offset: 0x00157813
		internal UDPPwdCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x00159626 File Offset: 0x00157826
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002117 RID: 8471
		private object[] results;
	}
}
