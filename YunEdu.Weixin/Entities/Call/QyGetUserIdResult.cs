using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000039 RID: 57
	[Serializable]
	public class QyGetUserIdResult : QyJsonResult
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00005C22 File Offset: 0x00003E22
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00005C2A File Offset: 0x00003E2A
		public string UserId { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00005C33 File Offset: 0x00003E33
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00005C3B File Offset: 0x00003E3B
		public string DeviceId { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00005C44 File Offset: 0x00003E44
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00005C4C File Offset: 0x00003E4C
		public string OpenId { get; set; }
	}
}
