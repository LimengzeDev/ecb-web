using System;

namespace System.Diagnostics
{
	// Token: 0x02000507 RID: 1287
	public enum ThreadState
	{
		// Token: 0x040028CD RID: 10445
		Initialized,
		// Token: 0x040028CE RID: 10446
		Ready,
		// Token: 0x040028CF RID: 10447
		Running,
		// Token: 0x040028D0 RID: 10448
		Standby,
		// Token: 0x040028D1 RID: 10449
		Terminated,
		// Token: 0x040028D2 RID: 10450
		Wait,
		// Token: 0x040028D3 RID: 10451
		Transition,
		// Token: 0x040028D4 RID: 10452
		Unknown
	}
}
