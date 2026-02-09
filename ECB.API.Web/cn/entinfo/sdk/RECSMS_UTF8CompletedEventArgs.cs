using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000B1 RID: 177
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class RECSMS_UTF8CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000799 RID: 1945 RVA: 0x0008F916 File Offset: 0x0008DB16
		internal RECSMS_UTF8CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0008F92C File Offset: 0x0008DB2C
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x04000393 RID: 915
		private object[] results;
	}
}
