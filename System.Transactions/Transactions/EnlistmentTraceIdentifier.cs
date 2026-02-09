using System;

namespace System.Transactions
{
	// Token: 0x0200004B RID: 75
	internal struct EnlistmentTraceIdentifier
	{
		// Token: 0x0600026B RID: 619 RVA: 0x0000EA30 File Offset: 0x0000DE30
		public EnlistmentTraceIdentifier(Guid resourceManagerIdentifier, TransactionTraceIdentifier transactionTraceId, int enlistmentIdentifier)
		{
			this.resourceManagerIdentifier = resourceManagerIdentifier;
			this.transactionTraceIdentifier = transactionTraceId;
			this.enlistmentIdentifier = enlistmentIdentifier;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000EA54 File Offset: 0x0000DE54
		public Guid ResourceManagerIdentifier
		{
			get
			{
				return this.resourceManagerIdentifier;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000EA68 File Offset: 0x0000DE68
		public TransactionTraceIdentifier TransactionTraceId
		{
			get
			{
				return this.transactionTraceIdentifier;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000EA7C File Offset: 0x0000DE7C
		public int EnlistmentIdentifier
		{
			get
			{
				return this.enlistmentIdentifier;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000EA90 File Offset: 0x0000DE90
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000EAB0 File Offset: 0x0000DEB0
		public override bool Equals(object objectToCompare)
		{
			if (!(objectToCompare is EnlistmentTraceIdentifier))
			{
				return false;
			}
			EnlistmentTraceIdentifier enlistmentTraceIdentifier = (EnlistmentTraceIdentifier)objectToCompare;
			return !(enlistmentTraceIdentifier.ResourceManagerIdentifier != this.ResourceManagerIdentifier) && !(enlistmentTraceIdentifier.TransactionTraceId != this.TransactionTraceId) && enlistmentTraceIdentifier.EnlistmentIdentifier == this.EnlistmentIdentifier;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000EB08 File Offset: 0x0000DF08
		public static bool operator ==(EnlistmentTraceIdentifier id1, EnlistmentTraceIdentifier id2)
		{
			return id1.Equals(id2);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000EB28 File Offset: 0x0000DF28
		public static bool operator !=(EnlistmentTraceIdentifier id1, EnlistmentTraceIdentifier id2)
		{
			return !id1.Equals(id2);
		}

		// Token: 0x040000A3 RID: 163
		public static readonly EnlistmentTraceIdentifier Empty;

		// Token: 0x040000A4 RID: 164
		private Guid resourceManagerIdentifier;

		// Token: 0x040000A5 RID: 165
		private TransactionTraceIdentifier transactionTraceIdentifier;

		// Token: 0x040000A6 RID: 166
		private int enlistmentIdentifier;
	}
}
