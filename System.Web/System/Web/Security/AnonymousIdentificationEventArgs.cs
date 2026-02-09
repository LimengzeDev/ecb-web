using System;

namespace System.Web.Security
{
	// Token: 0x020005D0 RID: 1488
	public sealed class AnonymousIdentificationEventArgs : EventArgs
	{
		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06004B5C RID: 19292 RVA: 0x000FFA3B File Offset: 0x000FDC3B
		// (set) Token: 0x06004B5D RID: 19293 RVA: 0x000FFA43 File Offset: 0x000FDC43
		public string AnonymousID
		{
			get
			{
				return this._AnonymousId;
			}
			set
			{
				this._AnonymousId = value;
			}
		}

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06004B5E RID: 19294 RVA: 0x000FFA4C File Offset: 0x000FDC4C
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x06004B5F RID: 19295 RVA: 0x000FFA54 File Offset: 0x000FDC54
		public AnonymousIdentificationEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x040028A2 RID: 10402
		private string _AnonymousId;

		// Token: 0x040028A3 RID: 10403
		private HttpContext _Context;
	}
}
