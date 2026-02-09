using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A7 RID: 167
	internal class TransactionDeserializedTraceRecord : TraceRecord
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00017D9C File Offset: 0x0001719C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionDeserializedTraceRecord";
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00017DB0 File Offset: 0x000171B0
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			TransactionDeserializedTraceRecord obj = TransactionDeserializedTraceRecord.record;
			lock (obj)
			{
				TransactionDeserializedTraceRecord.record.traceSource = traceSource;
				TransactionDeserializedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionDeserialized", SR.GetString("TraceTransactionDeserialized"), TransactionDeserializedTraceRecord.record);
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00017E28 File Offset: 0x00017228
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x04000223 RID: 547
		private static TransactionDeserializedTraceRecord record = new TransactionDeserializedTraceRecord();

		// Token: 0x04000224 RID: 548
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x04000225 RID: 549
		private string traceSource;
	}
}
