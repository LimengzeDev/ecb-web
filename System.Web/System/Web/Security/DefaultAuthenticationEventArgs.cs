using System;

namespace System.Web.Security
{
	// Token: 0x020005E3 RID: 1507
	public sealed class DefaultAuthenticationEventArgs : EventArgs
	{
		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x06004C1E RID: 19486 RVA: 0x00103FE2 File Offset: 0x001021E2
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x06004C1F RID: 19487 RVA: 0x00103FEA File Offset: 0x001021EA
		public DefaultAuthenticationEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x040028F3 RID: 10483
		private HttpContext _Context;
	}
}
