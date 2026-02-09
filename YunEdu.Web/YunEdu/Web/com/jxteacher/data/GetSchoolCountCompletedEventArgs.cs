using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002C8 RID: 712
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetSchoolCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014C0 RID: 5312 RVA: 0x0015B909 File Offset: 0x00159B09
		internal GetSchoolCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x0015B91C File Offset: 0x00159B1C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002174 RID: 8564
		private object[] results;
	}
}
