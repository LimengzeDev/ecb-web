using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002EB RID: 747
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetCountryCountyCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015B6 RID: 5558 RVA: 0x0015D8C9 File Offset: 0x0015BAC9
		internal GetCountryCountyCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0015D8DC File Offset: 0x0015BADC
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x040021B2 RID: 8626
		private object[] results;
	}
}
