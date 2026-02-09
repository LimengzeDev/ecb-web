using System;

namespace NPOI.HSSF.Record.AutoFilter
{
	// Token: 0x020001B2 RID: 434
	public enum DOPERType : byte
	{
		// Token: 0x04000879 RID: 2169
		FilterCondition,
		// Token: 0x0400087A RID: 2170
		RKNumber = 2,
		// Token: 0x0400087B RID: 2171
		IEEENumber = 4,
		// Token: 0x0400087C RID: 2172
		String = 6,
		// Token: 0x0400087D RID: 2173
		BooleanOrErrors = 8,
		// Token: 0x0400087E RID: 2174
		MatchAllBlanks = 12,
		// Token: 0x0400087F RID: 2175
		MatchNoneBlank = 14
	}
}
