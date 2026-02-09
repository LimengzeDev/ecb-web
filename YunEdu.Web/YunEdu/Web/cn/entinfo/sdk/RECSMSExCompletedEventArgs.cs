using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200026A RID: 618
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class RECSMSExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001323 RID: 4899 RVA: 0x001596B3 File Offset: 0x001578B3
		internal RECSMSExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x001596C6 File Offset: 0x001578C6
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x0400211B RID: 8475
		private object[] results;
	}
}
