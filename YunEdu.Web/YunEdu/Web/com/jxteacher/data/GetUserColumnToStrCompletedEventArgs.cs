using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002C6 RID: 710
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	public class GetUserColumnToStrCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014BA RID: 5306 RVA: 0x0015B8E1 File Offset: 0x00159AE1
		internal GetUserColumnToStrCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x0015B8F4 File Offset: 0x00159AF4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x04002173 RID: 8563
		private object[] results;
	}
}
