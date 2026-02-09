using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000E5 RID: 229
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdMmsSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000835 RID: 2101 RVA: 0x0008FF2E File Offset: 0x0008E12E
		internal mdMmsSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x0008FF44 File Offset: 0x0008E144
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003AD RID: 941
		private object[] results;
	}
}
