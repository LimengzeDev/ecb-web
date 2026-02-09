using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A4 RID: 164
	internal class ReenlistTraceRecord : TraceRecord
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00017AB4 File Offset: 0x00016EB4
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/ReenlistTraceRecord";
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00017AC8 File Offset: 0x00016EC8
		internal static void Trace(string traceSource, Guid rmId)
		{
			ReenlistTraceRecord obj = ReenlistTraceRecord.record;
			lock (obj)
			{
				ReenlistTraceRecord.record.traceSource = traceSource;
				ReenlistTraceRecord.record.rmId = rmId;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/Reenlist", SR.GetString("TraceReenlist"), ReenlistTraceRecord.record);
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00017B40 File Offset: 0x00016F40
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("ResourceManagerId", this.rmId.ToString());
		}

		// Token: 0x04000219 RID: 537
		private static ReenlistTraceRecord record = new ReenlistTraceRecord();

		// Token: 0x0400021A RID: 538
		private Guid rmId;

		// Token: 0x0400021B RID: 539
		private string traceSource;
	}
}
