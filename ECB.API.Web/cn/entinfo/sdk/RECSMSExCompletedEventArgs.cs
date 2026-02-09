using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000AF RID: 175
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class RECSMSExCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000793 RID: 1939 RVA: 0x0008F8DA File Offset: 0x0008DADA
		internal RECSMSExCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0008F8F0 File Offset: 0x0008DAF0
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x04000392 RID: 914
		private object[] results;
	}
}
