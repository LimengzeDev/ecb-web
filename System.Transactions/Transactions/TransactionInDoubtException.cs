using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class TransactionInDoubtException : TransactionException
	{
		// Token: 0x06000341 RID: 833 RVA: 0x00010F98 File Offset: 0x00010398
		internal new static TransactionInDoubtException Create(string traceSource, string message, Exception innerException, Guid distributedTxId)
		{
			string text = message;
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				text = string.Format(SR.GetString("DistributedTxIDInTransactionException"), text, distributedTxId);
			}
			return TransactionInDoubtException.Create(traceSource, text, innerException);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00010FD0 File Offset: 0x000103D0
		internal new static TransactionInDoubtException Create(string traceSource, string message, Exception innerException)
		{
			if (DiagnosticTrace.Error)
			{
				TransactionExceptionTraceRecord.Trace(traceSource, message);
			}
			return new TransactionInDoubtException(message, innerException);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00010FF4 File Offset: 0x000103F4
		public TransactionInDoubtException() : base(SR.GetString("TransactionIndoubt"))
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00011014 File Offset: 0x00010414
		public TransactionInDoubtException(string message) : base(message)
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00011028 File Offset: 0x00010428
		public TransactionInDoubtException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00011040 File Offset: 0x00010440
		protected TransactionInDoubtException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
