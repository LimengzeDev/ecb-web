using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000AA RID: 170
	internal class ExceptionConsumedTraceRecord : TraceRecord
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x000180BC File Offset: 0x000174BC
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/ExceptionConsumedTraceRecord";
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000180D0 File Offset: 0x000174D0
		internal static void Trace(string traceSource, Exception exception)
		{
			ExceptionConsumedTraceRecord obj = ExceptionConsumedTraceRecord.record;
			lock (obj)
			{
				ExceptionConsumedTraceRecord.record.traceSource = traceSource;
				ExceptionConsumedTraceRecord.record.exception = exception;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/ExceptionConsumed", SR.GetString("TraceExceptionConsumed"), ExceptionConsumedTraceRecord.record);
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00018148 File Offset: 0x00017548
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("ExceptionMessage", this.exception.Message);
			xml.WriteElementString("ExceptionStack", this.exception.StackTrace);
		}

		// Token: 0x0400022A RID: 554
		private static ExceptionConsumedTraceRecord record = new ExceptionConsumedTraceRecord();

		// Token: 0x0400022B RID: 555
		private Exception exception;

		// Token: 0x0400022C RID: 556
		private string traceSource;
	}
}
