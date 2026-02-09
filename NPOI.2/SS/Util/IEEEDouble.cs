using System;

namespace NPOI.SS.Util
{
	// Token: 0x020000EB RID: 235
	public class IEEEDouble
	{
		// Token: 0x06000814 RID: 2068 RVA: 0x00012A0E File Offset: 0x00010C0E
		public static int GetBiasedExponent(long rawBits)
		{
			return (int)((rawBits & IEEEDouble.EXPONENT_MASK) >> IEEEDouble.EXPONENT_SHIFT);
		}

		// Token: 0x0400034B RID: 843
		private static long EXPONENT_MASK = 9218868437227405312L;

		// Token: 0x0400034C RID: 844
		private static int EXPONENT_SHIFT = 52;

		// Token: 0x0400034D RID: 845
		public static long FRAC_MASK = 4503599627370495L;

		// Token: 0x0400034E RID: 846
		public static int EXPONENT_BIAS = 1023;

		// Token: 0x0400034F RID: 847
		public static long FRAC_ASSUMED_HIGH_BIT = 1L << IEEEDouble.EXPONENT_SHIFT;

		// Token: 0x04000350 RID: 848
		public static int BIASED_EXPONENT_SPECIAL_VALUE = 2047;
	}
}
