using System;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x0200055B RID: 1371
	public class ExpandedDouble
	{
		// Token: 0x06002E01 RID: 11777 RVA: 0x00092E10 File Offset: 0x00091010
		private static BigInteger GetFrac(long rawBits)
		{
			return ((new BigInteger(rawBits) & ExpandedDouble.BI_FRAC_MASK) | ExpandedDouble.BI_IMPLIED_FRAC_MSB) << 11;
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x00092E33 File Offset: 0x00091033
		public static ExpandedDouble FromRawBitsAndExponent(long rawBits, int exp)
		{
			return new ExpandedDouble(ExpandedDouble.GetFrac(rawBits), exp);
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x00092E44 File Offset: 0x00091044
		public ExpandedDouble(long rawBits)
		{
			int num = (int)(rawBits >> 52);
			if (num == 0)
			{
				BigInteger bigInteger = new BigInteger(rawBits) & ExpandedDouble.BI_FRAC_MASK;
				int num2 = 64 - bigInteger.BitLength();
				this._significand = bigInteger << num2;
				this._binaryExponent = (num & 2047) - 1023 - num2;
				return;
			}
			BigInteger frac = ExpandedDouble.GetFrac(rawBits);
			this._significand = frac;
			this._binaryExponent = (num & 2047) - 1023;
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x00092EBF File Offset: 0x000910BF
		public ExpandedDouble(BigInteger frac, int binaryExp)
		{
			if (frac.BitLength() != 64)
			{
				throw new ArgumentException("bad bit length");
			}
			this._significand = frac;
			this._binaryExponent = binaryExp;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x00092EEA File Offset: 0x000910EA
		public NormalisedDecimal NormaliseBaseTen()
		{
			return NormalisedDecimal.Create(this._significand, this._binaryExponent);
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x00092EFD File Offset: 0x000910FD
		public int GetBinaryExponent()
		{
			return this._binaryExponent;
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x00092F05 File Offset: 0x00091105
		public BigInteger GetSignificand()
		{
			return this._significand;
		}

		// Token: 0x04001726 RID: 5926
		private static readonly BigInteger BI_FRAC_MASK = new BigInteger(4503599627370495L);

		// Token: 0x04001727 RID: 5927
		private static readonly BigInteger BI_IMPLIED_FRAC_MSB = new BigInteger(4503599627370496L);

		// Token: 0x04001728 RID: 5928
		private BigInteger _significand;

		// Token: 0x04001729 RID: 5929
		private int _binaryExponent;
	}
}
