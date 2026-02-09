using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class QySendMessageResult : QyJsonResult
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000052B5 File Offset: 0x000034B5
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000052BD File Offset: 0x000034BD
		public string invaliduser { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000052C6 File Offset: 0x000034C6
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000052CE File Offset: 0x000034CE
		public string invalidparty { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000052D7 File Offset: 0x000034D7
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000052DF File Offset: 0x000034DF
		public string invalidtag { get; set; }
	}
}
