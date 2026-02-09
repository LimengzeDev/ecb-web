using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200006E RID: 110
	[Serializable]
	public class TransactionManagerCommunicationException : TransactionException
	{
		// Token: 0x06000347 RID: 839 RVA: 0x00011058 File Offset: 0x00010458
		internal new static TransactionManagerCommunicationException Create(string traceSource, string message, Exception innerException)
		{
			if (DiagnosticTrace.Error)
			{
				TransactionExceptionTraceRecord.Trace(traceSource, message);
			}
			return new TransactionManagerCommunicationException(message, innerException);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0001107C File Offset: 0x0001047C
		internal static TransactionManagerCommunicationException Create(string traceSource, Exception innerException)
		{
			return TransactionManagerCommunicationException.Create(traceSource, SR.GetString("TransactionManagerCommunicationException"), innerException);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0001109C File Offset: 0x0001049C
		public TransactionManagerCommunicationException() : base(SR.GetString("TransactionManagerCommunicationException"))
		{
		}

		// Token: 0x0600034A RID: 842 RVA: 0x000110BC File Offset: 0x000104BC
		public TransactionManagerCommunicationException(string message) : base(message)
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000110D0 File Offset: 0x000104D0
		public TransactionManagerCommunicationException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600034C RID: 844 RVA: 0x000110E8 File Offset: 0x000104E8
		protected TransactionManagerCommunicationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
