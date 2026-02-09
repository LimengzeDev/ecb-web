using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000AD RID: 173
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class RECSMSCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600078D RID: 1933 RVA: 0x0008F89E File Offset: 0x0008DA9E
		internal RECSMSCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0008F8B4 File Offset: 0x0008DAB4
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x04000391 RID: 913
		private object[] results;
	}
}
