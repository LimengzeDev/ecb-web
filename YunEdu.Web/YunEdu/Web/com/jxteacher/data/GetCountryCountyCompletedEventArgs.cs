using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.com.jxteacher.data
{
	// Token: 0x020002BE RID: 702
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetCountryCountyCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060014A2 RID: 5282 RVA: 0x0015B841 File Offset: 0x00159A41
		internal GetCountryCountyCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x0015B854 File Offset: 0x00159A54
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x0400216F RID: 8559
		private object[] results;
	}
}
