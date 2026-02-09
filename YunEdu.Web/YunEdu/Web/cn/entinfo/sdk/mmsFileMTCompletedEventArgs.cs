using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200029E RID: 670
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mmsFileMTCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013BF RID: 5055 RVA: 0x00159AC3 File Offset: 0x00157CC3
		internal mmsFileMTCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00159AD6 File Offset: 0x00157CD6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002135 RID: 8501
		private object[] results;
	}
}
