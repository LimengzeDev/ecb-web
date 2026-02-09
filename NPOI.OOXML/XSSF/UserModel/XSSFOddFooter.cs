using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200006D RID: 109
	public class XSSFOddFooter : XSSFHeaderFooter, IFooter, IHeaderFooter
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x00019AFF File Offset: 0x00017CFF
		public XSSFOddFooter(CT_HeaderFooter headerFooter) : base(headerFooter)
		{
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00019B08 File Offset: 0x00017D08
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00019B15 File Offset: 0x00017D15
		public override string Text
		{
			get
			{
				return base.GetHeaderFooter().oddFooter;
			}
			set
			{
				base.GetHeaderFooter().oddFooter = value;
			}
		}
	}
}
