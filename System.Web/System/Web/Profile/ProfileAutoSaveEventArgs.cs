using System;

namespace System.Web.Profile
{
	// Token: 0x02000168 RID: 360
	public sealed class ProfileAutoSaveEventArgs : EventArgs
	{
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x0003B5A6 File Offset: 0x000397A6
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0003B5AE File Offset: 0x000397AE
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x0003B5B6 File Offset: 0x000397B6
		public bool ContinueWithProfileAutoSave
		{
			get
			{
				return this._ContinueSave;
			}
			set
			{
				this._ContinueSave = value;
			}
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x0003B5BF File Offset: 0x000397BF
		public ProfileAutoSaveEventArgs(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x04001524 RID: 5412
		private HttpContext _Context;

		// Token: 0x04001525 RID: 5413
		private bool _ContinueSave = true;
	}
}
