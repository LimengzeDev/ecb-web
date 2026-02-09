using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002B4 RID: 692
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class bianliangCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x00159C7B File Offset: 0x00157E7B
		internal bianliangCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x00159C8E File Offset: 0x00157E8E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002140 RID: 8512
		private object[] results;
	}
}
