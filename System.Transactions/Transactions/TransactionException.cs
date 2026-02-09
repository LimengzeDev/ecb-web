using System;
using System.Runtime.Serialization;
using System.Transactions.Configuration;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class TransactionException : SystemException
	{
		// Token: 0x0600032B RID: 811 RVA: 0x00010C2C File Offset: 0x0001002C
		internal static bool IncludeDistributedTxId(Guid distributedTxId)
		{
			return distributedTxId != Guid.Empty && AppSettings.IncludeDistributedTxIdInExceptionMessage;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00010C50 File Offset: 0x00010050
		internal static TransactionException Create(string traceSource, string message, Exception innerException)
		{
			if (DiagnosticTrace.Error)
			{
				TransactionExceptionTraceRecord.Trace(traceSource, message);
			}
			return new TransactionException(message, innerException);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00010C74 File Offset: 0x00010074
		internal static TransactionException CreateTransactionStateException(string traceSource, Exception innerException)
		{
			return TransactionException.Create(traceSource, SR.GetString("TransactionStateException"), innerException);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00010C94 File Offset: 0x00010094
		internal static Exception CreateEnlistmentStateException(string traceSource, Exception innerException, Guid distributedTxId)
		{
			string text = SR.GetString("EnlistmentStateException");
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				text = string.Format(SR.GetString("DistributedTxIDInTransactionException"), text, distributedTxId);
			}
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(traceSource, text);
			}
			return new InvalidOperationException(text, innerException);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00010CE0 File Offset: 0x000100E0
		internal static Exception CreateInvalidOperationException(string traceSource, string message, Exception innerException)
		{
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(traceSource, message);
			}
			return new InvalidOperationException(message, innerException);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00010D04 File Offset: 0x00010104
		public TransactionException()
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00010D18 File Offset: 0x00010118
		public TransactionException(string message) : base(message)
		{
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00010D2C File Offset: 0x0001012C
		public TransactionException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00010D44 File Offset: 0x00010144
		protected TransactionException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00010D5C File Offset: 0x0001015C
		internal static TransactionException Create(string message, Guid distributedTxId)
		{
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				return new TransactionException(string.Format(SR.GetString("DistributedTxIDInTransactionException"), message, distributedTxId));
			}
			return new TransactionException(message);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00010D94 File Offset: 0x00010194
		internal static TransactionException Create(string traceSource, string message, Exception innerException, Guid distributedTxId)
		{
			string text = message;
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				text = string.Format(SR.GetString("DistributedTxIDInTransactionException"), text, distributedTxId);
			}
			return TransactionException.Create(traceSource, text, innerException);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00010DCC File Offset: 0x000101CC
		internal static TransactionException CreateTransactionStateException(string traceSource, Exception innerException, Guid distributedTxId)
		{
			return TransactionException.Create(traceSource, SR.GetString("TransactionStateException"), innerException, distributedTxId);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00010DEC File Offset: 0x000101EC
		internal static Exception CreateTransactionCompletedException(string traceSource, Guid distributedTxId)
		{
			string text = SR.GetString("TransactionAlreadyCompleted");
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				text = string.Format(SR.GetString("DistributedTxIDInTransactionException"), text, distributedTxId);
			}
			if (DiagnosticTrace.Error)
			{
				InvalidOperationExceptionTraceRecord.Trace(traceSource, text);
			}
			return new InvalidOperationException(text);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00010E38 File Offset: 0x00010238
		internal static Exception CreateInvalidOperationException(string traceSource, string message, Exception innerException, Guid distributedTxId)
		{
			string text = message;
			if (TransactionException.IncludeDistributedTxId(distributedTxId))
			{
				text = string.Format(SR.GetString("DistributedTxIDInTransactionException"), text, distributedTxId);
			}
			return TransactionException.CreateInvalidOperationException(traceSource, text, innerException);
		}
	}
}
