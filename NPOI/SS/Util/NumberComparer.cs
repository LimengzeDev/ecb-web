using System;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000566 RID: 1382
	public class NumberComparer
	{
		// Token: 0x06002E48 RID: 11848 RVA: 0x00093B08 File Offset: 0x00091D08
		public static int Compare(double a, double b)
		{
			long num = BitConverter.DoubleToInt64Bits(a);
			long num2 = BitConverter.DoubleToInt64Bits(b);
			int biasedExponent = IEEEDouble.GetBiasedExponent(num);
			int biasedExponent2 = IEEEDouble.GetBiasedExponent(num2);
			if (biasedExponent == 2047)
			{
				throw new ArgumentException("Special double values are not allowed: " + NumberComparer.ToHex(a));
			}
			if (biasedExponent2 == 2047)
			{
				throw new ArgumentException("Special double values are not allowed: " + NumberComparer.ToHex(a));
			}
			bool flag = num < 0L;
			bool flag2 = num2 < 0L;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				int num3 = biasedExponent - biasedExponent2;
				int num4 = Math.Abs(num3);
				if (num4 > 1)
				{
					if (!flag)
					{
						return num3;
					}
					return -num3;
				}
				else
				{
					if (num4 != 1 && num == num2)
					{
						return 0;
					}
					if (biasedExponent == 0)
					{
						if (biasedExponent2 == 0)
						{
							return NumberComparer.CompareSubnormalNumbers(num & 4503599627370495L, num2 & 4503599627370495L, flag);
						}
						return -NumberComparer.CompareAcrossSubnormalThreshold(num2, num, flag);
					}
					else
					{
						if (biasedExponent2 == 0)
						{
							return NumberComparer.CompareAcrossSubnormalThreshold(num, num2, flag);
						}
						ExpandedDouble expandedDouble = ExpandedDouble.FromRawBitsAndExponent(num, biasedExponent - 1023);
						ExpandedDouble expandedDouble2 = ExpandedDouble.FromRawBitsAndExponent(num2, biasedExponent2 - 1023);
						NormalisedDecimal normalisedDecimal = expandedDouble.NormaliseBaseTen().RoundUnits();
						NormalisedDecimal other = expandedDouble2.NormaliseBaseTen().RoundUnits();
						num3 = normalisedDecimal.CompareNormalised(other);
						if (flag)
						{
							return -num3;
						}
						return num3;
					}
				}
			}
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x00093C40 File Offset: 0x00091E40
		private static int CompareSubnormalNumbers(long fracA, long fracB, bool isNegative)
		{
			int num = (fracA > fracB) ? 1 : ((fracA < fracB) ? -1 : 0);
			if (!isNegative)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x00093C64 File Offset: 0x00091E64
		private static int CompareAcrossSubnormalThreshold(long normalRawBitsA, long subnormalRawBitsB, bool isNegative)
		{
			long num = subnormalRawBitsB & 4503599627370495L;
			if (num == 0L)
			{
				if (!isNegative)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				long num2 = normalRawBitsA & 4503599627370495L;
				if (num2 <= 7L && num >= 4503599627370490L)
				{
					if (num2 == 7L && num == 4503599627370490L)
					{
						return 0;
					}
					if (!isNegative)
					{
						return -1;
					}
					return 1;
				}
				else
				{
					if (!isNegative)
					{
						return 1;
					}
					return -1;
				}
			}
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x00093CC6 File Offset: 0x00091EC6
		private static string ToHex(double a)
		{
			return "0x" + StringUtil.ToHexString(BitConverter.DoubleToInt64Bits(a)).ToUpper();
		}
	}
}
