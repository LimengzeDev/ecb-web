using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C8 RID: 200
	public class XWPFNum
	{
		// Token: 0x06000A7C RID: 2684 RVA: 0x000289B8 File Offset: 0x00026BB8
		public XWPFNum()
		{
			this.ctNum = null;
			this.numbering = null;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x000289CE File Offset: 0x00026BCE
		public XWPFNum(CT_Num ctNum)
		{
			this.ctNum = ctNum;
			this.numbering = null;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x000289E4 File Offset: 0x00026BE4
		public XWPFNum(XWPFNumbering numbering)
		{
			this.ctNum = null;
			this.numbering = numbering;
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000289FA File Offset: 0x00026BFA
		public XWPFNum(CT_Num ctNum, XWPFNumbering numbering)
		{
			this.ctNum = ctNum;
			this.numbering = numbering;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00028A10 File Offset: 0x00026C10
		public XWPFNumbering GetNumbering()
		{
			return this.numbering;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00028A18 File Offset: 0x00026C18
		public CT_Num GetCTNum()
		{
			return this.ctNum;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00028A20 File Offset: 0x00026C20
		public void SetNumbering(XWPFNumbering numbering)
		{
			this.numbering = numbering;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00028A29 File Offset: 0x00026C29
		public void SetCTNum(CT_Num ctNum)
		{
			this.ctNum = ctNum;
		}

		// Token: 0x040003A4 RID: 932
		private CT_Num ctNum;

		// Token: 0x040003A5 RID: 933
		protected XWPFNumbering numbering;
	}
}
