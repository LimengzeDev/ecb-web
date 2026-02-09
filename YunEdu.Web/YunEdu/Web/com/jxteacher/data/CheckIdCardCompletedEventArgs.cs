using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002DA RID: 730
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class CheckIdCardCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014F6 RID: 5366 RVA: 0x0015BA71 File Offset: 0x00159C71
		internal CheckIdCardCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x0015BA84 File Offset: 0x00159C84
		public bool Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (bool)this.results[0];
			}
		}

		// Token: 0x0400217D RID: 8573
		private object[] results;
	}
}
