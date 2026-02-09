using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x0200009B RID: 155
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class SendSMSEx_RCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x0008F682 File Offset: 0x0008D882
		internal SendSMSEx_RCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0008F698 File Offset: 0x0008D898
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04000388 RID: 904
		private object[] results;
	}
}
