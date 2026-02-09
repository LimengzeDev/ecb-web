using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200006C RID: 108
	[Serializable]
	public class TransactionAbortedException : TransactionException
	{
		// Token: 0x06000339 RID: 825 RVA: 0x00010E70 File Offset: 0x00010270
		internal new static TransactionAbortedException Create(string traceSource, string message, Exception innerException, Guid distributedTxId)
		{
			string text = message;
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				text = string.Format(SR.GetString("DistributedTxIDInTransactionException"), text, distributedTxId);
			}
			return TransactionAbortedException.Create(traceSource, text, innerException);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00010EA8 File Offset: 0x000102A8
		internal new static TransactionAbortedException Create(string traceSource, string message, Exception innerException)
		{
			if (DiagnosticTrace.Error)
			{
				TransactionExceptionTraceRecord.Trace(traceSource, message);
			}
			return new TransactionAbortedException(message, innerException);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00010ECC File Offset: 0x000102CC
		public TransactionAbortedException() : base(SR.GetString("TransactionAborted"))
		{
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00010EEC File Offset: 0x000102EC
		public TransactionAbortedException(string message) : base(message)
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00010F00 File Offset: 0x00010300
		public TransactionAbortedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00010F18 File Offset: 0x00010318
		internal TransactionAbortedException(Exception innerException) : base(SR.GetString("TransactionAborted"), innerException)
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00010F38 File Offset: 0x00010338
		internal TransactionAbortedException(Exception innerException, Guid distributedTxId) : base(TransactionException.IncludeDistributedTxId(distributedTxId) ? string.Format(SR.GetString("DistributedTxIDInTransactionException"), SR.GetString("TransactionAborted"), distributedTxId) : SR.GetString("TransactionAborted"), innerException)
		{
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00010F80 File Offset: 0x00010380
		protected TransactionAbortedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
