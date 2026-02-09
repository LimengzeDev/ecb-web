using System;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000562 RID: 1378
	public class MutableFPNumber
	{
		// Token: 0x06002E2A RID: 11818 RVA: 0x0009334C File Offset: 0x0009154C
		public MutableFPNumber(BigInteger frac, int binaryExponent)
		{
			this._significand = frac;
			this._binaryExponent = binaryExponent;
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x00093362 File Offset: 0x00091562
		public MutableFPNumber Copy()
		{
			return new MutableFPNumber(this._significand, this._binaryExponent);
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x00093378 File Offset: 0x00091578
		public void Normalise64bit()
		{
			int num = this._significand.BitLength();
			int num2 = num - 64;
			if (num2 == 0)
			{
				return;
			}
			if (num2 < 0)
			{
				throw new InvalidOperationException("Not enough precision");
			}
			this._binaryExponent += num2;
			if (num2 > 32)
			{
				int num3 = num2 - 1 & 16777184;
				this._significand >>= num3;
				num2 -= num3;
				num -= num3;
			}
			if (num2 < 1)
			{
				throw new InvalidOperationException();
			}
			this._significand = MutableFPNumber.Rounder.Round(this._significand, num2);
			if (this._significand.BitLength() > num)
			{
				num2++;
				this._binaryExponent++;
			}
			this._significand >>= num2;
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x0009342E File Offset: 0x0009162E
		public int Get64BitNormalisedExponent()
		{
			return this._binaryExponent + this._significand.BitLength() - 64;
		}

		// Token: 0x06002E2E RID: 11822 RVA: 0x00093448 File Offset: 0x00091648
		public bool IsBelowMaxRep()
		{
			int n = this._significand.BitLength() - 64;
			return this._significand.CompareTo(MutableFPNumber.BI_MAX_BASE.ShiftLeft(n)) < 0;
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x00093480 File Offset: 0x00091680
		public bool IsAboveMinRep()
		{
			int n = this._significand.BitLength() - 64;
			return this._significand.CompareTo(MutableFPNumber.BI_MIN_BASE.ShiftLeft(n)) > 0;
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000934B8 File Offset: 0x000916B8
		public NormalisedDecimal CreateNormalisedDecimal(int pow10)
		{
			int num = this._binaryExponent - 39;
			int fracPart = this._significand.IntValue() << num & 16777088;
			long wholePart = (this._significand >> 64 - this._binaryExponent - 1).LongValue();
			return new NormalisedDecimal(wholePart, fracPart, pow10);
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x0009350C File Offset: 0x0009170C
		public void multiplyByPowerOfTen(int pow10)
		{
			MutableFPNumber.TenPower instance = MutableFPNumber.TenPower.GetInstance(Math.Abs(pow10));
			if (pow10 < 0)
			{
				this.mulShift(instance._divisor, instance._divisorShift);
				return;
			}
			this.mulShift(instance._multiplicand, instance._multiplierShift);
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x00093550 File Offset: 0x00091750
		private void mulShift(BigInteger multiplicand, int multiplierShift)
		{
			this._significand *= multiplicand;
			this._binaryExponent += multiplierShift;
			int num = this._significand.BitLength() - 72 & -32;
			if (num > 0)
			{
				this._significand >>= num;
				this._binaryExponent += num;
			}
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000935B3 File Offset: 0x000917B3
		public ExpandedDouble CreateExpandedDouble()
		{
			return new ExpandedDouble(this._significand, this._binaryExponent);
		}

		// Token: 0x0400173B RID: 5947
		private const int C_64 = 64;

		// Token: 0x0400173C RID: 5948
		private const int MIN_PRECISION = 72;

		// Token: 0x0400173D RID: 5949
		private static readonly BigInteger BI_MIN_BASE = new BigInteger(new int[]
		{
			-1243209484,
			2147477094
		}, 1);

		// Token: 0x0400173E RID: 5950
		private static readonly BigInteger BI_MAX_BASE = new BigInteger(new int[]
		{
			-480270031,
			-1610620928
		}, 1);

		// Token: 0x0400173F RID: 5951
		private BigInteger _significand;

		// Token: 0x04001740 RID: 5952
		private int _binaryExponent;

		// Token: 0x02000563 RID: 1379
		private class Rounder
		{
			// Token: 0x06002E35 RID: 11829 RVA: 0x0009361C File Offset: 0x0009181C
			static Rounder()
			{
				BigInteger[] array = new BigInteger[33];
				long num = 1L;
				for (int i = 1; i < array.Length; i++)
				{
					array[i] = new BigInteger(num);
					num <<= 1;
				}
				MutableFPNumber.Rounder.HALF_BITS = array;
			}

			// Token: 0x06002E36 RID: 11830 RVA: 0x00093655 File Offset: 0x00091855
			public static BigInteger Round(BigInteger bi, int nBits)
			{
				if (nBits < 1)
				{
					return bi;
				}
				return bi + MutableFPNumber.Rounder.HALF_BITS[nBits];
			}

			// Token: 0x04001741 RID: 5953
			private static BigInteger[] HALF_BITS;
		}

		// Token: 0x02000564 RID: 1380
		private class TenPower
		{
			// Token: 0x06002E38 RID: 11832 RVA: 0x00093674 File Offset: 0x00091874
			private TenPower(int index)
			{
				BigInteger bigInteger = MutableFPNumber.TenPower.FIVE.Pow(index);
				int num = bigInteger.BitLength();
				int shiftVal = 80 + num;
				BigInteger bigInteger2 = (BigInteger.One << shiftVal) / bigInteger;
				int num2 = bigInteger2.BitLength() - 80;
				this._divisor = bigInteger2 >> num2;
				num -= num2;
				this._divisorShift = -(num + index + 80);
				int num3 = bigInteger.BitLength() - 68;
				if (num3 > 0)
				{
					this._multiplierShift = index + num3;
					this._multiplicand = bigInteger >> num3;
					return;
				}
				this._multiplierShift = index;
				this._multiplicand = bigInteger;
			}

			// Token: 0x06002E39 RID: 11833 RVA: 0x00093714 File Offset: 0x00091914
			public static MutableFPNumber.TenPower GetInstance(int index)
			{
				MutableFPNumber.TenPower tenPower = MutableFPNumber.TenPower._cache[index];
				if (tenPower == null)
				{
					tenPower = new MutableFPNumber.TenPower(index);
					MutableFPNumber.TenPower._cache[index] = tenPower;
				}
				return tenPower;
			}

			// Token: 0x04001742 RID: 5954
			private static readonly BigInteger FIVE = new BigInteger(5L);

			// Token: 0x04001743 RID: 5955
			private static MutableFPNumber.TenPower[] _cache = new MutableFPNumber.TenPower[350];

			// Token: 0x04001744 RID: 5956
			public BigInteger _multiplicand;

			// Token: 0x04001745 RID: 5957
			public BigInteger _divisor;

			// Token: 0x04001746 RID: 5958
			public int _divisorShift;

			// Token: 0x04001747 RID: 5959
			public int _multiplierShift;
		}
	}
}
