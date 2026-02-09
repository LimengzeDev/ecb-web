using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200009A RID: 154
	internal class TransactionScopeDisposedTraceRecord : TraceRecord
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x000171AC File Offset: 0x000165AC
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionScopeDisposedTraceRecord";
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000171C0 File Offset: 0x000165C0
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionScopeDisposedTraceRecord obj = TransactionScopeDisposedTraceRecord.record;
			lock (obj)
			{
				TransactionScopeDisposedTraceRecord.record.traceSource = traceSource;
				TransactionScopeDisposedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionScopeDisposed", SR.GetString("TraceTransactionScopeDisposed"), TransactionScopeDisposedTraceRecord.record);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00017238 File Offset: 0x00016638
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001F9 RID: 505
		private static TransactionScopeDisposedTraceRecord record = new TransactionScopeDisposedTraceRecord();

		// Token: 0x040001FA RID: 506
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001FB RID: 507
		private string traceSource;
	}
}
