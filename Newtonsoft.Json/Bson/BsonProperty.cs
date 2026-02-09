using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200000F RID: 15
	internal class BsonProperty
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004434 File Offset: 0x00002634
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000443C File Offset: 0x0000263C
		public BsonString Name { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004445 File Offset: 0x00002645
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000444D File Offset: 0x0000264D
		public BsonToken Value { get; set; }
	}
}
