using System;

namespace Newtonsoft.Json.Schema
{
	// Token: 0x0200009F RID: 159
	[Flags]
	public enum JsonSchemaType
	{
		// Token: 0x0400029A RID: 666
		None = 0,
		// Token: 0x0400029B RID: 667
		String = 1,
		// Token: 0x0400029C RID: 668
		Float = 2,
		// Token: 0x0400029D RID: 669
		Integer = 4,
		// Token: 0x0400029E RID: 670
		Boolean = 8,
		// Token: 0x0400029F RID: 671
		Object = 16,
		// Token: 0x040002A0 RID: 672
		Array = 32,
		// Token: 0x040002A1 RID: 673
		Null = 64,
		// Token: 0x040002A2 RID: 674
		Any = 127
	}
}
