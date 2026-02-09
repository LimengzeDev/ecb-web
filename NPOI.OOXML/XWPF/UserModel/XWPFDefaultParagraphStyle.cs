using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000BB RID: 187
	public class XWPFDefaultParagraphStyle
	{
		// Token: 0x06000971 RID: 2417 RVA: 0x00024811 File Offset: 0x00022A11
		public XWPFDefaultParagraphStyle(CT_PPr ppr)
		{
			this.ppr = ppr;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00024820 File Offset: 0x00022A20
		protected internal CT_PPr GetPPr()
		{
			return this.ppr;
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00024828 File Offset: 0x00022A28
		public int SpacingAfter
		{
			get
			{
				if (this.ppr.IsSetSpacing())
				{
					return (int)this.ppr.spacing.after;
				}
				return -1;
			}
		}

		// Token: 0x04000375 RID: 885
		private CT_PPr ppr;
	}
}
