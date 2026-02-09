using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200009C RID: 156
	internal class TransactionScopeNestedIncorrectlyTraceRecord : TraceRecord
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0001736C File Offset: 0x0001676C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionScopeNestedIncorrectlyTraceRecord";
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00017380 File Offset: 0x00016780
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionScopeNestedIncorrectlyTraceRecord obj = TransactionScopeNestedIncorrectlyTraceRecord.record;
			lock (obj)
			{
				TransactionScopeNestedIncorrectlyTraceRecord.record.traceSource = traceSource;
				TransactionScopeNestedIncorrectlyTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionScopeNestedIncorrectly", SR.GetString("TraceTransactionScopeNestedIncorrectly"), TransactionScopeNestedIncorrectlyTraceRecord.record);
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000173F8 File Offset: 0x000167F8
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x040001FF RID: 511
		private static TransactionScopeNestedIncorrectlyTraceRecord record = new TransactionScopeNestedIncorrectlyTraceRecord();

		// Token: 0x04000200 RID: 512
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x04000201 RID: 513
		private string traceSource;
	}
}
