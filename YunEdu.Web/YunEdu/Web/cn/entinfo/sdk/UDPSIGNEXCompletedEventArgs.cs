using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000266 RID: 614
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class UDPSIGNEXCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001317 RID: 4887 RVA: 0x00159663 File Offset: 0x00157863
		internal UDPSIGNEXCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x00159676 File Offset: 0x00157876
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002119 RID: 8473
		private object[] results;
	}
}
