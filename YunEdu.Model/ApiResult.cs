using System;

namespace YunEdu.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class ApiResult
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00001050
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00001058
		public int code { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002061 File Offset: 0x00001061
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002069 File Offset: 0x00001069
		public string msg { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002072 File Offset: 0x00001072
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000207A File Offset: 0x0000107A
		public string data { get; set; }
	}
}
