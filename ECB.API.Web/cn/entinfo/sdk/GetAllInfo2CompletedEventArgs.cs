using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000BF RID: 191
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetAllInfo2CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007C3 RID: 1987 RVA: 0x0008FABA File Offset: 0x0008DCBA
		internal GetAllInfo2CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0008FAD0 File Offset: 0x0008DCD0
		public RegistryInfo2 Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (RegistryInfo2)this.results[0];
			}
		}

		// Token: 0x0400039A RID: 922
		private object[] results;
	}
}
