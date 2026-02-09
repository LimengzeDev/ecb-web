using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200009E RID: 158
	internal class TransactionScopeTimeoutTraceRecord : TraceRecord
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00017540 File Offset: 0x00016940
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionScopeTimeoutTraceRecord";
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017554 File Offset: 0x00016954
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionScopeTimeoutTraceRecord obj = TransactionScopeTimeoutTraceRecord.record;
			lock (obj)
			{
				TransactionScopeTimeoutTraceRecord.record.traceSource = traceSource;
				TransactionScopeTimeoutTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionScopeTimeout", SR.GetString("TraceTransactionScopeTimeout"), TransactionScopeTimeoutTraceRecord.record);
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000175CC File Offset: 0x000169CC
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x04000206 RID: 518
		private static TransactionScopeTimeoutTraceRecord record = new TransactionScopeTimeoutTraceRecord();

		// Token: 0x04000207 RID: 519
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x04000208 RID: 520
		private string traceSource;
	}
}
