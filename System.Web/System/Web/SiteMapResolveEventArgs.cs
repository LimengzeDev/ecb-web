using System;

namespace System.Web
{
	// Token: 0x020000F5 RID: 245
	public class SiteMapResolveEventArgs : EventArgs
	{
		// Token: 0x06000E94 RID: 3732 RVA: 0x00029A71 File Offset: 0x00027C71
		public SiteMapResolveEventArgs(HttpContext context, SiteMapProvider provider)
		{
			this._context = context;
			this._provider = provider;
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00029A87 File Offset: 0x00027C87
		public SiteMapProvider Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00029A8F File Offset: 0x00027C8F
		public HttpContext Context
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x040005A7 RID: 1447
		private HttpContext _context;

		// Token: 0x040005A8 RID: 1448
		private SiteMapProvider _provider;
	}
}
