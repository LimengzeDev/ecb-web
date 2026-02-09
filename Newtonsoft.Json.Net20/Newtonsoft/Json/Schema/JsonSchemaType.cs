using System;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x02000061 RID: 97
	[Flags]
	public enum JsonSchemaType
	{
		// Token: 0x0400018F RID: 399
		None = 0,
		// Token: 0x04000190 RID: 400
		String = 1,
		// Token: 0x04000191 RID: 401
		Float = 2,
		// Token: 0x04000192 RID: 402
		Integer = 4,
		// Token: 0x04000193 RID: 403
		Boolean = 8,
		// Token: 0x04000194 RID: 404
		Object = 16,
		// Token: 0x04000195 RID: 405
		Array = 32,
		// Token: 0x04000196 RID: 406
		Null = 64,
		// Token: 0x04000197 RID: 407
		Any = 127
	}
}
