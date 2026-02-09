using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002FF RID: 767
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class GetAgeCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015F2 RID: 5618 RVA: 0x0015DA59 File Offset: 0x0015BC59
		internal GetAgeCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x0015DA6C File Offset: 0x0015BC6C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021BC RID: 8636
		private object[] results;
	}
}
