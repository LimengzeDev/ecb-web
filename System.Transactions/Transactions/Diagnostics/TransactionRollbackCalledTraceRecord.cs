using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000095 RID: 149
	internal class TransactionRollbackCalledTraceRecord : TraceRecord
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00016D28 File Offset: 0x00016128
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionRollbackCalledTraceRecord";
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00016D3C File Offset: 0x0001613C
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionRollbackCalledTraceRecord obj = TransactionRollbackCalledTraceRecord.record;
			lock (obj)
			{
				TransactionRollbackCalledTraceRecord.record.traceSource = traceSource;
				TransactionRollbackCalledTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionRollbackCalled", SR.GetString("TraceTransactionRollbackCalled"), TransactionRollbackCalledTraceRecord.record);
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016DB4 File Offset: 0x000161B4
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001E9 RID: 489
		private static TransactionRollbackCalledTraceRecord record = new TransactionRollbackCalledTraceRecord();

		// Token: 0x040001EA RID: 490
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001EB RID: 491
		private string traceSource;
	}
}
