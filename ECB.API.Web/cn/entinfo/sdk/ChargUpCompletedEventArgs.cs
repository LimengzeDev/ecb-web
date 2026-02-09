using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x0200009F RID: 159
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class ChargUpCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000763 RID: 1891 RVA: 0x0008F6FA File Offset: 0x0008D8FA
		internal ChargUpCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0008F710 File Offset: 0x0008D910
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400038A RID: 906
		private object[] results;
	}
}
