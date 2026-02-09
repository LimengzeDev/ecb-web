using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000276 RID: 630
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class TestCodeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001347 RID: 4935 RVA: 0x001597A3 File Offset: 0x001579A3
		internal TestCodeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x001597B6 File Offset: 0x001579B6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002121 RID: 8481
		private object[] results;
	}
}
