using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000AD RID: 173
	internal class MethodEnteredTraceRecord : TraceRecord
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00018384 File Offset: 0x00017784
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/MethodEnteredTraceRecord";
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00018398 File Offset: 0x00017798
		internal static void Trace(string traceSource, string methodName)
		{
			MethodEnteredTraceRecord obj = MethodEnteredTraceRecord.record;
			lock (obj)
			{
				MethodEnteredTraceRecord.record.traceSource = traceSource;
				MethodEnteredTraceRecord.record.methodName = methodName;
				DiagnosticTrace.TraceEvent(TraceEventType.Verbose, "http://msdn.microsoft.com/2004/06/System/Transactions/MethodEntered", SR.GetString("TraceMethodEntered"), MethodEnteredTraceRecord.record);
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00018410 File Offset: 0x00017810
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("MethodName", this.methodName);
		}

		// Token: 0x04000233 RID: 563
		private static MethodEnteredTraceRecord record = new MethodEnteredTraceRecord();

		// Token: 0x04000234 RID: 564
		private string methodName;

		// Token: 0x04000235 RID: 565
		private string traceSource;
	}
}
