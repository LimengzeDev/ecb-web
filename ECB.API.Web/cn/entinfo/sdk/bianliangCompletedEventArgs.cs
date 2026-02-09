using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000F9 RID: 249
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class bianliangCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000871 RID: 2161 RVA: 0x00090186 File Offset: 0x0008E386
		internal bianliangCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0009019C File Offset: 0x0008E39C
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003B7 RID: 951
		private object[] results;
	}
}
