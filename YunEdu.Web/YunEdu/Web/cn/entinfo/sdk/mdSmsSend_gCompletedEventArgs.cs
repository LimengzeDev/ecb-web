using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200028A RID: 650
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdSmsSend_gCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001383 RID: 4995 RVA: 0x00159933 File Offset: 0x00157B33
		internal mdSmsSend_gCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x00159946 File Offset: 0x00157B46
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400212B RID: 8491
		private object[] results;
	}
}
