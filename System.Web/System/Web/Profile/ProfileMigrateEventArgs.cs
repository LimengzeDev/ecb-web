using System;

namespace System.Web.Profile
{
	// Token: 0x02000166 RID: 358
	public sealed class ProfileMigrateEventArgs : EventArgs
	{
		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x0003B580 File Offset: 0x00039780
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x0003B588 File Offset: 0x00039788
		public string AnonymousID
		{
			get
			{
				return this._AnonymousId;
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0003B590 File Offset: 0x00039790
		public ProfileMigrateEventArgs(HttpContext context, string anonymousId)
		{
			this._Context = context;
			this._AnonymousId = anonymousId;
		}

		// Token: 0x04001522 RID: 5410
		private HttpContext _Context;

		// Token: 0x04001523 RID: 5411
		private string _AnonymousId;
	}
}
