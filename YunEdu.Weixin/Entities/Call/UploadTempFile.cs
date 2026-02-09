using System;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class UploadTempFile : QyJsonResult
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00005309 File Offset: 0x00003509
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00005311 File Offset: 0x00003511
		public FileType type { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000531A File Offset: 0x0000351A
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00005322 File Offset: 0x00003522
		public string media_id { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000532B File Offset: 0x0000352B
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00005333 File Offset: 0x00003533
		public string created_at { get; set; }
	}
}
