using System;

namespace System.Transactions
{
	// Token: 0x02000007 RID: 7
	public enum IsolationLevel
	{
		// Token: 0x04000018 RID: 24
		Serializable,
		// Token: 0x04000019 RID: 25
		RepeatableRead,
		// Token: 0x0400001A RID: 26
		ReadCommitted,
		// Token: 0x0400001B RID: 27
		ReadUncommitted,
		// Token: 0x0400001C RID: 28
		Snapshot,
		// Token: 0x0400001D RID: 29
		Chaos,
		// Token: 0x0400001E RID: 30
		Unspecified
	}
}
