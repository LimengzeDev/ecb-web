using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C6 RID: 198
	public class XWPFHyperlinkRun : XWPFRun
	{
		// Token: 0x06000A71 RID: 2673 RVA: 0x000288B4 File Offset: 0x00026AB4
		public XWPFHyperlinkRun(CT_Hyperlink1 hyperlink, CT_R Run, IRunBody p) : base(Run, p)
		{
			this.hyperlink = hyperlink;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x000288C5 File Offset: 0x00026AC5
		public CT_Hyperlink1 GetCTHyperlink()
		{
			return this.hyperlink;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x000288CD File Offset: 0x00026ACD
		public string GetAnchor()
		{
			return this.hyperlink.anchor;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x000288DA File Offset: 0x00026ADA
		public string GetHyperlinkId()
		{
			return this.hyperlink.id;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000288E7 File Offset: 0x00026AE7
		public void SetHyperlinkId(string id)
		{
			this.hyperlink.id = id;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000288F8 File Offset: 0x00026AF8
		public XWPFHyperlink GetHyperlink(XWPFDocument document)
		{
			string hyperlinkId = this.GetHyperlinkId();
			if (hyperlinkId == null)
			{
				return null;
			}
			return document.GetHyperlinkByID(hyperlinkId);
		}

		// Token: 0x040003A1 RID: 929
		private CT_Hyperlink1 hyperlink;
	}
}
