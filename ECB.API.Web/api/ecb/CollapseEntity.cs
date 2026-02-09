using System;
using System.Collections.Generic;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000065 RID: 101
	public class CollapseEntity
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0005FF28 File Offset: 0x0005E128
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0005FF3F File Offset: 0x0005E13F
		public string name { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0005FF48 File Offset: 0x0005E148
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0005FF5F File Offset: 0x0005E15F
		public string id { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0005FF68 File Offset: 0x0005E168
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0005FF7F File Offset: 0x0005E17F
		public string parentId { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0005FF88 File Offset: 0x0005E188
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0005FF9F File Offset: 0x0005E19F
		public string path { get; set; }

		// Token: 0x040001D8 RID: 472
		public List<CollapseEntity> childs = new List<CollapseEntity>();
	}
}
