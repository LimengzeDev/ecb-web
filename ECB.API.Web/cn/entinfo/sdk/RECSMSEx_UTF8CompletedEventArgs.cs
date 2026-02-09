using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000B3 RID: 179
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class RECSMSEx_UTF8CompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600079F RID: 1951 RVA: 0x0008F952 File Offset: 0x0008DB52
		internal RECSMSEx_UTF8CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0008F968 File Offset: 0x0008DB68
		public MOBody[] Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (MOBody[])this.results[0];
			}
		}

		// Token: 0x04000394 RID: 916
		private object[] results;
	}
}
