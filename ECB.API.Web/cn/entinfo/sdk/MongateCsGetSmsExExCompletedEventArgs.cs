using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000F5 RID: 245
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class MongateCsGetSmsExExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000865 RID: 2149 RVA: 0x0009010E File Offset: 0x0008E30E
		internal MongateCsGetSmsExExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00090124 File Offset: 0x0008E324
		public string[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string[])this.results[0];
			}
		}

		// Token: 0x040003B5 RID: 949
		private object[] results;
	}
}
