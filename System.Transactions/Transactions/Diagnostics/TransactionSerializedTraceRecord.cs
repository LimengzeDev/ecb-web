using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A6 RID: 166
	internal class TransactionSerializedTraceRecord : TraceRecord
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00017CBC File Offset: 0x000170BC
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionSerializedTraceRecord";
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00017CD0 File Offset: 0x000170D0
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionSerializedTraceRecord obj = TransactionSerializedTraceRecord.record;
			lock (obj)
			{
				TransactionSerializedTraceRecord.record.traceSource = traceSource;
				TransactionSerializedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionSerialized", SR.GetString("TraceTransactionSerialized"), TransactionSerializedTraceRecord.record);
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00017D48 File Offset: 0x00017148
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x04000220 RID: 544
		private static TransactionSerializedTraceRecord record = new TransactionSerializedTraceRecord();

		// Token: 0x04000221 RID: 545
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x04000222 RID: 546
		private string traceSource;
	}
}
