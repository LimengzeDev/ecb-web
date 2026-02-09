using System;
using System.Text;

namespace NPOI.SS.Util
{
	// Token: 0x02000567 RID: 1383
	public class NumberToTextConverter
	{
		// Token: 0x06002E4D RID: 11853 RVA: 0x00093CEA File Offset: 0x00091EEA
		private NumberToTextConverter()
		{
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x00093CF2 File Offset: 0x00091EF2
		public static string ToText(double value)
		{
			return NumberToTextConverter.RawDoubleBitsToText(BitConverter.DoubleToInt64Bits(value));
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x00093D00 File Offset: 0x00091F00
		public static string RawDoubleBitsToText(long pRawBits)
		{
			long num = pRawBits;
			bool flag = num < 0L;
			if (flag)
			{
				num &= long.MaxValue;
			}
			if (num == 0L)
			{
				if (!flag)
				{
					return "0";
				}
				return "-0";
			}
			else
			{
				ExpandedDouble expandedDouble = new ExpandedDouble(num);
				if (expandedDouble.GetBinaryExponent() >= -1022)
				{
					if (expandedDouble.GetBinaryExponent() == 1024)
					{
						if (num == -276939487313920L)
						{
							return "3.484840871308E+308";
						}
						flag = false;
					}
					NormalisedDecimal pnd = expandedDouble.NormaliseBaseTen();
					StringBuilder stringBuilder = new StringBuilder(21);
					if (flag)
					{
						stringBuilder.Append('-');
					}
					NumberToTextConverter.ConvertToText(stringBuilder, pnd);
					return stringBuilder.ToString();
				}
				if (!flag)
				{
					return "0";
				}
				return "-0";
			}
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x00093DA8 File Offset: 0x00091FA8
		private static void ConvertToText(StringBuilder sb, NormalisedDecimal pnd)
		{
			NormalisedDecimal normalisedDecimal = pnd.RoundUnits();
			int num = normalisedDecimal.GetDecimalExponent();
			string text;
			if (Math.Abs(num) > 98)
			{
				text = normalisedDecimal.GetSignificantDecimalDigitsLastDigitRounded();
				if (text.Length == 16)
				{
					num++;
				}
			}
			else
			{
				text = normalisedDecimal.GetSignificantDecimalDigits();
			}
			int countSigDigits = NumberToTextConverter.CountSignifantDigits(text);
			if (num < 0)
			{
				NumberToTextConverter.FormatLessThanOne(sb, text, num, countSigDigits);
				return;
			}
			NumberToTextConverter.FormatGreaterThanOne(sb, text, num, countSigDigits);
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x00093E0C File Offset: 0x0009200C
		private static void FormatLessThanOne(StringBuilder sb, string decimalDigits, int decExponent, int countSigDigits)
		{
			int num = -decExponent - 1;
			int nDigits = 2 + num + countSigDigits;
			if (NumberToTextConverter.NeedsScientificNotation(nDigits))
			{
				sb.Append(decimalDigits[0]);
				if (countSigDigits > 1)
				{
					sb.Append('.');
					sb.Append(decimalDigits.Substring(1, countSigDigits - 1));
				}
				sb.Append("E-");
				NumberToTextConverter.AppendExp(sb, -decExponent);
				return;
			}
			sb.Append("0.");
			for (int i = num; i > 0; i--)
			{
				sb.Append('0');
			}
			sb.Append(decimalDigits.Substring(0, countSigDigits));
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x00093EA0 File Offset: 0x000920A0
		private static void FormatGreaterThanOne(StringBuilder sb, string decimalDigits, int decExponent, int countSigDigits)
		{
			if (decExponent > 19)
			{
				sb.Append(decimalDigits[0]);
				if (countSigDigits > 1)
				{
					sb.Append('.');
					sb.Append(decimalDigits.Substring(1, countSigDigits - 1));
				}
				sb.Append("E+");
				NumberToTextConverter.AppendExp(sb, decExponent);
				return;
			}
			int num = countSigDigits - decExponent - 1;
			if (num > 0)
			{
				sb.Append(decimalDigits.Substring(0, decExponent + 1));
				sb.Append('.');
				sb.Append(decimalDigits.Substring(decExponent + 1, num));
				return;
			}
			sb.Append(decimalDigits.Substring(0, countSigDigits));
			for (int i = -num; i > 0; i--)
			{
				sb.Append('0');
			}
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x00093F4D File Offset: 0x0009214D
		private static bool NeedsScientificNotation(int nDigits)
		{
			return nDigits > 20;
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x00093F54 File Offset: 0x00092154
		private static int CountSignifantDigits(string sb)
		{
			int num = sb.Length - 1;
			while (sb[num] == '0')
			{
				num--;
				if (num < 0)
				{
					throw new Exception("No non-zero digits found");
				}
			}
			return num + 1;
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x00093F8D File Offset: 0x0009218D
		private static void AppendExp(StringBuilder sb, int val)
		{
			if (val < 10)
			{
				sb.Append('0');
				sb.Append((char)(48 + val));
				return;
			}
			sb.Append(val);
		}

		// Token: 0x04001751 RID: 5969
		private const long EXCEL_NAN_BITS = -276939487313920L;

		// Token: 0x04001752 RID: 5970
		private const int MAX_TEXT_LEN = 20;
	}
}
