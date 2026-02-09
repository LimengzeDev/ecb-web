using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000092 RID: 146
	internal class EnlistmentCallbackPositiveTraceRecord : TraceRecord
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00016A3C File Offset: 0x00015E3C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/EnlistmentCallbackPositiveTraceRecord";
			}
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00016A50 File Offset: 0x00015E50
		internal static void Trace(string traceSource, EnlistmentTraceIdentifier enTraceId, EnlistmentCallback callback)
		{
			EnlistmentCallbackPositiveTraceRecord obj = EnlistmentCallbackPositiveTraceRecord.record;
			lock (obj)
			{
				EnlistmentCallbackPositiveTraceRecord.record.traceSource = traceSource;
				EnlistmentCallbackPositiveTraceRecord.record.enTraceId = enTraceId;
				EnlistmentCallbackPositiveTraceRecord.record.callback = callback;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/EnlistmentCallbackPositive", SR.GetString("TraceEnlistmentCallbackPositive"), EnlistmentCallbackPositiveTraceRecord.record);
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00016AD4 File Offset: 0x00015ED4
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteEnId(xml, this.enTraceId);
			xml.WriteElementString("EnlistmentCallback", this.callback.ToString());
		}

		// Token: 0x040001DE RID: 478
		private static EnlistmentCallbackPositiveTraceRecord record = new EnlistmentCallbackPositiveTraceRecord();

		// Token: 0x040001DF RID: 479
		private EnlistmentTraceIdentifier enTraceId;

		// Token: 0x040001E0 RID: 480
		private EnlistmentCallback callback;

		// Token: 0x040001E1 RID: 481
		private string traceSource;
	}
}
