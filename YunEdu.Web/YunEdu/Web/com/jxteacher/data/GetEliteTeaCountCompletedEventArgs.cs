using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002D6 RID: 726
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetEliteTeaCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014EA RID: 5354 RVA: 0x0015BA21 File Offset: 0x00159C21
		internal GetEliteTeaCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x0015BA34 File Offset: 0x00159C34
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400217B RID: 8571
		private object[] results;
	}
}
