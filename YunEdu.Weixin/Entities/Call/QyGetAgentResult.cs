using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class QyGetAgentResult : QyJsonResult
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000570D File Offset: 0x0000390D
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00005715 File Offset: 0x00003915
		public int agentid { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000571E File Offset: 0x0000391E
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00005726 File Offset: 0x00003926
		public string name { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000572F File Offset: 0x0000392F
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00005737 File Offset: 0x00003937
		public string square_logo_url { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00005740 File Offset: 0x00003940
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00005748 File Offset: 0x00003948
		public string round_logo_url { get; set; }
	}
}
