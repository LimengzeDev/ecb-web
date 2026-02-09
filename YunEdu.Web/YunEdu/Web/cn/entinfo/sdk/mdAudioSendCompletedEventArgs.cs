using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002A8 RID: 680
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdAudioSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013DD RID: 5085 RVA: 0x00159B8B File Offset: 0x00157D8B
		internal mdAudioSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x00159B9E File Offset: 0x00157D9E
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400213A RID: 8506
		private object[] results;
	}
}
