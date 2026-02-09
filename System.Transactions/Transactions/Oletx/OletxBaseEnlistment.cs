using System;
using System.Threading;

namespace System.Transactions.Oletx
{
	// Token: 0x020000CE RID: 206
	internal abstract class OletxBaseEnlistment
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001BFF0 File Offset: 0x0001B3F0
		internal OletxTransaction OletxTransaction
		{
			get
			{
				return this.oletxTransaction;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001C004 File Offset: 0x0001B404
		internal Guid DistributedTxId
		{
			get
			{
				Guid result = Guid.Empty;
				if (this.OletxTransaction != null)
				{
					result = this.OletxTransaction.DistributedTxId;
				}
				return result;
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001C02C File Offset: 0x0001B42C
		public OletxBaseEnlistment(OletxResourceManager oletxResourceManager, OletxTransaction oletxTransaction)
		{
			Guid empty = Guid.Empty;
			this.enlistmentGuid = Guid.NewGuid();
			this.oletxResourceManager = oletxResourceManager;
			this.oletxTransaction = oletxTransaction;
			if (oletxTransaction != null)
			{
				RealOletxTransaction realOletxTransaction = oletxTransaction.realOletxTransaction;
				int enlistmentCount = realOletxTransaction.enlistmentCount;
				realOletxTransaction.enlistmentCount = enlistmentCount + 1;
				this.enlistmentId = enlistmentCount;
				this.transactionGuidString = oletxTransaction.realOletxTransaction.TxGuid.ToString();
			}
			else
			{
				this.transactionGuidString = Guid.Empty.ToString();
			}
			this.traceIdentifier = EnlistmentTraceIdentifier.Empty;
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001C0C4 File Offset: 0x0001B4C4
		protected EnlistmentTraceIdentifier InternalTraceIdentifier
		{
			get
			{
				if (EnlistmentTraceIdentifier.Empty == this.traceIdentifier)
				{
					lock (this)
					{
						if (EnlistmentTraceIdentifier.Empty == this.traceIdentifier)
						{
							Guid resourceManagerIdentifier = Guid.Empty;
							if (this.oletxResourceManager != null)
							{
								resourceManagerIdentifier = this.oletxResourceManager.resourceManagerIdentifier;
							}
							EnlistmentTraceIdentifier enlistmentTraceIdentifier;
							if (this.oletxTransaction != null)
							{
								enlistmentTraceIdentifier = new EnlistmentTraceIdentifier(resourceManagerIdentifier, this.oletxTransaction.TransactionTraceId, this.enlistmentId);
							}
							else
							{
								TransactionTraceIdentifier transactionTraceId = new TransactionTraceIdentifier(this.transactionGuidString, 0);
								enlistmentTraceIdentifier = new EnlistmentTraceIdentifier(resourceManagerIdentifier, transactionTraceId, this.enlistmentId);
							}
							Thread.MemoryBarrier();
							this.traceIdentifier = enlistmentTraceIdentifier;
						}
					}
				}
				return this.traceIdentifier;
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001C19C File Offset: 0x0001B59C
		protected void AddToEnlistmentTable()
		{
			object syncRoot = this.oletxResourceManager.enlistmentHashtable.SyncRoot;
			lock (syncRoot)
			{
				this.oletxResourceManager.enlistmentHashtable.Add(this.enlistmentGuid, this);
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001C208 File Offset: 0x0001B608
		protected void RemoveFromEnlistmentTable()
		{
			object syncRoot = this.oletxResourceManager.enlistmentHashtable.SyncRoot;
			lock (syncRoot)
			{
				this.oletxResourceManager.enlistmentHashtable.Remove(this.enlistmentGuid);
			}
		}

		// Token: 0x040002D7 RID: 727
		protected Guid enlistmentGuid;

		// Token: 0x040002D8 RID: 728
		protected OletxResourceManager oletxResourceManager;

		// Token: 0x040002D9 RID: 729
		protected OletxTransaction oletxTransaction;

		// Token: 0x040002DA RID: 730
		protected string transactionGuidString;

		// Token: 0x040002DB RID: 731
		protected int enlistmentId;

		// Token: 0x040002DC RID: 732
		internal EnlistmentTraceIdentifier traceIdentifier;

		// Token: 0x040002DD RID: 733
		protected InternalEnlistment internalEnlistment;
	}
}
