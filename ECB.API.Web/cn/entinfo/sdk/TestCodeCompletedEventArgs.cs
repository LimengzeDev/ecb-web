using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000BB RID: 187
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class TestCodeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007B7 RID: 1975 RVA: 0x0008FA42 File Offset: 0x0008DC42
		internal TestCodeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0008FA58 File Offset: 0x0008DC58
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000398 RID: 920
		private object[] results;
	}
}
