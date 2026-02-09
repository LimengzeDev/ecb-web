using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B2 RID: 690
	public class EndnotesDocument
	{
		// Token: 0x06001ED8 RID: 7896 RVA: 0x0004918C File Offset: 0x0004738C
		public EndnotesDocument()
		{
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x00049194 File Offset: 0x00047394
		public static EndnotesDocument Parse(XmlDocument doc, XmlNamespaceManager namespaceMgr)
		{
			CT_Endnotes ct_Endnotes = CT_Endnotes.Parse(doc.DocumentElement, namespaceMgr);
			return new EndnotesDocument(ct_Endnotes);
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x000491B4 File Offset: 0x000473B4
		public EndnotesDocument(CT_Endnotes endnotes)
		{
			this.endnotes = endnotes;
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000491C3 File Offset: 0x000473C3
		public CT_Endnotes Endnotes
		{
			get
			{
				return this.endnotes;
			}
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x000491CC File Offset: 0x000473CC
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.endnotes.Write(streamWriter);
			}
		}

		// Token: 0x04000FA0 RID: 4000
		private CT_Endnotes endnotes;
	}
}
