using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002A4 RID: 676
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class mdMmsSend_uexCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013D1 RID: 5073 RVA: 0x00159B3B File Offset: 0x00157D3B
		internal mdMmsSend_uexCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00159B4E File Offset: 0x00157D4E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002138 RID: 8504
		private object[] results;
	}
}
