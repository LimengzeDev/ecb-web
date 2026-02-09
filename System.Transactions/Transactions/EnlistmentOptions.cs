using System;

namespace System.Transactions
{
	// Token: 0x0200000A RID: 10
	[Flags]
	public enum EnlistmentOptions
	{
		// Token: 0x04000028 RID: 40
		None = 0,
		// Token: 0x04000029 RID: 41
		EnlistDuringPrepareRequired = 1
	}
}
