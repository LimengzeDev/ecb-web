using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.www
{
	// Token: 0x020002E1 RID: 737
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class CreateSiteUsersCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001515 RID: 5397 RVA: 0x0015BD05 File Offset: 0x00159F05
		internal CreateSiteUsersCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x0015BD18 File Offset: 0x00159F18
		public int Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (int)this.results[0];
			}
		}

		// Token: 0x04002183 RID: 8579
		private object[] results;
	}
}
