using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000012 RID: 18
	public class TransactionInformation
	{
		// Token: 0x0600004A RID: 74 RVA: 0x0000715C File Offset: 0x0000655C
		internal TransactionInformation(InternalTransaction internalTransaction)
		{
			this.internalTransaction = internalTransaction;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00007178 File Offset: 0x00006578
		public string LocalIdentifier
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "TransactionInformation.get_LocalIdentifier");
				}
				string transactionIdentifier;
				try
				{
					transactionIdentifier = this.internalTransaction.TransactionTraceId.TransactionIdentifier;
				}
				finally
				{
					if (DiagnosticTrace.Verbose)
					{
						MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "TransactionInformation.get_LocalIdentifier");
					}
				}
				return transactionIdentifier;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000071F0 File Offset: 0x000065F0
		public Guid DistributedIdentifier
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "TransactionInformation.get_DistributedIdentifier");
				}
				Guid result;
				try
				{
					InternalTransaction obj = this.internalTransaction;
					lock (obj)
					{
						result = this.internalTransaction.State.get_Identifier(this.internalTransaction);
					}
				}
				finally
				{
					if (DiagnosticTrace.Verbose)
					{
						MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "TransactionInformation.get_DistributedIdentifier");
					}
				}
				return result;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000072A0 File Offset: 0x000066A0
		public DateTime CreationTime
		{
			get
			{
				return new DateTime(this.internalTransaction.CreationTime);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000072C0 File Offset: 0x000066C0
		public TransactionStatus Status
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "TransactionInformation.get_Status");
				}
				TransactionStatus result;
				try
				{
					result = this.internalTransaction.State.get_Status(this.internalTransaction);
				}
				finally
				{
					if (DiagnosticTrace.Verbose)
					{
						MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "TransactionInformation.get_Status");
					}
				}
				return result;
			}
		}

		// Token: 0x04000043 RID: 67
		private InternalTransaction internalTransaction;
	}
}
