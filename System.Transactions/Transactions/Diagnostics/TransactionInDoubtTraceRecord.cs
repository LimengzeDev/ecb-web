using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000098 RID: 152
	internal class TransactionInDoubtTraceRecord : TraceRecord
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00016FC8 File Offset: 0x000163C8
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionInDoubtTraceRecord";
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00016FDC File Offset: 0x000163DC
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionInDoubtTraceRecord obj = TransactionInDoubtTraceRecord.record;
			lock (obj)
			{
				TransactionInDoubtTraceRecord.record.traceSource = traceSource;
				TransactionInDoubtTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionInDoubt", SR.GetString("TraceTransactionInDoubt"), TransactionInDoubtTraceRecord.record);
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00017054 File Offset: 0x00016454
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001F2 RID: 498
		private static TransactionInDoubtTraceRecord record = new TransactionInDoubtTraceRecord();

		// Token: 0x040001F3 RID: 499
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001F4 RID: 500
		private string traceSource;
	}
}
