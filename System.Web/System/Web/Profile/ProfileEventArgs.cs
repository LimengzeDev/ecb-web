using System;

namespace System.Web.Profile
{
	// Token: 0x0200015F RID: 351
	public sealed class ProfileEventArgs : EventArgs
	{
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x0003A6F1 File Offset: 0x000388F1
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0003A6F9 File Offset: 0x000388F9
		// (set) Token: 0x060013EC RID: 5100 RVA: 0x0003A701 File Offset: 0x00038901
		public ProfileBase Profile
		{
			get
			{
				return this._Profile;
			}
			set
			{
				this._Profile = value;
			}
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0003A70A File Offset: 0x0003890A
		public ProfileEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x04001507 RID: 5383
		private HttpContext _Context;

		// Token: 0x04001508 RID: 5384
		private ProfileBase _Profile;
	}
}
