using System;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x02000043 RID: 67
	public enum DOPERType : byte
	{
		// Token: 0x04000113 RID: 275
		FilterCondition,
		// Token: 0x04000114 RID: 276
		RKNumber = 2,
		// Token: 0x04000115 RID: 277
		IEEENumber = 4,
		// Token: 0x04000116 RID: 278
		String = 6,
		// Token: 0x04000117 RID: 279
		BooleanOrErrors = 8,
		// Token: 0x04000118 RID: 280
		MatchAllBlanks = 12,
		// Token: 0x04000119 RID: 281
		MatchNoneBlank = 14
	}
}
