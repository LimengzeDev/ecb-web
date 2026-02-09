using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A2 RID: 162
	internal class CloneCreatedTraceRecord : TraceRecord
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x000178E4 File Offset: 0x00016CE4
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/CloneCreatedTraceRecord";
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000178F8 File Offset: 0x00016CF8
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			CloneCreatedTraceRecord obj = CloneCreatedTraceRecord.record;
			lock (obj)
			{
				CloneCreatedTraceRecord.record.traceSource = traceSource;
				CloneCreatedTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/CloneCreated", SR.GetString("TraceCloneCreated"), CloneCreatedTraceRecord.record);
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017970 File Offset: 0x00016D70
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x04000213 RID: 531
		private static CloneCreatedTraceRecord record = new CloneCreatedTraceRecord();

		// Token: 0x04000214 RID: 532
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x04000215 RID: 533
		private string traceSource;
	}
}
