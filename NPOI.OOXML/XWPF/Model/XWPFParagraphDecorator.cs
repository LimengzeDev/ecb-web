using System;
using NPOI.XWPF.UserModel;

namespace NPOI.XWPF.Model
{
	// Token: 0x0200009C RID: 156
	public abstract class XWPFParagraphDecorator
	{
		// Token: 0x060008FC RID: 2300 RVA: 0x000233E5 File Offset: 0x000215E5
		public XWPFParagraphDecorator(XWPFParagraph paragraph) : this(paragraph, null)
		{
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000233EF File Offset: 0x000215EF
		public XWPFParagraphDecorator(XWPFParagraph paragraph, XWPFParagraphDecorator nextDecorator)
		{
			this.paragraph = paragraph;
			this.nextDecorator = nextDecorator;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00023405 File Offset: 0x00021605
		public virtual string Text
		{
			get
			{
				if (this.nextDecorator != null)
				{
					return this.nextDecorator.Text;
				}
				return this.paragraph.Text;
			}
		}

		// Token: 0x0400020B RID: 523
		internal XWPFParagraph paragraph;

		// Token: 0x0400020C RID: 524
		internal XWPFParagraphDecorator nextDecorator;
	}
}
