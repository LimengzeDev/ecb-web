using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000260 RID: 608
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetCodeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001305 RID: 4869 RVA: 0x001595EB File Offset: 0x001577EB
		internal GetCodeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x001595FE File Offset: 0x001577FE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002116 RID: 8470
		private object[] results;
	}
}
