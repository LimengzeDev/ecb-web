using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002FB RID: 763
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetAddInfomationCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015E6 RID: 5606 RVA: 0x0015DA09 File Offset: 0x0015BC09
		internal GetAddInfomationCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x0015DA1C File Offset: 0x0015BC1C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021BA RID: 8634
		private object[] results;
	}
}
