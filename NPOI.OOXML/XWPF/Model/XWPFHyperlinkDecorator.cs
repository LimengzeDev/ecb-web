using System;
using System.Text;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.XWPF.UserModel;

namespace NPOI.XWPF.Model
{
	// Token: 0x0200009F RID: 159
	public class XWPFHyperlinkDecorator : XWPFParagraphDecorator
	{
		// Token: 0x06000920 RID: 2336 RVA: 0x00023EB0 File Offset: 0x000220B0
		public XWPFHyperlinkDecorator(XWPFParagraphDecorator nextDecorator, bool outputHyperlinkUrls) : this(nextDecorator.paragraph, nextDecorator, outputHyperlinkUrls)
		{
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00023EC0 File Offset: 0x000220C0
		public XWPFHyperlinkDecorator(XWPFParagraph prgrph, XWPFParagraphDecorator nextDecorator, bool outputHyperlinkUrls) : base(prgrph, nextDecorator)
		{
			this.hyperlinkText = new StringBuilder();
			foreach (CT_Hyperlink1 ct_Hyperlink in this.paragraph.GetCTP().GetHyperlinkList())
			{
				foreach (CT_R ct_R in ct_Hyperlink.GetRList())
				{
					foreach (CT_Text ct_Text in ct_R.GetTList())
					{
						this.hyperlinkText.Append(ct_Text.Value);
					}
				}
				if (outputHyperlinkUrls && this.paragraph.Document.GetHyperlinkByID(ct_Hyperlink.id) != null)
				{
					this.hyperlinkText.Append(" <" + this.paragraph.Document.GetHyperlinkByID(ct_Hyperlink.id).URL + ">");
				}
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00024004 File Offset: 0x00022204
		public override string Text
		{
			get
			{
				return base.Text + this.hyperlinkText;
			}
		}

		// Token: 0x04000218 RID: 536
		private StringBuilder hyperlinkText;
	}
}
