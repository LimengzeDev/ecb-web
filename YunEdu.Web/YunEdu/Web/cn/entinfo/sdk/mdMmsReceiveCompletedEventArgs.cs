using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002AC RID: 684
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdMmsReceiveCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013E9 RID: 5097 RVA: 0x00159BDB File Offset: 0x00157DDB
		internal mdMmsReceiveCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x00159BEE File Offset: 0x00157DEE
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400213C RID: 8508
		private object[] results;
	}
}
