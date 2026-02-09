using System;

namespace YunEdu.SSO
{
	// Token: 0x02000037 RID: 55
	public class TokenInfo
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000065A8 File Offset: 0x000047A8
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000065BF File Offset: 0x000047BF
		public string tokenId { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000065C8 File Offset: 0x000047C8
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000065DF File Offset: 0x000047DF
		public DateTime CreateTime { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000065E8 File Offset: 0x000047E8
		// (set) Token: 0x0600016C RID: 364 RVA: 0x000065FF File Offset: 0x000047FF
		public string RemoteIp { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00006608 File Offset: 0x00004808
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000661F File Offset: 0x0000481F
		public string UserName { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00006628 File Offset: 0x00004828
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000663F File Offset: 0x0000483F
		public bool IsValid { get; set; }

		// Token: 0x06000171 RID: 369 RVA: 0x00006648 File Offset: 0x00004848
		public TokenInfo(WebLoginUser webuser)
		{
			this.tokenId = webuser.Token;
			this.CreateTime = webuser.LoginTime.Value;
			this.RemoteIp = webuser.LoginIP;
			this.UserName = webuser.UserName;
			this.IsValid = webuser.IsValidate;
		}
	}
}
