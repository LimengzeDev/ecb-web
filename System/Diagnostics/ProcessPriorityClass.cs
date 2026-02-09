using System;

namespace System.Diagnostics
{
	// Token: 0x020004FC RID: 1276
	public enum ProcessPriorityClass
	{
		// Token: 0x04002875 RID: 10357
		Normal = 32,
		// Token: 0x04002876 RID: 10358
		Idle = 64,
		// Token: 0x04002877 RID: 10359
		High = 128,
		// Token: 0x04002878 RID: 10360
		RealTime = 256,
		// Token: 0x04002879 RID: 10361
		BelowNormal = 16384,
		// Token: 0x0400287A RID: 10362
		AboveNormal = 32768
	}
}
