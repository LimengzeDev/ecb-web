using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000038 RID: 56
	[Serializable]
	public class QyGetOpenIdResult : QyJsonResult
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00005BF8 File Offset: 0x00003DF8
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00005C00 File Offset: 0x00003E00
		public string openid { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00005C09 File Offset: 0x00003E09
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00005C11 File Offset: 0x00003E11
		public string appid { get; set; }
	}
}
