using System;

namespace Xkw.OpenAuth
{
	// Token: 0x0200023B RID: 571
	public abstract class OpenAuthClient
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x00152B90 File Offset: 0x00150D90
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x00152B98 File Offset: 0x00150D98
		public string ClientName { get; protected set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x00152BA1 File Offset: 0x00150DA1
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x00152BA9 File Offset: 0x00150DA9
		public string AppKey { get; protected set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x00152BB2 File Offset: 0x00150DB2
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x00152BBA File Offset: 0x00150DBA
		public string AppSecret { get; protected set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x00152BC3 File Offset: 0x00150DC3
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x00152BCB File Offset: 0x00150DCB
		public string RedirectUrl { get; set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x00152BD4 File Offset: 0x00150DD4
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x00152BDC File Offset: 0x00150DDC
		public string AccessToken { get; set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x00152BE5 File Offset: 0x00150DE5
		public bool IsAuthorized
		{
			get
			{
				return this.isAccessTokenSet && !string.IsNullOrEmpty(this.AccessToken);
			}
		}

		// Token: 0x060010BC RID: 4284
		public abstract string GetAuthorizationUrl();

		// Token: 0x060010BD RID: 4285
		public abstract void GetAccessTokenByCode(string code);

		// Token: 0x060010BE RID: 4286 RVA: 0x00152BFF File Offset: 0x00150DFF
		public OpenAuthClient(string clientId, string appSecret, string redirectUrl, string accessToken = null)
		{
			this.AppKey = clientId;
			this.AppSecret = appSecret;
			this.RedirectUrl = redirectUrl;
			this.AccessToken = accessToken;
			if (!string.IsNullOrEmpty(accessToken))
			{
				this.isAccessTokenSet = true;
			}
		}

		// Token: 0x0400202C RID: 8236
		protected bool isAccessTokenSet;
	}
}
