using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000264 RID: 612
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class UDPSIGNCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001311 RID: 4881 RVA: 0x0015963B File Offset: 0x0015783B
		internal UDPSIGNCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x0015964E File Offset: 0x0015784E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002118 RID: 8472
		private object[] results;
	}
}
