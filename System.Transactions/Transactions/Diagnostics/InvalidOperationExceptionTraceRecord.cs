using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000AB RID: 171
	internal class InvalidOperationExceptionTraceRecord : TraceRecord
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x000181BC File Offset: 0x000175BC
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/InvalidOperationExceptionTraceRecord";
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000181D0 File Offset: 0x000175D0
		internal static void Trace(string traceSource, string exceptionMessage)
		{
			InvalidOperationExceptionTraceRecord obj = InvalidOperationExceptionTraceRecord.record;
			lock (obj)
			{
				InvalidOperationExceptionTraceRecord.record.traceSource = traceSource;
				InvalidOperationExceptionTraceRecord.record.exceptionMessage = exceptionMessage;
				DiagnosticTrace.TraceEvent(TraceEventType.Error, "http://msdn.microsoft.com/2004/06/System/Transactions/InvalidOperationException", SR.GetString("TraceInvalidOperationException"), InvalidOperationExceptionTraceRecord.record);
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00018248 File Offset: 0x00017648
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("ExceptionMessage", this.exceptionMessage);
		}

		// Token: 0x0400022D RID: 557
		private static InvalidOperationExceptionTraceRecord record = new InvalidOperationExceptionTraceRecord();

		// Token: 0x0400022E RID: 558
		private string exceptionMessage;

		// Token: 0x0400022F RID: 559
		private string traceSource;
	}
}
