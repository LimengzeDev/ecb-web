using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000063 RID: 99
	public class XSSFFirstHeader : XSSFHeaderFooter, IHeader, IHeaderFooter
	{
		// Token: 0x0600060A RID: 1546 RVA: 0x000179CB File Offset: 0x00015BCB
		public XSSFFirstHeader(CT_HeaderFooter headerFooter) : base(headerFooter)
		{
			headerFooter.differentFirst = true;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000179DB File Offset: 0x00015BDB
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x000179E8 File Offset: 0x00015BE8
		public override string Text
		{
			get
			{
				return base.GetHeaderFooter().firstHeader;
			}
			set
			{
				if (value == null)
				{
					base.GetHeaderFooter().firstHeader = null;
					return;
				}
				base.GetHeaderFooter().firstHeader = value;
			}
		}
	}
}
