using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200008F RID: 143
	internal class TransactionPromotedTraceRecord : TraceRecord
	{
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x000166F4 File Offset: 0x00015AF4
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionPromotedTraceRecord";
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00016708 File Offset: 0x00015B08
		internal static void Trace(string traceSource, TransactionTraceIdentifier localTxTraceId, TransactionTraceIdentifier distTxTraceId)
		{
			TransactionPromotedTraceRecord obj = TransactionPromotedTraceRecord.record;
			lock (obj)
			{
				TransactionPromotedTraceRecord.record.traceSource = traceSource;
				TransactionPromotedTraceRecord.record.localTxTraceId = localTxTraceId;
				TransactionPromotedTraceRecord.record.distTxTraceId = distTxTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionPromoted", SR.GetString("TraceTransactionPromoted"), TransactionPromotedTraceRecord.record);
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00016788 File Offset: 0x00015B88
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteStartElement("LightweightTransaction");
			TraceHelper.WriteTxId(xml, this.localTxTraceId);
			xml.WriteEndElement();
			xml.WriteStartElement("PromotedTransaction");
			TraceHelper.WriteTxId(xml, this.distTxTraceId);
			xml.WriteEndElement();
		}

		// Token: 0x040001D1 RID: 465
		private static TransactionPromotedTraceRecord record = new TransactionPromotedTraceRecord();

		// Token: 0x040001D2 RID: 466
		private TransactionTraceIdentifier localTxTraceId;

		// Token: 0x040001D3 RID: 467
		private TransactionTraceIdentifier distTxTraceId;

		// Token: 0x040001D4 RID: 468
		private string traceSource;
	}
}
