using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200006E RID: 110
	public class XSSFOddHeader : XSSFHeaderFooter, IHeader, IHeaderFooter
	{
		// Token: 0x060006CD RID: 1741 RVA: 0x00019B23 File Offset: 0x00017D23
		public XSSFOddHeader(CT_HeaderFooter headerFooter) : base(headerFooter)
		{
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00019B2C File Offset: 0x00017D2C
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x00019B39 File Offset: 0x00017D39
		public override string Text
		{
			get
			{
				return base.GetHeaderFooter().oddHeader;
			}
			set
			{
				base.GetHeaderFooter().oddHeader = value;
			}
		}
	}
}
