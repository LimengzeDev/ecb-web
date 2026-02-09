using System;
using System.Collections;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D3 RID: 211
	internal class OletxInternalResourceManager
	{
		// Token: 0x060005DA RID: 1498 RVA: 0x0001E744 File Offset: 0x0001DB44
		internal OletxInternalResourceManager(OletxTransactionManager oletxTm)
		{
			this.oletxTm = oletxTm;
			this.myGuid = Guid.NewGuid();
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0001E76C File Offset: 0x0001DB6C
		public void TMDown()
		{
			this.resourceManagerShim = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxInternalResourceManager.TMDown");
			}
			Hashtable hashtable = null;
			object syncRoot = TransactionManager.PromotedTransactionTable.SyncRoot;
			lock (syncRoot)
			{
				hashtable = (Hashtable)TransactionManager.PromotedTransactionTable.Clone();
			}
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				WeakReference weakReference = (WeakReference)enumerator.Value;
				if (weakReference != null)
				{
					Transaction transaction = (Transaction)weakReference.Target;
					if (null != transaction)
					{
						RealOletxTransaction realOletxTransaction = transaction.internalTransaction.PromotedTransaction.realOletxTransaction;
						if (realOletxTransaction.OletxTransactionManagerInstance == this.oletxTm)
						{
							realOletxTransaction.TMDown();
						}
					}
				}
			}
			Hashtable hashtable2 = null;
			if (OletxTransactionManager.resourceManagerHashTable != null)
			{
				OletxTransactionManager.resourceManagerHashTableLock.AcquireReaderLock(-1);
				try
				{
					hashtable2 = (Hashtable)OletxTransactionManager.resourceManagerHashTable.Clone();
				}
				finally
				{
					OletxTransactionManager.resourceManagerHashTableLock.ReleaseReaderLock();
				}
			}
			if (hashtable2 != null)
			{
				enumerator = hashtable2.GetEnumerator();
				while (enumerator.MoveNext())
				{
					OletxResourceManager oletxResourceManager = (OletxResourceManager)enumerator.Value;
					if (oletxResourceManager != null)
					{
						oletxResourceManager.TMDownFromInternalRM(this.oletxTm);
					}
				}
			}
			this.oletxTm.dtcTransactionManagerLock.AcquireWriterLock(-1);
			try
			{
				this.oletxTm.ReinitializeProxy();
			}
			finally
			{
				this.oletxTm.dtcTransactionManagerLock.ReleaseWriterLock();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxInternalResourceManager.TMDown");
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001E934 File Offset: 0x0001DD34
		internal Guid Identifier
		{
			get
			{
				return this.myGuid;
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001E948 File Offset: 0x0001DD48
		internal void CallReenlistComplete()
		{
			this.resourceManagerShim.ReenlistComplete();
		}

		// Token: 0x04000309 RID: 777
		private OletxTransactionManager oletxTm;

		// Token: 0x0400030A RID: 778
		private Guid myGuid;

		// Token: 0x0400030B RID: 779
		internal IResourceManagerShim resourceManagerShim;
	}
}
