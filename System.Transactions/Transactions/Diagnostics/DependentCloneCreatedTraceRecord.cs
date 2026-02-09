using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A0 RID: 160
	internal class DependentCloneCreatedTraceRecord : TraceRecord
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00017700 File Offset: 0x00016B00
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/DependentCloneCreatedTraceRecord";
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00017714 File Offset: 0x00016B14
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId, DependentCloneOption option)
		{
			DependentCloneCreatedTraceRecord obj = DependentCloneCreatedTraceRecord.record;
			lock (obj)
			{
				DependentCloneCreatedTraceRecord.record.traceSource = traceSource;
				DependentCloneCreatedTraceRecord.record.txTraceId = txTraceId;
				DependentCloneCreatedTraceRecord.record.option = option;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/DependentCloneCreated", SR.GetString("TraceDependentCloneCreated"), DependentCloneCreatedTraceRecord.record);
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00017794 File Offset: 0x00016B94
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
			xml.WriteElementString("DependentCloneOption", this.option.ToString());
		}

		// Token: 0x0400020C RID: 524
		private static DependentCloneCreatedTraceRecord record = new DependentCloneCreatedTraceRecord();

		// Token: 0x0400020D RID: 525
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x0400020E RID: 526
		private DependentCloneOption option;

		// Token: 0x0400020F RID: 527
		private string traceSource;
	}
}
