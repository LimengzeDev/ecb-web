using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004B0 RID: 1200
	public class CommentsDocument
	{
		// Token: 0x06002EBB RID: 11963 RVA: 0x00078B04 File Offset: 0x00076D04
		public CommentsDocument()
		{
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x00078B0C File Offset: 0x00076D0C
		public CommentsDocument(CT_Comments comments)
		{
			this.comments = comments;
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x00078B1C File Offset: 0x00076D1C
		public static CommentsDocument Parse(XmlDocument xmlDoc, XmlNamespaceManager namespaceManager)
		{
			return new CommentsDocument
			{
				comments = CT_Comments.Parse(xmlDoc.DocumentElement, namespaceManager)
			};
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x00078B42 File Offset: 0x00076D42
		public CT_Comments GetComments()
		{
			return this.comments;
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x00078B4A File Offset: 0x00076D4A
		public void SetComments(CT_Comments comments)
		{
			this.comments = comments;
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x00078B54 File Offset: 0x00076D54
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.comments.Write(streamWriter);
			}
		}

		// Token: 0x04001E23 RID: 7715
		private CT_Comments comments;
	}
}
