using System;

namespace System.Diagnostics
{
	// Token: 0x02000506 RID: 1286
	public enum ThreadPriorityLevel
	{
		// Token: 0x040028C5 RID: 10437
		Idle = -15,
		// Token: 0x040028C6 RID: 10438
		Lowest = -2,
		// Token: 0x040028C7 RID: 10439
		BelowNormal,
		// Token: 0x040028C8 RID: 10440
		Normal,
		// Token: 0x040028C9 RID: 10441
		AboveNormal,
		// Token: 0x040028CA RID: 10442
		Highest,
		// Token: 0x040028CB RID: 10443
		TimeCritical = 15
	}
}
