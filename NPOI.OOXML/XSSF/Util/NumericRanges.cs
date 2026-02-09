using System;

namespace NPOI.XSSF.Util
{
	// Token: 0x02000098 RID: 152
	public class NumericRanges
	{
		// Token: 0x060008EB RID: 2283 RVA: 0x00022EA4 File Offset: 0x000210A4
		public static long[] GetOverlappingRange(long[] range1, long[] range2)
		{
			int overlappingType = NumericRanges.GetOverlappingType(range1, range2);
			if (overlappingType == 0)
			{
				return new long[]
				{
					range2[0],
					range1[1]
				};
			}
			if (overlappingType == 1)
			{
				return new long[]
				{
					range1[0],
					range2[1]
				};
			}
			if (overlappingType == 3)
			{
				return range1;
			}
			if (overlappingType == 2)
			{
				return range2;
			}
			return new long[]
			{
				-1L,
				-1L
			};
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00022F08 File Offset: 0x00021108
		public static int GetOverlappingType(long[] range1, long[] range2)
		{
			long num = range1[0];
			long num2 = range1[1];
			long num3 = range2[0];
			long num4 = range2[1];
			if (num >= num3 && num2 <= num4)
			{
				return 3;
			}
			if (num3 >= num && num4 <= num2)
			{
				return 2;
			}
			if (num3 >= num && num3 <= num2 && num4 >= num2)
			{
				return 0;
			}
			if (num >= num3 && num <= num4 && num2 >= num4)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x04000201 RID: 513
		public const int NO_OVERLAPS = -1;

		// Token: 0x04000202 RID: 514
		public const int OVERLAPS_1_MINOR = 0;

		// Token: 0x04000203 RID: 515
		public const int OVERLAPS_2_MINOR = 1;

		// Token: 0x04000204 RID: 516
		public const int OVERLAPS_1_WRAPS = 2;

		// Token: 0x04000205 RID: 517
		public const int OVERLAPS_2_WRAPS = 3;
	}
}
