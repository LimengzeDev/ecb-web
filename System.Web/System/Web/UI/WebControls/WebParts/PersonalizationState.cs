using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200055D RID: 1373
	public abstract class PersonalizationState
	{
		// Token: 0x060045C6 RID: 17862 RVA: 0x000E61A8 File Offset: 0x000E43A8
		protected PersonalizationState(WebPartManager webPartManager)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			this._webPartManager = webPartManager;
		}

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x060045C7 RID: 17863 RVA: 0x000E61C5 File Offset: 0x000E43C5
		public bool IsDirty
		{
			get
			{
				return this._dirty;
			}
		}

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x060045C8 RID: 17864
		public abstract bool IsEmpty { get; }

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x060045C9 RID: 17865 RVA: 0x000E61CD File Offset: 0x000E43CD
		public WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		// Token: 0x060045CA RID: 17866
		public abstract void ApplyWebPartPersonalization(WebPart webPart);

		// Token: 0x060045CB RID: 17867
		public abstract void ApplyWebPartManagerPersonalization();

		// Token: 0x060045CC RID: 17868
		public abstract void ExtractWebPartPersonalization(WebPart webPart);

		// Token: 0x060045CD RID: 17869
		public abstract void ExtractWebPartManagerPersonalization();

		// Token: 0x060045CE RID: 17870
		public abstract string GetAuthorizationFilter(string webPartID);

		// Token: 0x060045CF RID: 17871 RVA: 0x000E61D5 File Offset: 0x000E43D5
		protected void SetDirty()
		{
			this._dirty = true;
		}

		// Token: 0x060045D0 RID: 17872
		public abstract void SetWebPartDirty(WebPart webPart);

		// Token: 0x060045D1 RID: 17873
		public abstract void SetWebPartManagerDirty();

		// Token: 0x060045D2 RID: 17874 RVA: 0x000E61DE File Offset: 0x000E43DE
		protected void ValidateWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (!this._webPartManager.WebParts.Contains(webPart))
			{
				throw new ArgumentException(SR.GetString("UnknownWebPart"), "webPart");
			}
		}

		// Token: 0x0400267A RID: 9850
		private WebPartManager _webPartManager;

		// Token: 0x0400267B RID: 9851
		private bool _dirty;
	}
}
