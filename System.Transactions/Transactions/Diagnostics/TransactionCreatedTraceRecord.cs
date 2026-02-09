using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200008E RID: 142
	internal class TransactionCreatedTraceRecord : TraceRecord
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00016614 File Offset: 0x00015A14
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionCreatedTraceRecord";
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00016628 File Offset: 0x00015A28
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionCreatedTraceRecord obj = TransactionCreatedTraceRecord.record;
			lock (obj)
			{
				TransactionCreatedTraceRecord.record.traceSource = traceSource;
				TransactionCreatedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionCreated", SR.GetString("TraceTransactionCreated"), TransactionCreatedTraceRecord.record);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000166A0 File Offset: 0x00015AA0
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001CE RID: 462
		private static TransactionCreatedTraceRecord record = new TransactionCreatedTraceRecord();

		// Token: 0x040001CF RID: 463
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001D0 RID: 464
		private string traceSource;
	}
}
