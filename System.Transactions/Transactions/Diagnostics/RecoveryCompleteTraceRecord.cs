using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A3 RID: 163
	internal class RecoveryCompleteTraceRecord : TraceRecord
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x000179C4 File Offset: 0x00016DC4
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/RecoveryCompleteTraceRecord";
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x000179D8 File Offset: 0x00016DD8
		internal static void Trace(string traceSource, Guid rmId)
		{
			RecoveryCompleteTraceRecord obj = RecoveryCompleteTraceRecord.record;
			lock (obj)
			{
				RecoveryCompleteTraceRecord.record.traceSource = traceSource;
				RecoveryCompleteTraceRecord.record.rmId = rmId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/RecoveryComplete", SR.GetString("TraceRecoveryComplete"), RecoveryCompleteTraceRecord.record);
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00017A50 File Offset: 0x00016E50
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("ResourceManagerId", this.rmId.ToString());
		}

		// Token: 0x04000216 RID: 534
		private static RecoveryCompleteTraceRecord record = new RecoveryCompleteTraceRecord();

		// Token: 0x04000217 RID: 535
		private Guid rmId;

		// Token: 0x04000218 RID: 536
		private string traceSource;
	}
}
