using System;

namespace System.Transactions
{
	// Token: 0x02000005 RID: 5
	public class TransactionEventArgs : EventArgs
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00005A40 File Offset: 0x00004E40
		public Transaction Transaction
		{
			get
			{
				return this.transaction;
			}
		}

		// Token: 0x04000016 RID: 22
		internal Transaction transaction;
	}
}
