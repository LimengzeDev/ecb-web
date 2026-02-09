using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200009B RID: 155
	internal class TransactionScopeIncompleteTraceRecord : TraceRecord
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0001728C File Offset: 0x0001668C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionScopeIncompleteTraceRecord";
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000172A0 File Offset: 0x000166A0
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionScopeIncompleteTraceRecord obj = TransactionScopeIncompleteTraceRecord.record;
			lock (obj)
			{
				TransactionScopeIncompleteTraceRecord.record.traceSource = traceSource;
				TransactionScopeIncompleteTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionScopeIncomplete", SR.GetString("TraceTransactionScopeIncomplete"), TransactionScopeIncompleteTraceRecord.record);
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00017318 File Offset: 0x00016718
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001FC RID: 508
		private static TransactionScopeIncompleteTraceRecord record = new TransactionScopeIncompleteTraceRecord();

		// Token: 0x040001FD RID: 509
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001FE RID: 510
		private string traceSource;
	}
}
