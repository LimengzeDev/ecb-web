using System;
using System.Diagnostics;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000099 RID: 153
	internal class TransactionScopeCreatedTraceRecord : TraceRecord
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000170A8 File Offset: 0x000164A8
		internal override string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/TransactionScopeCreatedTraceRecord";
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000170BC File Offset: 0x000164BC
		internal static void Trace(string traceSource, TransactionTraceIdentifier txTraceId, TransactionScopeResult txScopeResult)
		{
			TransactionScopeCreatedTraceRecord obj = TransactionScopeCreatedTraceRecord.record;
			lock (obj)
			{
				TransactionScopeCreatedTraceRecord.record.traceSource = traceSource;
				TransactionScopeCreatedTraceRecord.record.txTraceId = txTraceId;
				TransactionScopeCreatedTraceRecord.record.txScopeResult = txScopeResult;
				DiagnosticTrace.TraceEvent(TraceEventType.Information, "http://msdn.microsoft.com/2004/06/System/Transactions/TransactionScopeCreated", SR.GetString("TraceTransactionScopeCreated"), TransactionScopeCreatedTraceRecord.record);
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001713C File Offset: 0x0001653C
		internal override void WriteTo(XmlWriter xml)
		{
			TraceHelper.WriteTraceSource(xml, this.traceSource);
			TraceHelper.WriteTxId(xml, this.txTraceId);
			xml.WriteElementString("TransactionScopeResult", this.txScopeResult.ToString());
		}

		// Token: 0x040001F5 RID: 501
		private static TransactionScopeCreatedTraceRecord record = new TransactionScopeCreatedTraceRecord();

		// Token: 0x040001F6 RID: 502
		private TransactionTraceIdentifier txTraceId;

		// Token: 0x040001F7 RID: 503
		private TransactionScopeResult txScopeResult;

		// Token: 0x040001F8 RID: 504
		private string traceSource;
	}
}
