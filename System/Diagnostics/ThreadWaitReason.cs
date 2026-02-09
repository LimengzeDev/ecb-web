using System;

namespace System.Diagnostics
{
	// Token: 0x02000508 RID: 1288
	public enum ThreadWaitReason
	{
		// Token: 0x040028D6 RID: 10454
		Executive,
		// Token: 0x040028D7 RID: 10455
		FreePage,
		// Token: 0x040028D8 RID: 10456
		PageIn,
		// Token: 0x040028D9 RID: 10457
		SystemAllocation,
		// Token: 0x040028DA RID: 10458
		ExecutionDelay,
		// Token: 0x040028DB RID: 10459
		Suspended,
		// Token: 0x040028DC RID: 10460
		UserRequest,
		// Token: 0x040028DD RID: 10461
		EventPairHigh,
		// Token: 0x040028DE RID: 10462
		EventPairLow,
		// Token: 0x040028DF RID: 10463
		LpcReceive,
		// Token: 0x040028E0 RID: 10464
		LpcReply,
		// Token: 0x040028E1 RID: 10465
		VirtualMemory,
		// Token: 0x040028E2 RID: 10466
		PageOut,
		// Token: 0x040028E3 RID: 10467
		Unknown
	}
}
