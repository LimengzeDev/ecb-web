using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000096 RID: 150
	internal class TransactionCommittedTraceRecord : TraceRecord
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00016E08 File Offset: 0x00016208
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionCommittedTraceRecord";
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00016E1C File Offset: 0x0001621C
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionCommittedTraceRecord obj = TransactionCommittedTraceRecord.record;
			lock (obj)
			{
				TransactionCommittedTraceRecord.record.traceSource = traceSource;
				TransactionCommittedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionCommitted", SR.GetString("TraceTransactionCommitted"), TransactionCommittedTraceRecord.record);
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00016E94 File Offset: 0x00016294
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001EC RID: 492
		private static TransactionCommittedTraceRecord record = new TransactionCommittedTraceRecord();

		// Token: 0x040001ED RID: 493
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001EE RID: 494
		private string traceSource;
	}
}
