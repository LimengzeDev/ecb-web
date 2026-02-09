using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x02000294 RID: 660
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class report2DESCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013A1 RID: 5025 RVA: 0x001599FB File Offset: 0x00157BFB
		internal report2DESCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x00159A0E File Offset: 0x00157C0E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002130 RID: 8496
		private object[] results;
	}
}
