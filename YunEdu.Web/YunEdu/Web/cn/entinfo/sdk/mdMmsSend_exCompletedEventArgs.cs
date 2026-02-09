using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x020002A2 RID: 674
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class mdMmsSend_exCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060013CB RID: 5067 RVA: 0x00159B13 File Offset: 0x00157D13
		internal mdMmsSend_exCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x00159B26 File Offset: 0x00157D26
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002137 RID: 8503
		private object[] results;
	}
}
