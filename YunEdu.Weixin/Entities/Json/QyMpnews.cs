using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities.Json
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class QyMpnews
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00005A0E File Offset: 0x00003C0E
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00005A16 File Offset: 0x00003C16
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string media_id { get; set; }

		// Token: 0x0400016B RID: 363
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public List<QyArticlesMpnews> articles = new List<QyArticlesMpnews>();
	}
}
