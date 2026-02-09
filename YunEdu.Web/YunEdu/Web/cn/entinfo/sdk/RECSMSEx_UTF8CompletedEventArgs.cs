using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200026E RID: 622
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class RECSMSEx_UTF8CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600132F RID: 4911 RVA: 0x00159703 File Offset: 0x00157903
		internal RECSMSEx_UTF8CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x00159716 File Offset: 0x00157916
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x0400211D RID: 8477
		private object[] results;
	}
}
