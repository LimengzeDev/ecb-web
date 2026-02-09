using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002C2 RID: 706
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class GetDataCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014AE RID: 5294 RVA: 0x0015B891 File Offset: 0x00159A91
		internal GetDataCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0015B8A4 File Offset: 0x00159AA4
		public int Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (int)this.results[0];
			}
		}

		// Token: 0x04002171 RID: 8561
		private object[] results;
	}
}
