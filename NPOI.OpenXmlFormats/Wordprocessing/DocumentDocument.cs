using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200067D RID: 1661
	public class DocumentDocument
	{
		// Token: 0x06004634 RID: 17972 RVA: 0x000AAA90 File Offset: 0x000A8C90
		public DocumentDocument()
		{
		}

		// Token: 0x06004635 RID: 17973 RVA: 0x000AAA98 File Offset: 0x000A8C98
		public static DocumentDocument Parse(XmlDocument doc, XmlNamespaceManager namespaceMgr)
		{
			CT_Document ct_Document = CT_Document.Parse(doc.DocumentElement, namespaceMgr);
			return new DocumentDocument(ct_Document);
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x000AAAB8 File Offset: 0x000A8CB8
		public DocumentDocument(CT_Document document)
		{
			this.document = document;
		}

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x06004637 RID: 17975 RVA: 0x000AAAC7 File Offset: 0x000A8CC7
		public CT_Document Document
		{
			get
			{
				return this.document;
			}
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x000AAAD0 File Offset: 0x000A8CD0
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.document.Write(streamWriter);
			}
		}

		// Token: 0x04002C25 RID: 11301
		private CT_Document document;
	}
}
