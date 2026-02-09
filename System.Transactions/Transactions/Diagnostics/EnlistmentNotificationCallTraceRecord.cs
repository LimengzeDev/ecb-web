using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000091 RID: 145
	internal class EnlistmentNotificationCallTraceRecord : TraceRecord
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00016934 File Offset: 0x00015D34
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/EnlistmentNotificationCallTraceRecord";
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00016948 File Offset: 0x00015D48
		internal static void Trace(string traceSource, EnlistmentTraceIdentifier enTraceId, NotificationCall notCall)
		{
			EnlistmentNotificationCallTraceRecord obj = EnlistmentNotificationCallTraceRecord.record;
			lock (obj)
			{
				EnlistmentNotificationCallTraceRecord.record.traceSource = traceSource;
				EnlistmentNotificationCallTraceRecord.record.enTraceId = enTraceId;
				EnlistmentNotificationCallTraceRecord.record.notCall = notCall;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/EnlistmentNotificationCall", SR.GetString("TraceEnlistmentNotificationCall"), EnlistmentNotificationCallTraceRecord.record);
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000169CC File Offset: 0x00015DCC
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteEnId(xml, this.enTraceId);
			xml.WriteElementString("NotificationCall", this.notCall.ToString());
		}

		// Token: 0x040001DA RID: 474
		private static EnlistmentNotificationCallTraceRecord record = new EnlistmentNotificationCallTraceRecord();

		// Token: 0x040001DB RID: 475
		private EnlistmentTraceIdentifier enTraceId;

		// Token: 0x040001DC RID: 476
		private NotificationCall notCall;

		// Token: 0x040001DD RID: 477
		private string traceSource;
	}
}
