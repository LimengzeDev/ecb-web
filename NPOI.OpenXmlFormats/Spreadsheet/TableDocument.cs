using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000595 RID: 1429
	public class TableDocument
	{
		// Token: 0x0600385F RID: 14431 RVA: 0x000889C7 File Offset: 0x00086BC7
		public TableDocument()
		{
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x000889CF File Offset: 0x00086BCF
		public TableDocument(CT_Table table)
		{
			this.ctTable = table;
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x000889E0 File Offset: 0x00086BE0
		public static TableDocument Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceMgr)
		{
			CT_Table table = CT_Table.Parse(xmldoc.DocumentElement, namespaceMgr);
			return new TableDocument(table);
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x00088A00 File Offset: 0x00086C00
		public CT_Table GetTable()
		{
			return this.ctTable;
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x00088A08 File Offset: 0x00086C08
		public void SetTable(CT_Table table)
		{
			this.ctTable = table;
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x00088A14 File Offset: 0x00086C14
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.ctTable.Write(streamWriter);
			}
		}

		// Token: 0x04002396 RID: 9110
		private CT_Table ctTable;
	}
}
