using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000AE RID: 174
	internal class MethodExitedTraceRecord : TraceRecord
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00018468 File Offset: 0x00017868
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/MethodExitedTraceRecord";
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001847C File Offset: 0x0001787C
		internal static void Trace(string traceSource, string methodName)
		{
			MethodExitedTraceRecord obj = MethodExitedTraceRecord.record;
			lock (obj)
			{
				MethodExitedTraceRecord.record.traceSource = traceSource;
				MethodExitedTraceRecord.record.methodName = methodName;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/MethodExited", SR.GetString("TraceMethodExited"), MethodExitedTraceRecord.record);
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000184F4 File Offset: 0x000178F4
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("MethodName", this.methodName);
		}

		// Token: 0x04000236 RID: 566
		private static MethodExitedTraceRecord record = new MethodExitedTraceRecord();

		// Token: 0x04000237 RID: 567
		private string methodName;

		// Token: 0x04000238 RID: 568
		private string traceSource;
	}
}
