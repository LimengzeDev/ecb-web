using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A1 RID: 161
	internal class DependentCloneCompleteTraceRecord : TraceRecord
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00017804 File Offset: 0x00016C04
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/DependentCloneCompleteTraceRecord";
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00017818 File Offset: 0x00016C18
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId)
		{
			DependentCloneCompleteTraceRecord obj = DependentCloneCompleteTraceRecord.record;
			lock (obj)
			{
				DependentCloneCompleteTraceRecord.record.traceSource = traceSource;
				DependentCloneCompleteTraceRecord.record.txTraceId = txTraceId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/DependentCloneComplete", SR.GetString("TraceDependentCloneComplete"), DependentCloneCompleteTraceRecord.record);
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017890 File Offset: 0x00016C90
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
		}

		// Token: 0x04000210 RID: 528
		private static DependentCloneCompleteTraceRecord record = new DependentCloneCompleteTraceRecord();

		// Token: 0x04000211 RID: 529
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x04000212 RID: 530
		private string traceSource;
	}
}
