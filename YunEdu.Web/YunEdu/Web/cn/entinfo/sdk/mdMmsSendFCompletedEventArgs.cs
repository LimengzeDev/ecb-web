using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002A6 RID: 678
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdMmsSendFCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013D7 RID: 5079 RVA: 0x00159B63 File Offset: 0x00157D63
		internal mdMmsSendFCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x00159B76 File Offset: 0x00157D76
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002139 RID: 8505
		private object[] results;
	}
}
