using System;

namespace Newtonsoft.Json
{
	// Token: 0x020000D1 RID: 209
	public enum JsonToken
	{
		// Token: 0x04000316 RID: 790
		None,
		// Token: 0x04000317 RID: 791
		StartObject,
		// Token: 0x04000318 RID: 792
		StartArray,
		// Token: 0x04000319 RID: 793
		StartConstructor,
		// Token: 0x0400031A RID: 794
		PropertyName,
		// Token: 0x0400031B RID: 795
		Comment,
		// Token: 0x0400031C RID: 796
		Raw,
		// Token: 0x0400031D RID: 797
		Integer,
		// Token: 0x0400031E RID: 798
		Float,
		// Token: 0x0400031F RID: 799
		String,
		// Token: 0x04000320 RID: 800
		Boolean,
		// Token: 0x04000321 RID: 801
		Null,
		// Token: 0x04000322 RID: 802
		Undefined,
		// Token: 0x04000323 RID: 803
		EndObject,
		// Token: 0x04000324 RID: 804
		EndArray,
		// Token: 0x04000325 RID: 805
		EndConstructor,
		// Token: 0x04000326 RID: 806
		Date,
		// Token: 0x04000327 RID: 807
		Bytes
	}
}
