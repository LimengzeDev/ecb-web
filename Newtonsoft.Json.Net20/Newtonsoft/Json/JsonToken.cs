using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200007F RID: 127
	public enum JsonToken
	{
		// Token: 0x040001DB RID: 475
		None,
		// Token: 0x040001DC RID: 476
		StartObject,
		// Token: 0x040001DD RID: 477
		StartArray,
		// Token: 0x040001DE RID: 478
		StartConstructor,
		// Token: 0x040001DF RID: 479
		PropertyName,
		// Token: 0x040001E0 RID: 480
		Comment,
		// Token: 0x040001E1 RID: 481
		Raw,
		// Token: 0x040001E2 RID: 482
		Integer,
		// Token: 0x040001E3 RID: 483
		Float,
		// Token: 0x040001E4 RID: 484
		String,
		// Token: 0x040001E5 RID: 485
		Boolean,
		// Token: 0x040001E6 RID: 486
		Null,
		// Token: 0x040001E7 RID: 487
		Undefined,
		// Token: 0x040001E8 RID: 488
		EndObject,
		// Token: 0x040001E9 RID: 489
		EndArray,
		// Token: 0x040001EA RID: 490
		EndConstructor,
		// Token: 0x040001EB RID: 491
		Date,
		// Token: 0x040001EC RID: 492
		Bytes
	}
}
