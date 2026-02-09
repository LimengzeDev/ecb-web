using System;

namespace ECB.API.Service
{
	// Token: 0x02000007 RID: 7
	public class XingeResult
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00005F88 File Offset: 0x00004188
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00005F90 File Offset: 0x00004190
		public string seq { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00005F99 File Offset: 0x00004199
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00005FA1 File Offset: 0x000041A1
		public string push_id { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00005FAA File Offset: 0x000041AA
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00005FB2 File Offset: 0x000041B2
		public string ret_code { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00005FBB File Offset: 0x000041BB
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00005FC3 File Offset: 0x000041C3
		public string environment { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00005FCC File Offset: 0x000041CC
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00005FD4 File Offset: 0x000041D4
		public string err_msg { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00005FDD File Offset: 0x000041DD
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00005FE5 File Offset: 0x000041E5
		public string result { get; set; }
	}
}
