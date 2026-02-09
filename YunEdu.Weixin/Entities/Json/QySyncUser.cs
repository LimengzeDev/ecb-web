using System;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities.Json
{
	// Token: 0x02000031 RID: 49
	[Serializable]
	public class QySyncUser
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005A45 File Offset: 0x00003C45
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00005A4D File Offset: 0x00003C4D
		public string media_id { get; set; }

		// Token: 0x0400016E RID: 366
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public QyCallBack callback = new QyCallBack();
	}
}
