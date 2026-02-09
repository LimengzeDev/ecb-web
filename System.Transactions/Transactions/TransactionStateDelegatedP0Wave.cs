using System;

namespace System.Transactions
{
	// Token: 0x0200003F RID: 63
	internal class TransactionStateDelegatedP0Wave : TransactionStatePromotedP0Wave
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0000DA34 File Offset: 0x0000CE34
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
			TransactionState._TransactionStateDelegatedCommitting.EnterState(tx);
		}
	}
}
