using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A5 RID: 165
	internal class DistributedTransactionManagerCreatedTraceRecord : TraceRecord
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00017BA4 File Offset: 0x00016FA4
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionManagerCreatedTraceRecord";
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00017BB8 File Offset: 0x00016FB8
		internal static void Trace(string traceSource, Type tmType, string nodeName)
		{
			DistributedTransactionManagerCreatedTraceRecord obj = DistributedTransactionManagerCreatedTraceRecord.record;
			lock (obj)
			{
				DistributedTransactionManagerCreatedTraceRecord.record.traceSource = traceSource;
				DistributedTransactionManagerCreatedTraceRecord.record.tmType = tmType;
				DistributedTransactionManagerCreatedTraceRecord.record.nodeName = nodeName;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionManagerCreated", SR.GetString("TraceTransactionManagerCreated"), DistributedTransactionManagerCreatedTraceRecord.record);
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00017C3C File Offset: 0x0001703C
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("TransactionManagerType", this.tmType.ToString());
			xml.WriteStartElement("TransactionManagerProperties");
			xml.WriteElementString("DistributedTransactionManagerName", this.nodeName);
			xml.WriteEndElement();
		}

		// Token: 0x0400021C RID: 540
		private static DistributedTransactionManagerCreatedTraceRecord record = new DistributedTransactionManagerCreatedTraceRecord();

		// Token: 0x0400021D RID: 541
		private Type tmType;

		// Token: 0x0400021E RID: 542
		private string nodeName;

		// Token: 0x0400021F RID: 543
		private string traceSource;
	}
}
