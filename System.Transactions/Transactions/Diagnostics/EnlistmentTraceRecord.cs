using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000090 RID: 144
	internal class EnlistmentTraceRecord : TraceRecord
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00016808 File Offset: 0x00015C08
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/EnlistmentTraceRecord";
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001681C File Offset: 0x00015C1C
		internal static void Trace(string traceSource, EnlistmentTraceIdentifier enTraceId, EnlistmentType enType, EnlistmentOptions enOptions)
		{
			EnlistmentTraceRecord obj = EnlistmentTraceRecord.record;
			lock (obj)
			{
				EnlistmentTraceRecord.record.traceSource = traceSource;
				EnlistmentTraceRecord.record.enTraceId = enTraceId;
				EnlistmentTraceRecord.record.enType = enType;
				EnlistmentTraceRecord.record.enOptions = enOptions;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/Enlistment", SR.GetString("TraceEnlistment"), EnlistmentTraceRecord.record);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000168A8 File Offset: 0x00015CA8
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteEnId(xml, this.enTraceId);
			xml.WriteElementString("EnlistmentType", this.enType.ToString());
			xml.WriteElementString("EnlistmentOptions", this.enOptions.ToString());
		}

		// Token: 0x040001D5 RID: 469
		private static EnlistmentTraceRecord record = new EnlistmentTraceRecord();

		// Token: 0x040001D6 RID: 470
		private EnlistmentTraceIdentifier enTraceId;

		// Token: 0x040001D7 RID: 471
		private EnlistmentType enType;

		// Token: 0x040001D8 RID: 472
		private EnlistmentOptions enOptions;

		// Token: 0x040001D9 RID: 473
		private string traceSource;
	}
}
