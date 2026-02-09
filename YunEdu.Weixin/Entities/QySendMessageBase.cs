using System;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class QySendMessageBase
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000569F File Offset: 0x0000389F
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x000056A7 File Offset: 0x000038A7
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string touser { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000056B0 File Offset: 0x000038B0
		// (set) Token: 0x060000EB RID: 235 RVA: 0x000056B8 File Offset: 0x000038B8
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string toparty { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000056C1 File Offset: 0x000038C1
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000056C9 File Offset: 0x000038C9
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string totag { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000056D2 File Offset: 0x000038D2
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000056DA File Offset: 0x000038DA
		public string msgtype { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000056E3 File Offset: 0x000038E3
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000056EB File Offset: 0x000038EB
		public string agentid { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000056F4 File Offset: 0x000038F4
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000056FC File Offset: 0x000038FC
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string safe { get; set; }
	}
}
