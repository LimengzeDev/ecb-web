using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200009D RID: 157
	internal class TransactionScopeCurrentChangedTraceRecord : TraceRecord
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001744C File Offset: 0x0001684C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionScopeCurrentChangedTraceRecord";
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00017460 File Offset: 0x00016860
		internal static void Trace(string traceSource, TransactionTraceIdentifier scopeTxTraceId, TransactionTraceIdentifier currentTxTraceId)
		{
			TransactionScopeCurrentChangedTraceRecord obj = TransactionScopeCurrentChangedTraceRecord.record;
			lock (obj)
			{
				TransactionScopeCurrentChangedTraceRecord.record.traceSource = traceSource;
				TransactionScopeCurrentChangedTraceRecord.record.scopeTxTraceId = scopeTxTraceId;
				TransactionScopeCurrentChangedTraceRecord.record.currentTxTraceId = currentTxTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionScopeCurrentTransactionChanged", SR.GetString("TraceTransactionScopeCurrentTransactionChanged"), TransactionScopeCurrentChangedTraceRecord.record);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000174E0 File Offset: 0x000168E0
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.scopeTxTraceId);
			TraceHelper.WriteTxId(xml, this.currentTxTraceId);
		}

		// Token: 0x04000202 RID: 514
		private static TransactionScopeCurrentChangedTraceRecord record = new TransactionScopeCurrentChangedTraceRecord();

		// Token: 0x04000203 RID: 515
		private TransactionTraceIdentifier scopeTxTraceId;

		// Token: 0x04000204 RID: 516
		private TransactionTraceIdentifier currentTxTraceId;

		// Token: 0x04000205 RID: 517
		private string traceSource;
	}
}
