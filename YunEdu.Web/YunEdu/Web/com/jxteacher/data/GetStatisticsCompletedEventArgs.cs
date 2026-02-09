using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002DC RID: 732
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetStatisticsCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014FC RID: 5372 RVA: 0x0015BA99 File Offset: 0x00159C99
		internal GetStatisticsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x0015BAAC File Offset: 0x00159CAC
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x0400217E RID: 8574
		private object[] results;
	}
}
