using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200009F RID: 159
	internal class TransactionTimeoutTraceRecord : TraceRecord
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00017620 File Offset: 0x00016A20
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionTimeoutTraceRecord";
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00017634 File Offset: 0x00016A34
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionTimeoutTraceRecord obj = TransactionTimeoutTraceRecord.record;
			lock (obj)
			{
				TransactionTimeoutTraceRecord.record.traceSource = traceSource;
				TransactionTimeoutTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionTimeout", SR.GetString("TraceTransactionTimeout"), TransactionTimeoutTraceRecord.record);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000176AC File Offset: 0x00016AAC
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x04000209 RID: 521
		private static TransactionTimeoutTraceRecord record = new TransactionTimeoutTraceRecord();

		// Token: 0x0400020A RID: 522
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x0400020B RID: 523
		private string traceSource;
	}
}
