using System;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000066 RID: 102
	public class ActiveCollapseEntity
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0005FFBC File Offset: 0x0005E1BC
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0005FFD3 File Offset: 0x0005E1D3
		public string id { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0005FFDC File Offset: 0x0005E1DC
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0005FFF3 File Offset: 0x0005E1F3
		public string name { get; set; }

		// Token: 0x040001DD RID: 477
		public object[] data = new string[0];
	}
}
