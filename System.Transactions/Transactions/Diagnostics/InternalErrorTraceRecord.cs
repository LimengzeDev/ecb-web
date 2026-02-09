using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000AC RID: 172
	internal class InternalErrorTraceRecord : TraceRecord
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x000182A0 File Offset: 0x000176A0
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/InternalErrorTraceRecord";
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000182B4 File Offset: 0x000176B4
		internal static void Trace(string traceSource, string exceptionMessage)
		{
			InternalErrorTraceRecord obj = InternalErrorTraceRecord.record;
			lock (obj)
			{
				InternalErrorTraceRecord.record.traceSource = traceSource;
				InternalErrorTraceRecord.record.exceptionMessage = exceptionMessage;
				DiagnosticTrace.TraceEvent(TraceEventType.Critical, "http://msdn.microsoft.com/2004/06/System/Transactions/InternalError", SR.GetString("TraceInternalError"), InternalErrorTraceRecord.record);
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001832C File Offset: 0x0001772C
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("ExceptionMessage", this.exceptionMessage);
		}

		// Token: 0x04000230 RID: 560
		private static InternalErrorTraceRecord record = new InternalErrorTraceRecord();

		// Token: 0x04000231 RID: 561
		private string exceptionMessage;

		// Token: 0x04000232 RID: 562
		private string traceSource;
	}
}
