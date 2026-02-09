using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000093 RID: 147
	internal class EnlistmentCallbackNegativeTraceRecord : TraceRecord
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00016B44 File Offset: 0x00015F44
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/EnlistmentCallbackNegativeTraceRecord";
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00016B58 File Offset: 0x00015F58
		internal static void Trace(string traceSource, EnlistmentTraceIdentifier enTraceId, EnlistmentCallback callback)
		{
			EnlistmentCallbackNegativeTraceRecord obj = EnlistmentCallbackNegativeTraceRecord.record;
			lock (obj)
			{
				EnlistmentCallbackNegativeTraceRecord.record.traceSource = traceSource;
				EnlistmentCallbackNegativeTraceRecord.record.enTraceId = enTraceId;
				EnlistmentCallbackNegativeTraceRecord.record.callback = callback;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/EnlistmentCallbackNegative", SR.GetString("TraceEnlistmentCallbackNegative"), EnlistmentCallbackNegativeTraceRecord.record);
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00016BD8 File Offset: 0x00015FD8
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteEnId(xml, this.enTraceId);
			xml.WriteElementString("EnlistmentCallback", this.callback.ToString());
		}

		// Token: 0x040001E2 RID: 482
		private static EnlistmentCallbackNegativeTraceRecord record = new EnlistmentCallbackNegativeTraceRecord();

		// Token: 0x040001E3 RID: 483
		private EnlistmentTraceIdentifier enTraceId;

		// Token: 0x040001E4 RID: 484
		private EnlistmentCallback callback;

		// Token: 0x040001E5 RID: 485
		private string traceSource;
	}
}
