using System;
using NPOI.Util;

namespace NPOI.SS.Format
{
	// Token: 0x020002FF RID: 767
	public class SimpleFraction
	{
		// Token: 0x06001CE6 RID: 7398 RVA: 0x00064C34 File Offset: 0x00062E34
		public static SimpleFraction BuildFractionExactDenominator(double val, int exactDenom)
		{
			int num = (int)Math.Round(val * (double)exactDenom, MidpointRounding.AwayFromZero);
			return new SimpleFraction(num, exactDenom);
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00064C54 File Offset: 0x00062E54
		public static SimpleFraction BuildFractionMaxDenominator(double value, int maxDenominator)
		{
			return SimpleFraction.BuildFractionMaxDenominator(value, 0.0, maxDenominator, 100);
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00064C68 File Offset: 0x00062E68
		private static SimpleFraction BuildFractionMaxDenominator(double value, double epsilon, int maxDenominator, int maxIterations)
		{
			long maxValue = long.MaxValue;
			double num = value;
			long num2 = (long)Math.Floor(num);
			if (num2 > maxValue)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Overflow trying to convert ",
					value,
					" to fraction (",
					num2,
					"/",
					1L,
					")"
				}));
			}
			if (Math.Abs((double)num2 - value) < epsilon)
			{
				return new SimpleFraction((int)num2, 1);
			}
			long num3 = 1L;
			long num4 = 0L;
			long num5 = num2;
			long num6 = 1L;
			int num7 = 0;
			bool flag = false;
			long num10;
			long num11;
			for (;;)
			{
				num7++;
				double num8 = 1.0 / (num - (double)num2);
				long num9 = (long)Math.Floor(num8);
				num10 = num9 * num5 + num3;
				num11 = num9 * num6 + num4;
				if (epsilon == 0.0 && maxDenominator > 0 && Math.Abs(num11) > (long)maxDenominator && Math.Abs(num6) < (long)maxDenominator)
				{
					break;
				}
				if (num10 > maxValue || num11 > maxValue)
				{
					goto IL_108;
				}
				double num12 = (double)num10 / (double)num11;
				if (num7 < maxIterations && Math.Abs(num12 - value) > epsilon && num11 < (long)maxDenominator)
				{
					num3 = num5;
					num5 = num10;
					num4 = num6;
					num6 = num11;
					num2 = num9;
					num = num8;
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					goto Block_11;
				}
			}
			return new SimpleFraction((int)num5, (int)num6);
			IL_108:
			throw new RuntimeException(string.Concat(new object[]
			{
				"Overflow trying to convert ",
				value,
				" to fraction (",
				num10,
				"/",
				num11,
				")"
			}));
			Block_11:
			if (num7 >= maxIterations)
			{
				throw new RuntimeException(string.Concat(new object[]
				{
					"Unable to convert ",
					value,
					" to fraction after ",
					maxIterations,
					" iterations"
				}));
			}
			if (num11 < (long)maxDenominator)
			{
				return new SimpleFraction((int)num10, (int)num11);
			}
			return new SimpleFraction((int)num5, (int)num6);
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00064E7D File Offset: 0x0006307D
		public SimpleFraction(int numerator, int denominator)
		{
			this.numerator = numerator;
			this.denominator = denominator;
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x00064E93 File Offset: 0x00063093
		public int Denominator
		{
			get
			{
				return this.denominator;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x00064E9B File Offset: 0x0006309B
		public int Numerator
		{
			get
			{
				return this.numerator;
			}
		}

		// Token: 0x0400107A RID: 4218
		private int denominator;

		// Token: 0x0400107B RID: 4219
		private int numerator;
	}
}
