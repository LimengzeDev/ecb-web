using System;
using System.Xml;

namespace System.Transactions.Diagnostics
{
	// Token: 0x02000088 RID: 136
	internal abstract class TraceRecord
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000164D4 File Offset: 0x000158D4
		internal virtual string EventId
		{
			get
			{
				return "http://schemas.microsoft.com/2004/03/Transactions/EmptyTraceRecord";
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x000164E8 File Offset: 0x000158E8
		public override string ToString()
		{
			PlainXmlWriter plainXmlWriter = new PlainXmlWriter();
			this.WriteTo(plainXmlWriter);
			return plainXmlWriter.ToString();
		}

		// Token: 0x06000447 RID: 1095
		internal abstract void WriteTo(XmlWriter xml);

		// Token: 0x040001B4 RID: 436
		protected internal const string EventIdBase = "http://schemas.microsoft.com/2004/03/Transactions/";

		// Token: 0x040001B5 RID: 437
		protected internal const string NamespaceSuffix = "TraceRecord";
	}
}
