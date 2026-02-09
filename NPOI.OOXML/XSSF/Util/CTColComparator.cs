using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.Util
{
	// Token: 0x02000094 RID: 148
	public class CTColComparator : Comparer<CT_Col>
	{
		// Token: 0x060008D2 RID: 2258 RVA: 0x000229DC File Offset: 0x00020BDC
		public override int Compare(CT_Col o1, CT_Col o2)
		{
			if (o1.min < o2.min)
			{
				return -1;
			}
			if (o1.min > o2.min)
			{
				return 1;
			}
			if (o1.max < o2.max)
			{
				return -1;
			}
			if (o1.max > o2.max)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x040001FC RID: 508
		public static IComparer<CT_Col> BY_MAX = new CTColComparator.CTColComparatorByMax();

		// Token: 0x040001FD RID: 509
		public static IComparer<CT_Col> BY_MIN_MAX = new CTColComparator.CTColComparatorByMinMax();

		// Token: 0x02000095 RID: 149
		public class CTColComparatorByMinMax : CTColComparator
		{
			// Token: 0x060008D5 RID: 2261 RVA: 0x00022A48 File Offset: 0x00020C48
			public override int Compare(CT_Col col1, CT_Col col2)
			{
				long num = (long)((ulong)col1.min);
				long num2 = (long)((ulong)col2.min);
				if (num < num2)
				{
					return -1;
				}
				if (num <= num2)
				{
					return CTColComparator.BY_MAX.Compare(col1, col2);
				}
				return 1;
			}
		}

		// Token: 0x02000096 RID: 150
		public class CTColComparatorByMax : CTColComparator
		{
			// Token: 0x060008D7 RID: 2263 RVA: 0x00022A88 File Offset: 0x00020C88
			public override int Compare(CT_Col col1, CT_Col col2)
			{
				long num = (long)((ulong)col1.max);
				long num2 = (long)((ulong)col2.max);
				if (num < num2)
				{
					return -1;
				}
				if (num <= num2)
				{
					return 0;
				}
				return 1;
			}
		}
	}
}
