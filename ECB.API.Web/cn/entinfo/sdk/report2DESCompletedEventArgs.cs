using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000D9 RID: 217
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class report2DESCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000811 RID: 2065 RVA: 0x0008FDC6 File Offset: 0x0008DFC6
		internal report2DESCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0008FDDC File Offset: 0x0008DFDC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003A7 RID: 935
		private object[] results;
	}
}
