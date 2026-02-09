using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Format;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x020002FD RID: 765
	public class FractionFormat : FormatBase
	{
		// Token: 0x06001CDE RID: 7390 RVA: 0x000648E8 File Offset: 0x00062AE8
		public FractionFormat(string wholePartFormatString, string denomFormatString)
		{
			this.wholePartFormatString = wholePartFormatString;
			Match match = FractionFormat.DENOM_FORMAT_PATTERN.Match(denomFormatString);
			int num = -1;
			int num2 = -1;
			if (match.Success)
			{
				if (match.Groups[2] != null && match.Groups[2].Success)
				{
					try
					{
						num = int.Parse(match.Groups[2].Value);
						if (num == 0)
						{
							num = -1;
						}
						goto IL_CA;
					}
					catch (FormatException)
					{
						goto IL_CA;
					}
				}
				if (match.Groups[1] != null && match.Groups[1].Success)
				{
					int num3 = match.Groups[1].Value.Length;
					num3 = ((num3 > FractionFormat.MAX_DENOM_POW) ? FractionFormat.MAX_DENOM_POW : num3);
					num2 = (int)Math.Pow(10.0, (double)num3);
				}
				else
				{
					num = 100;
				}
			}
			IL_CA:
			if (num <= 0 && num2 <= 0)
			{
				num = 100;
			}
			this.exactDenom = num;
			this.maxDenom = num2;
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000649E8 File Offset: 0x00062BE8
		public string Format(string num)
		{
			double num2 = 0.0;
			double.TryParse(num, out num2);
			bool flag = num2 < 0.0;
			double num3 = Math.Abs(num2);
			double num4 = Math.Floor(num3);
			double num5 = num3 - num4;
			if (num4 + num5 == 0.0)
			{
				return "0";
			}
			if (num3 < (double)(1 / Math.Max(this.exactDenom, this.maxDenom)))
			{
				return "0";
			}
			if (num4 + (double)((int)num5) == num4 + num5)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (flag)
				{
					stringBuilder.Append("-");
				}
				stringBuilder.Append((int)num4);
				return stringBuilder.ToString();
			}
			SimpleFraction simpleFraction = null;
			try
			{
				if (this.exactDenom > 0)
				{
					simpleFraction = SimpleFraction.BuildFractionExactDenominator(num5, this.exactDenom);
				}
				else
				{
					simpleFraction = SimpleFraction.BuildFractionMaxDenominator(num5, this.maxDenom);
				}
			}
			catch (FractionFormat.SimpleFractionException)
			{
				return num2.ToString();
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			if (flag)
			{
				stringBuilder2.Append("-");
			}
			if ("".Equals(this.wholePartFormatString))
			{
				int value = simpleFraction.Denominator * (int)num4 + simpleFraction.Numerator;
				stringBuilder2.Append(value).Append("/").Append(simpleFraction.Denominator);
				return stringBuilder2.ToString();
			}
			if (simpleFraction.Numerator == 0)
			{
				stringBuilder2.Append((int)num4);
				return stringBuilder2.ToString();
			}
			if (simpleFraction.Numerator == simpleFraction.Denominator)
			{
				stringBuilder2.Append((int)num4 + 1);
				return stringBuilder2.ToString();
			}
			if (num4 > 0.0)
			{
				stringBuilder2.Append((int)num4).Append(" ");
			}
			stringBuilder2.Append(simpleFraction.Numerator).Append("/").Append(simpleFraction.Denominator);
			return stringBuilder2.ToString();
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x00064BD4 File Offset: 0x00062DD4
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, int pos)
		{
			return toAppendTo.Append(this.Format(obj.ToString()));
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00064BE8 File Offset: 0x00062DE8
		public override string Format(object obj, CultureInfo culture)
		{
			return this.Format(obj.ToString());
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00064BF6 File Offset: 0x00062DF6
		public override object ParseObject(string source, int pos)
		{
			throw new NotImplementedException("Reverse parsing not supported");
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00064C02 File Offset: 0x00062E02
		public override StringBuilder Format(object obj, StringBuilder toAppendTo, CultureInfo culture)
		{
			return toAppendTo.Append(this.Format(obj, culture));
		}

		// Token: 0x04001075 RID: 4213
		private static Regex DENOM_FORMAT_PATTERN = new Regex("(?:(#+)|(\\d+))");

		// Token: 0x04001076 RID: 4214
		private static int MAX_DENOM_POW = 4;

		// Token: 0x04001077 RID: 4215
		private int exactDenom;

		// Token: 0x04001078 RID: 4216
		private int maxDenom;

		// Token: 0x04001079 RID: 4217
		private string wholePartFormatString;

		// Token: 0x020002FE RID: 766
		private class SimpleFractionException : Exception
		{
			// Token: 0x06001CE5 RID: 7397 RVA: 0x00064C29 File Offset: 0x00062E29
			public SimpleFractionException(string message) : base(message)
			{
			}
		}
	}
}
