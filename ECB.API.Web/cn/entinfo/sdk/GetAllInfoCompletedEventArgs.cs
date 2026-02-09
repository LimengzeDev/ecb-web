using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x020000BD RID: 189
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	public class GetAllInfoCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x060007BD RID: 1981 RVA: 0x0008FA7E File Offset: 0x0008DC7E
		internal GetAllInfoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0008FA94 File Offset: 0x0008DC94
		public RegistryInfo Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (RegistryInfo)this.results[0];
			}
		}

		// Token: 0x04000399 RID: 921
		private object[] results;
	}
}
