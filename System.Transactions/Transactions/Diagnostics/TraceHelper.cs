using System;
using System.Globalization;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200008D RID: 141
	internal static class TraceHelper
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x0001651C File Offset: 0x0001591C
		internal static void WriteTxId(XmlWriter writer, TransactionTraceIdentifier txTraceId)
		{
			writer.WriteStartElement("TransactionTraceIdentifier");
			if (txTraceId.TransactionIdentifier != null)
			{
				writer.WriteElementString("TransactionIdentifier", txTraceId.TransactionIdentifier);
			}
			else
			{
				writer.WriteElementString("TransactionIdentifier", "");
			}
			int cloneIdentifier = txTraceId.CloneIdentifier;
			if (cloneIdentifier != 0)
			{
				writer.WriteElementString("CloneIdentifier", cloneIdentifier.ToString(CultureInfo.CurrentCulture));
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001658C File Offset: 0x0001598C
		internal static void WriteEnId(XmlWriter writer, EnlistmentTraceIdentifier enId)
		{
			writer.WriteStartElement("EnlistmentTraceIdentifier");
			writer.WriteElementString("ResourceManagerId", enId.ResourceManagerIdentifier.ToString());
			TraceHelper.WriteTxId(writer, enId.TransactionTraceId);
			writer.WriteElementString("EnlistmentIdentifier", enId.EnlistmentIdentifier.ToString(CultureInfo.CurrentCulture));
			writer.WriteEndElement();
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000165F8 File Offset: 0x000159F8
		internal static void WriteTraceSource(XmlWriter writer, string traceSource)
		{
			writer.WriteElementString("TraceSource", traceSource);
		}
	}
}
