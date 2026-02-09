using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000060 RID: 96
	public class XSSFEvenHeader : XSSFHeaderFooter, IHeader, IHeaderFooter
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x0001781F File Offset: 0x00015A1F
		public XSSFEvenHeader(CT_HeaderFooter headerFooter) : base(headerFooter)
		{
			headerFooter.differentOddEven = true;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0001782F File Offset: 0x00015A2F
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0001783C File Offset: 0x00015A3C
		public override string Text
		{
			get
			{
				return base.GetHeaderFooter().evenHeader;
			}
			set
			{
				base.GetHeaderFooter().evenHeader = value;
			}
		}
	}
}
