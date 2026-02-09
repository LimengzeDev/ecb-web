using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	// Token: 0x020005DD RID: 1501
	public sealed class FormsAuthenticationEventArgs : EventArgs
	{
		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x06004BF1 RID: 19441 RVA: 0x001031E4 File Offset: 0x001013E4
		// (set) Token: 0x06004BF2 RID: 19442 RVA: 0x001031EC File Offset: 0x001013EC
		public IPrincipal User
		{
			get
			{
				return this._User;
			}
			[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
			set
			{
				this._User = value;
			}
		}

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x06004BF3 RID: 19443 RVA: 0x001031F5 File Offset: 0x001013F5
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x06004BF4 RID: 19444 RVA: 0x001031FD File Offset: 0x001013FD
		public FormsAuthenticationEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x040028DE RID: 10462
		private IPrincipal _User;

		// Token: 0x040028DF RID: 10463
		private HttpContext _Context;
	}
}
