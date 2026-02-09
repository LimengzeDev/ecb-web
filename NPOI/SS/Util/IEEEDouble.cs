using System;

namespace NPOI.SS.Util
{
	// Token: 0x02000561 RID: 1377
	public class IEEEDouble
	{
		// Token: 0x06002E28 RID: 11816 RVA: 0x00093333 File Offset: 0x00091533
		public static int GetBiasedExponent(long rawBits)
		{
			return (int)((rawBits & 9218868437227405312L) >> 52);
		}

		// Token: 0x04001735 RID: 5941
		private const long EXPONENT_MASK = 9218868437227405312L;

		// Token: 0x04001736 RID: 5942
		private const int EXPONENT_SHIFT = 52;

		// Token: 0x04001737 RID: 5943
		public const long FRAC_MASK = 4503599627370495L;

		// Token: 0x04001738 RID: 5944
		public const int EXPONENT_BIAS = 1023;

		// Token: 0x04001739 RID: 5945
		public const long FRAC_ASSUMED_HIGH_BIT = 4503599627370496L;

		// Token: 0x0400173A RID: 5946
		public const int BIASED_EXPONENT_SPECIAL_VALUE = 2047;
	}
}
