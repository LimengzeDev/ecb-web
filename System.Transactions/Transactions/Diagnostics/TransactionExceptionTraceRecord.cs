using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000A8 RID: 168
	internal class TransactionExceptionTraceRecord : TraceRecord
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00017E7C File Offset: 0x0001727C
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionExceptionTraceRecord";
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00017E90 File Offset: 0x00017290
		internal static void Trace(string traceSource, string exceptionMessage)
		{
			TransactionExceptionTraceRecord obj = TransactionExceptionTraceRecord.record;
			lock (obj)
			{
				TransactionExceptionTraceRecord.record.traceSource = traceSource;
				TransactionExceptionTraceRecord.record.exceptionMessage = exceptionMessage;
				DiagnosticTrace.TraceEvent(TraceEventType.Error, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionException", SR.GetString("TraceTransactionException"), TransactionExceptionTraceRecord.record);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00017F08 File Offset: 0x00017308
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			xml.WriteElementString("ExceptionMessage", this.exceptionMessage);
		}

		// Token: 0x04000226 RID: 550
		private static TransactionExceptionTraceRecord record = new TransactionExceptionTraceRecord();

		// Token: 0x04000227 RID: 551
		private string exceptionMessage;

		// Token: 0x04000228 RID: 552
		private string traceSource;
	}
}
