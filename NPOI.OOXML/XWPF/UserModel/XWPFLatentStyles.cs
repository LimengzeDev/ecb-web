using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C7 RID: 199
	public class XWPFLatentStyles
	{
		// Token: 0x06000A77 RID: 2679 RVA: 0x00028918 File Offset: 0x00026B18
		protected XWPFLatentStyles()
		{
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00028920 File Offset: 0x00026B20
		public XWPFLatentStyles(CT_LatentStyles latentStyles) : this(latentStyles, null)
		{
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0002892A File Offset: 0x00026B2A
		public XWPFLatentStyles(CT_LatentStyles latentStyles, XWPFStyles styles)
		{
			this.latentStyles = latentStyles;
			this.styles = styles;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00028940 File Offset: 0x00026B40
		public int NumberOfStyles
		{
			get
			{
				return this.latentStyles.SizeOfLsdExceptionArray();
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00028950 File Offset: 0x00026B50
		public bool IsLatentStyle(string latentStyleID)
		{
			foreach (CT_LsdException ex in this.latentStyles.lsdException)
			{
				if (ex.name.Equals(latentStyleID))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040003A2 RID: 930
		private CT_LatentStyles latentStyles;

		// Token: 0x040003A3 RID: 931
		protected XWPFStyles styles;
	}
}
