using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000268 RID: 616
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class RECSMSCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600131D RID: 4893 RVA: 0x0015968B File Offset: 0x0015788B
		internal RECSMSCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x0015969E File Offset: 0x0015789E
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x0400211A RID: 8474
		private object[] results;
	}
}
