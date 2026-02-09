using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000062 RID: 98
	public class XSSFFirstFooter : XSSFHeaderFooter, IFooter, IHeaderFooter
	{
		// Token: 0x06000607 RID: 1543 RVA: 0x00017990 File Offset: 0x00015B90
		public XSSFFirstFooter(CT_HeaderFooter headerFooter) : base(headerFooter)
		{
			headerFooter.differentFirst = true;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x000179A0 File Offset: 0x00015BA0
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x000179AD File Offset: 0x00015BAD
		public override string Text
		{
			get
			{
				return base.GetHeaderFooter().firstFooter;
			}
			set
			{
				if (value == null)
				{
					base.GetHeaderFooter().firstFooter = null;
					return;
				}
				base.GetHeaderFooter().firstFooter = value;
			}
		}
	}
}
