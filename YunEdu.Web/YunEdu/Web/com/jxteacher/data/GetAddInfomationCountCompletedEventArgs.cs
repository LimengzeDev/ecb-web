using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002CE RID: 718
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetAddInfomationCountCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014D2 RID: 5330 RVA: 0x0015B981 File Offset: 0x00159B81
		internal GetAddInfomationCountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x0015B994 File Offset: 0x00159B94
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002177 RID: 8567
		private object[] results;
	}
}
