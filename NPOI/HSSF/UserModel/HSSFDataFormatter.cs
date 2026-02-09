using System;
using System.Globalization;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000110 RID: 272
	public class HSSFDataFormatter : DataFormatter
	{
		// Token: 0x060006E9 RID: 1769 RVA: 0x00018DD1 File Offset: 0x00016FD1
		public HSSFDataFormatter(CultureInfo locale) : base(locale)
		{
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00018DDA File Offset: 0x00016FDA
		public HSSFDataFormatter() : this(CultureInfo.CurrentCulture)
		{
		}
	}
}
