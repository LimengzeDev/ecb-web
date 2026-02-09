using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200000D RID: 13
	internal class BsonString : BsonValue
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000043B9 File Offset: 0x000025B9
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000043C1 File Offset: 0x000025C1
		public int ByteCount { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000043CA File Offset: 0x000025CA
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000043D2 File Offset: 0x000025D2
		public bool IncludeLength { get; set; }

		// Token: 0x06000081 RID: 129 RVA: 0x000043DB File Offset: 0x000025DB
		public BsonString(object value, bool includeLength) : base(value, BsonType.String)
		{
			this.IncludeLength = includeLength;
		}
	}
}
