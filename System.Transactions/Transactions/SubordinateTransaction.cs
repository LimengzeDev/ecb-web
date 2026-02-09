using System;

namespace System.Transactions
{
	// Token: 0x02000068 RID: 104
	[Serializable]
	public sealed class SubordinateTransaction : Transaction
	{
		// Token: 0x06000328 RID: 808 RVA: 0x00010C14 File Offset: 0x00010014
		public SubordinateTransaction(IsolationLevel isoLevel, ISimpleTransactionSuperior superior) : base(isoLevel, superior)
		{
		}
	}
}
