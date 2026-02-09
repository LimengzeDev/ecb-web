using System;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.XWPF.UserModel;

namespace NPOI.XWPF.Model
{
	// Token: 0x0200009D RID: 157
	public class XWPFCommentsDecorator : XWPFParagraphDecorator
	{
		// Token: 0x060008FF RID: 2303 RVA: 0x00023426 File Offset: 0x00021626
		public XWPFCommentsDecorator(XWPFParagraphDecorator nextDecorator) : this(nextDecorator.paragraph, nextDecorator)
		{
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00023438 File Offset: 0x00021638
		public XWPFCommentsDecorator(XWPFParagraph paragraph, XWPFParagraphDecorator nextDecorator) : base(paragraph, nextDecorator)
		{
			this.commentText = new StringBuilder();
			foreach (CT_MarkupRange ct_MarkupRange in paragraph.GetCTP().GetCommentRangeStartList())
			{
				XWPFComment commentByID;
				if ((commentByID = paragraph.Document.GetCommentByID(ct_MarkupRange.id)) != null)
				{
					this.commentText.Append("\tComment by " + commentByID.Author + ": " + commentByID.Text);
				}
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x000234D4 File Offset: 0x000216D4
		public string GetCommentText()
		{
			return this.commentText.ToString();
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x000234E1 File Offset: 0x000216E1
		public override string Text
		{
			get
			{
				return base.Text + this.commentText;
			}
		}

		// Token: 0x0400020D RID: 525
		private StringBuilder commentText;
	}
}
