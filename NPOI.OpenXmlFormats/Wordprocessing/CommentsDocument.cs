using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002AB RID: 683
	public class CommentsDocument
	{
		// Token: 0x06001EB3 RID: 7859 RVA: 0x00048DC2 File Offset: 0x00046FC2
		public CommentsDocument()
		{
			this.comments = new CT_Comments();
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00048DD8 File Offset: 0x00046FD8
		public static CommentsDocument Parse(XmlDocument doc, XmlNamespaceManager NameSpaceManager)
		{
			CT_Comments ct_Comments = CT_Comments.Parse(doc.DocumentElement, NameSpaceManager);
			return new CommentsDocument(ct_Comments);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x00048DF8 File Offset: 0x00046FF8
		public CommentsDocument(CT_Comments comments)
		{
			this.comments = comments;
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x00048E07 File Offset: 0x00047007
		public CT_Comments Comments
		{
			get
			{
				return this.comments;
			}
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x00048E10 File Offset: 0x00047010
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.comments.Write(streamWriter);
			}
		}

		// Token: 0x04000F99 RID: 3993
		private CT_Comments comments;
	}
}
