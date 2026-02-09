using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200005F RID: 95
	public class XSSFEvenFooter : XSSFHeaderFooter, IFooter, IHeaderFooter
	{
		// Token: 0x060005FC RID: 1532 RVA: 0x000177F4 File Offset: 0x000159F4
		public XSSFEvenFooter(CT_HeaderFooter headerFooter) : base(headerFooter)
		{
			headerFooter.differentOddEven = true;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00017804 File Offset: 0x00015A04
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00017811 File Offset: 0x00015A11
		public override string Text
		{
			get
			{
				return base.GetHeaderFooter().evenFooter;
			}
			set
			{
				base.GetHeaderFooter().evenFooter = value;
			}
		}
	}
}
