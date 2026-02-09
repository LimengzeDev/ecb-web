using System;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities.Json
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class QyCallBack
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00005944 File Offset: 0x00003B44
		// (set) Token: 0x0600012B RID: 299 RVA: 0x0000594C File Offset: 0x00003B4C
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string url { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00005955 File Offset: 0x00003B55
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000595D File Offset: 0x00003B5D
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string token { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00005966 File Offset: 0x00003B66
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000596E File Offset: 0x00003B6E
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string encodingaeskey { get; set; }
	}
}
