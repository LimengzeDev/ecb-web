using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x02000309 RID: 777
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetStatisticsCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001610 RID: 5648 RVA: 0x0015DB21 File Offset: 0x0015BD21
		internal GetStatisticsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x0015DB34 File Offset: 0x0015BD34
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x040021C1 RID: 8641
		private object[] results;
	}
}
