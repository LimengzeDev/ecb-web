using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x0200030B RID: 779
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetDataSetCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001616 RID: 5654 RVA: 0x0015DB49 File Offset: 0x0015BD49
		internal GetDataSetCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0015DB5C File Offset: 0x0015BD5C
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x040021C2 RID: 8642
		private object[] results;
	}
}
