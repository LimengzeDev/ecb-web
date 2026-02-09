using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000AF RID: 175
	internal class ConfiguredDefaultTimeoutAdjustedTraceRecord : TraceRecord
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001854C File Offset: 0x0001794C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/ConfiguredDefaultTimeoutAdjustedTraceRecord";
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00018560 File Offset: 0x00017960
		internal static void Trace(string traceSource)
		{
			ConfiguredDefaultTimeoutAdjustedTraceRecord obj = ConfiguredDefaultTimeoutAdjustedTraceRecord.record;
			lock (obj)
			{
				ConfiguredDefaultTimeoutAdjustedTraceRecord.record.traceSource = traceSource;
				DiagnosticTrace.TraceEvent(TraceEventType.Warning, "http://msdn.microsoft.com/2004/06/System/Transactions/ConfiguredDefaultTimeoutAdjusted", SR.GetString("TraceConfiguredDefaultTimeoutAdjusted"), ConfiguredDefaultTimeoutAdjustedTraceRecord.record);
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000185CC File Offset: 0x000179CC
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
		}

		// Token: 0x04000239 RID: 569
		private static ConfiguredDefaultTimeoutAdjustedTraceRecord record = new ConfiguredDefaultTimeoutAdjustedTraceRecord();

		// Token: 0x0400023A RID: 570
		private string traceSource;
	}
}
