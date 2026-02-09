using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000097 RID: 151
	internal class TransactionAbortedTraceRecord : TraceRecord
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00016EE8 File Offset: 0x000162E8
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionAbortedTraceRecord";
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00016EFC File Offset: 0x000162FC
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionAbortedTraceRecord obj = TransactionAbortedTraceRecord.record;
			lock (obj)
			{
				TransactionAbortedTraceRecord.record.traceSource = traceSource;
				TransactionAbortedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionAborted", SR.GetString("TraceTransactionAborted"), TransactionAbortedTraceRecord.record);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00016F74 File Offset: 0x00016374
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001EF RID: 495
		private static TransactionAbortedTraceRecord record = new TransactionAbortedTraceRecord();

		// Token: 0x040001F0 RID: 496
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001F1 RID: 497
		private string traceSource;
	}
}
