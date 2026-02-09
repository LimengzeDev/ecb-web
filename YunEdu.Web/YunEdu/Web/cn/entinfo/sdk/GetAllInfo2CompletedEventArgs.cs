using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200027A RID: 634
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetAllInfo2CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001353 RID: 4947 RVA: 0x001597F3 File Offset: 0x001579F3
		internal GetAllInfo2CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x00159806 File Offset: 0x00157A06
		public RegistryInfo2 Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (RegistryInfo2)this.results[0];
			}
		}

		// Token: 0x04002123 RID: 8483
		private object[] results;
	}
}
