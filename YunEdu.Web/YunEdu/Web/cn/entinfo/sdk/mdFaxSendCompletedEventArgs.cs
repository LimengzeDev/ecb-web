using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002AA RID: 682
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	public class mdFaxSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013E3 RID: 5091 RVA: 0x00159BB3 File Offset: 0x00157DB3
		internal mdFaxSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x00159BC6 File Offset: 0x00157DC6
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400213B RID: 8507
		private object[] results;
	}
}
