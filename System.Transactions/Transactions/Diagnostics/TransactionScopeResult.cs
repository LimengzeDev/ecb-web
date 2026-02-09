using System;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200008C RID: 140
	internal enum TransactionScopeResult
	{
		// Token: 0x040001C9 RID: 457
		CreatedTransaction,
		// Token: 0x040001CA RID: 458
		UsingExistingCurrent,
		// Token: 0x040001CB RID: 459
		TransactionPassed,
		// Token: 0x040001CC RID: 460
		DependentTransactionPassed,
		// Token: 0x040001CD RID: 461
		NoTransaction
	}
}
