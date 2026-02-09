using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000ED RID: 237
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class mdAudioSendCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x0009001E File Offset: 0x0008E21E
		internal mdAudioSendCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00090034 File Offset: 0x0008E234
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040003B1 RID: 945
		private object[] results;
	}
}
