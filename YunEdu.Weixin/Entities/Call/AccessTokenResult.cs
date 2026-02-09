using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class AccessTokenResult : QyJsonResult
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00005258 File Offset: 0x00003458
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00005260 File Offset: 0x00003460
		public string corpId { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00005269 File Offset: 0x00003469
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00005271 File Offset: 0x00003471
		public string access_token { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000527A File Offset: 0x0000347A
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00005282 File Offset: 0x00003482
		public int expires_in { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000528B File Offset: 0x0000348B
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00005293 File Offset: 0x00003493
		public DateTime createTime { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000529C File Offset: 0x0000349C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000052A4 File Offset: 0x000034A4
		public DateTime ExpiresTime { get; set; }
	}
}
