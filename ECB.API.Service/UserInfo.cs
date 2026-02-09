using System;

namespace ECB.API.Service
{
	// Token: 0x02000004 RID: 4
	public class UserInfo
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00005EBC File Offset: 0x000040BC
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00005EC4 File Offset: 0x000040C4
		public string ClientType { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00005ECD File Offset: 0x000040CD
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00005ED5 File Offset: 0x000040D5
		public string UserId { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00005EDE File Offset: 0x000040DE
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00005EE6 File Offset: 0x000040E6
		public string Cname { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00005EEF File Offset: 0x000040EF
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00005EF7 File Offset: 0x000040F7
		public string ClientId { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00005F00 File Offset: 0x00004100
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00005F08 File Offset: 0x00004108
		public int GroupId { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00005F11 File Offset: 0x00004111
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00005F19 File Offset: 0x00004119
		public int ModelType { get; set; }
	}
}
