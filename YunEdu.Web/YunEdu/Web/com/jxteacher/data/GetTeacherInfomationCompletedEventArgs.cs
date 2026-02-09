using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002BB RID: 699
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetTeacherInfomationCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001498 RID: 5272 RVA: 0x0015B819 File Offset: 0x00159A19
		internal GetTeacherInfomationCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x0015B82C File Offset: 0x00159A2C
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x0400216E RID: 8558
		private object[] results;
	}
}
