using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000005 RID: 5
	internal enum BsonType : sbyte
	{
		// Token: 0x0400001A RID: 26
		Number = 1,
		// Token: 0x0400001B RID: 27
		String,
		// Token: 0x0400001C RID: 28
		Object,
		// Token: 0x0400001D RID: 29
		Array,
		// Token: 0x0400001E RID: 30
		Binary,
		// Token: 0x0400001F RID: 31
		Undefined,
		// Token: 0x04000020 RID: 32
		Oid,
		// Token: 0x04000021 RID: 33
		Boolean,
		// Token: 0x04000022 RID: 34
		Date,
		// Token: 0x04000023 RID: 35
		Null,
		// Token: 0x04000024 RID: 36
		Regex,
		// Token: 0x04000025 RID: 37
		Reference,
		// Token: 0x04000026 RID: 38
		Code,
		// Token: 0x04000027 RID: 39
		Symbol,
		// Token: 0x04000028 RID: 40
		CodeWScope,
		// Token: 0x04000029 RID: 41
		Integer,
		// Token: 0x0400002A RID: 42
		TimeStamp,
		// Token: 0x0400002B RID: 43
		Long,
		// Token: 0x0400002C RID: 44
		MinKey = -1,
		// Token: 0x0400002D RID: 45
		MaxKey = 127
	}
}
