using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000CD RID: 205
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdSmsSend_AESCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x0008FC5E File Offset: 0x0008DE5E
		internal mdSmsSend_AESCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0008FC74 File Offset: 0x0008DE74
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A1 RID: 929
		private object[] results;
	}
}
