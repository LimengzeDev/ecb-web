using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000009 RID: 9
	internal abstract class BsonToken
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006A RID: 106
		public abstract BsonType Type { get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000042B9 File Offset: 0x000024B9
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000042C1 File Offset: 0x000024C1
		public BsonToken Parent { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000042CA File Offset: 0x000024CA
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000042D2 File Offset: 0x000024D2
		public int CalculatedSize { get; set; }
	}
}
