using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002C0 RID: 704
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class GetDataCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014A8 RID: 5288 RVA: 0x0015B869 File Offset: 0x00159A69
		internal GetDataCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0015B87C File Offset: 0x00159A7C
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x04002170 RID: 8560
		private object[] results;
	}
}
