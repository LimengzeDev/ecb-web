using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002B9 RID: 697
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetUserInfomationCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001492 RID: 5266 RVA: 0x0015B7F1 File Offset: 0x001599F1
		internal GetUserInfomationCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x0015B804 File Offset: 0x00159A04
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x0400216D RID: 8557
		private object[] results;
	}
}
