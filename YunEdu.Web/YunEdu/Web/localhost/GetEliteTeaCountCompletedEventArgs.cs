using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x02000303 RID: 771
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetEliteTeaCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015FE RID: 5630 RVA: 0x0015DAA9 File Offset: 0x0015BCA9
		internal GetEliteTeaCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x0015DABC File Offset: 0x0015BCBC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021BE RID: 8638
		private object[] results;
	}
}
