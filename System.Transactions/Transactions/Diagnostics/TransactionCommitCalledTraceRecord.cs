using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000094 RID: 148
	internal class TransactionCommitCalledTraceRecord : TraceRecord
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00016C48 File Offset: 0x00016048
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionCommitCalledTraceRecord";
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00016C5C File Offset: 0x0001605C
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionCommitCalledTraceRecord obj = TransactionCommitCalledTraceRecord.record;
			lock (obj)
			{
				TransactionCommitCalledTraceRecord.record.traceSource = traceSource;
				TransactionCommitCalledTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionCommitCalled", SR.GetString("TraceTransactionCommitCalled"), TransactionCommitCalledTraceRecord.record);
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00016CD4 File Offset: 0x000160D4
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001E6 RID: 486
		private static TransactionCommitCalledTraceRecord record = new TransactionCommitCalledTraceRecord();

		// Token: 0x040001E7 RID: 487
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001E8 RID: 488
		private string traceSource;
	}
}
