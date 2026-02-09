using System;

namespace System.Transactions
{
	// Token: 0x02000025 RID: 37
	internal class TransactionStateNonCommittablePromoted : TransactionStatePromotedBase
	{
		// Token: 0x06000143 RID: 323 RVA: 0x0000AE78 File Offset: 0x0000A278
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			tx.PromotedTransaction.realOletxTransaction.InternalTransaction = tx;
		}
	}
}
