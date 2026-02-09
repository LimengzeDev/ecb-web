using System;

namespace System.Diagnostics
{
	// Token: 0x020004B3 RID: 1203
	[Flags]
	public enum TraceOptions
	{
		// Token: 0x040026D7 RID: 9943
		None = 0,
		// Token: 0x040026D8 RID: 9944
		LogicalOperationStack = 1,
		// Token: 0x040026D9 RID: 9945
		DateTime = 2,
		// Token: 0x040026DA RID: 9946
		Timestamp = 4,
		// Token: 0x040026DB RID: 9947
		ProcessId = 8,
		// Token: 0x040026DC RID: 9948
		ThreadId = 16,
		// Token: 0x040026DD RID: 9949
		Callstack = 32
	}
}
