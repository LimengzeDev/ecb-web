using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x02000307 RID: 775
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class CheckIdCardCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600160A RID: 5642 RVA: 0x0015DAF9 File Offset: 0x0015BCF9
		internal CheckIdCardCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x0015DB0C File Offset: 0x0015BD0C
		public bool Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (bool)this.results[0];
			}
		}

		// Token: 0x040021C0 RID: 8640
		private object[] results;
	}
}
