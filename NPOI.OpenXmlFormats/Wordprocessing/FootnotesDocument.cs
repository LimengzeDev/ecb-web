using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002AC RID: 684
	public class FootnotesDocument
	{
		// Token: 0x06001EB8 RID: 7864 RVA: 0x00048E4C File Offset: 0x0004704C
		public FootnotesDocument()
		{
			this.footnotes = new CT_Footnotes();
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x00048E60 File Offset: 0x00047060
		public static FootnotesDocument Parse(XmlDocument doc, XmlNamespaceManager namespaceMgr)
		{
			CT_Footnotes ct_Footnotes = CT_Footnotes.Parse(doc.DocumentElement, namespaceMgr);
			return new FootnotesDocument(ct_Footnotes);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x00048E80 File Offset: 0x00047080
		public FootnotesDocument(CT_Footnotes footnotes)
		{
			this.footnotes = footnotes;
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06001EBB RID: 7867 RVA: 0x00048E8F File Offset: 0x0004708F
		public CT_Footnotes Footnotes
		{
			get
			{
				return this.footnotes;
			}
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x00048E98 File Offset: 0x00047098
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.footnotes.Write(streamWriter);
			}
		}

		// Token: 0x04000F9A RID: 3994
		private CT_Footnotes footnotes;
	}
}
