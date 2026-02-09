using System;

namespace System.Transactions
{
	// Token: 0x02000080 RID: 128
	internal struct TransactionTraceIdentifier
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x00014B1C File Offset: 0x00013F1C
		public TransactionTraceIdentifier(string transactionIdentifier, int cloneIdentifier)
		{
			this.transactionIdentifier = transactionIdentifier;
			this.cloneIdentifier = cloneIdentifier;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00014B38 File Offset: 0x00013F38
		public string TransactionIdentifier
		{
			get
			{
				return this.transactionIdentifier;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00014B4C File Offset: 0x00013F4C
		public int CloneIdentifier
		{
			get
			{
				return this.cloneIdentifier;
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00014B60 File Offset: 0x00013F60
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00014B80 File Offset: 0x00013F80
		public override bool Equals(object objectToCompare)
		{
			if (!(objectToCompare is TransactionTraceIdentifier))
			{
				return false;
			}
			TransactionTraceIdentifier transactionTraceIdentifier = (TransactionTraceIdentifier)objectToCompare;
			return !(transactionTraceIdentifier.TransactionIdentifier != this.TransactionIdentifier) && transactionTraceIdentifier.CloneIdentifier == this.CloneIdentifier;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00014BC4 File Offset: 0x00013FC4
		public static bool operator ==(TransactionTraceIdentifier id1, TransactionTraceIdentifier id2)
		{
			return id1.Equals(id2);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00014BE4 File Offset: 0x00013FE4
		public static bool operator !=(TransactionTraceIdentifier id1, TransactionTraceIdentifier id2)
		{
			return !id1.Equals(id2);
		}

		// Token: 0x04000116 RID: 278
		public static readonly TransactionTraceIdentifier Empty;

		// Token: 0x04000117 RID: 279
		private string transactionIdentifier;

		// Token: 0x04000118 RID: 280
		private int cloneIdentifier;
	}
}
