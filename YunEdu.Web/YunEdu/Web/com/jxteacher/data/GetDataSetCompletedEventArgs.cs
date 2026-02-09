using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002DE RID: 734
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetDataSetCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001502 RID: 5378 RVA: 0x0015BAC1 File Offset: 0x00159CC1
		internal GetDataSetCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0015BAD4 File Offset: 0x00159CD4
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x0400217F RID: 8575
		private object[] results;
	}
}
