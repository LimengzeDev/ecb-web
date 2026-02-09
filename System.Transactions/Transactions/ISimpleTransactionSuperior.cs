using System;

namespace System.Transactions
{
	// Token: 0x02000067 RID: 103
	public interface ISimpleTransactionSuperior : ITransactionPromoter
	{
		// Token: 0x06000327 RID: 807
		void Rollback();
	}
}
