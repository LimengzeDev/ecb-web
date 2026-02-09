using System;
using System.Collections;

namespace System.Transactions
{
	// Token: 0x02000016 RID: 22
	internal sealed class FinalizedObject : IDisposable
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00008068 File Offset: 0x00007468
		internal FinalizedObject(InternalTransaction internalTransaction, Guid identifier)
		{
			this.internalTransaction = internalTransaction;
			this.identifier = identifier;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000808C File Offset: 0x0000748C
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
			Hashtable promotedTransactionTable = TransactionManager.PromotedTransactionTable;
			Hashtable obj = promotedTransactionTable;
			lock (obj)
			{
				WeakReference weakReference = (WeakReference)promotedTransactionTable[this.identifier];
				if (weakReference != null && weakReference.Target != null)
				{
					weakReference.Target = null;
				}
				promotedTransactionTable.Remove(this.identifier);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00008118 File Offset: 0x00007518
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000812C File Offset: 0x0000752C
		~FinalizedObject()
		{
			this.Dispose(false);
		}

		// Token: 0x0400006E RID: 110
		private Guid identifier;

		// Token: 0x0400006F RID: 111
		private InternalTransaction internalTransaction;
	}
}
