using System;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000BA RID: 186
	public class XWPFComment
	{
		// Token: 0x0600096D RID: 2413 RVA: 0x00024764 File Offset: 0x00022964
		public XWPFComment(CT_Comment comment, XWPFDocument document)
		{
			this.text = new StringBuilder();
			this.id = comment.id.ToString();
			this.author = comment.author;
			foreach (CT_P prgrph in comment.GetPList())
			{
				XWPFParagraph xwpfparagraph = new XWPFParagraph(prgrph, document);
				this.text.Append(xwpfparagraph.Text);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x000247F4 File Offset: 0x000229F4
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x000247FC File Offset: 0x000229FC
		public string Author
		{
			get
			{
				return this.author;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x00024804 File Offset: 0x00022A04
		public string Text
		{
			get
			{
				return this.text.ToString();
			}
		}

		// Token: 0x04000372 RID: 882
		protected string id;

		// Token: 0x04000373 RID: 883
		protected string author;

		// Token: 0x04000374 RID: 884
		protected StringBuilder text;
	}
}
