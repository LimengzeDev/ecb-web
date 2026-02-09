using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000E1 RID: 225
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class fileMTCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000829 RID: 2089 RVA: 0x0008FEB6 File Offset: 0x0008E0B6
		internal fileMTCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0008FECC File Offset: 0x0008E0CC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003AB RID: 939
		private object[] results;
	}
}
