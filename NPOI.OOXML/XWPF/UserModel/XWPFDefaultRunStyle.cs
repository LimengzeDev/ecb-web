using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000BC RID: 188
	public class XWPFDefaultRunStyle
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x0002484A File Offset: 0x00022A4A
		public XWPFDefaultRunStyle(CT_RPr rpr)
		{
			this.rpr = rpr;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00024859 File Offset: 0x00022A59
		protected internal CT_RPr GetRPr()
		{
			return this.rpr;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00024861 File Offset: 0x00022A61
		public int FontSize
		{
			get
			{
				if (this.rpr.IsSetSz())
				{
					return (int)this.rpr.sz.val / 2;
				}
				return -1;
			}
		}

		// Token: 0x04000376 RID: 886
		private CT_RPr rpr;
	}
}
