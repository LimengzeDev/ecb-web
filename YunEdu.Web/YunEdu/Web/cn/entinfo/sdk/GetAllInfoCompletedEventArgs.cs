using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000278 RID: 632
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class GetAllInfoCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600134D RID: 4941 RVA: 0x001597CB File Offset: 0x001579CB
		internal GetAllInfoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600134E RID: 4942 RVA: 0x001597DE File Offset: 0x001579DE
		public RegistryInfo Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (RegistryInfo)this.results[0];
			}
		}

		// Token: 0x04002122 RID: 8482
		private object[] results;
	}
}
