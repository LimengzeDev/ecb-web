using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class JsApiTicketResult : QyJsonResult
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00005B99 File Offset: 0x00003D99
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00005BA1 File Offset: 0x00003DA1
		public string ticket { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00005BAA File Offset: 0x00003DAA
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00005BB2 File Offset: 0x00003DB2
		public int expires_in { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00005BBB File Offset: 0x00003DBB
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00005BC3 File Offset: 0x00003DC3
		public DateTime createTime { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00005BCC File Offset: 0x00003DCC
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00005BD4 File Offset: 0x00003DD4
		public DateTime ExpiresTime { get; set; }
	}
}
