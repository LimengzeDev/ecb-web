using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

namespace YunEdu.Web.localhost
{
	// Token: 0x020002E8 RID: 744
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	public class GetTeacherInfomationCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060015AC RID: 5548 RVA: 0x0015D8A1 File Offset: 0x0015BAA1
		internal GetTeacherInfomationCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x0015D8B4 File Offset: 0x0015BAB4
		public DataSet Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (DataSet)this.results[0];
			}
		}

		// Token: 0x040021B1 RID: 8625
		private object[] results;
	}
}
