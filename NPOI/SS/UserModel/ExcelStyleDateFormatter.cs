using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000534 RID: 1332
	public class ExcelStyleDateFormatter : SimpleDateFormat
	{
		// Token: 0x06002D41 RID: 11585 RVA: 0x00090094 File Offset: 0x0008E294
		public ExcelStyleDateFormatter()
		{
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000900E8 File Offset: 0x0008E2E8
		public ExcelStyleDateFormatter(string pattern) : base(ExcelStyleDateFormatter.ProcessFormatPattern(pattern))
		{
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x00090141 File Offset: 0x0008E341
		private static string DateTimeMatchEvaluator(Match match)
		{
			return match.Groups[1].Value;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x00090154 File Offset: 0x0008E354
		private static string ProcessFormatPattern(string f)
		{
			string text = f.Replace("MMMMM", '' + "MMM" + '');
			text = Regex.Replace(text, "\\[H\\]", ''.ToString(), RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "\\[HH\\]", ''.ToString(), RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "\\[m\\]", ''.ToString(), RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "\\[mm\\]", ''.ToString(), RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "\\[s\\]", ''.ToString(), RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "\\[ss\\]", ''.ToString(), RegexOptions.IgnoreCase);
			text = text.Replace("s.000", "s.fff");
			text = text.Replace("s.00", "s." + '');
			text = text.Replace("s.0", "s." + '');
			text = text.Replace("\"", ''.ToString());
			return Regex.Replace(text, "(?<![M%])M(?!M)", "%M");
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000902A7 File Offset: 0x0008E4A7
		public void SetDateToBeFormatted(double date)
		{
			this.dateToBeFormatted = date;
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x000902B0 File Offset: 0x0008E4B0
		public override string Format(object obj, CultureInfo culture)
		{
			return this.Format((DateTime)obj, new StringBuilder(), culture).ToString();
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x000902CC File Offset: 0x0008E4CC
		public StringBuilder Format(DateTime date, StringBuilder paramStringBuilder, CultureInfo culture)
		{
			string text = string.Empty;
			if (Regex.IsMatch(this.pattern, "[yYmMdDhHsS\\-/,. :\"\\\\]+0?[ampAMP/]*"))
			{
				text = date.ToString(this.pattern, culture);
			}
			else
			{
				text = this.pattern;
			}
			if (text.IndexOf('') != -1)
			{
				text = text.Replace('', '"');
			}
			if (text.IndexOf('') != -1)
			{
				Regex regex = new Regex('' + "(\\w)\\w+" + '', RegexOptions.IgnoreCase);
				Match match = regex.Match(text);
				if (match.Success)
				{
					text = regex.Replace(text, match.Groups[1].Value);
				}
			}
			if (text.IndexOf('') != -1 || text.IndexOf('') != -1)
			{
				double num = this.dateToBeFormatted * 24.0 + 0.01;
				num = Math.Floor(num);
				text = text.Replace(''.ToString(), this.format1digit.Format(num, culture));
				text = text.Replace(''.ToString(), this.format2digits.Format(num, culture));
			}
			if (text.IndexOf('') != -1 || text.IndexOf('') != -1)
			{
				double num2 = this.dateToBeFormatted * 24.0 * 60.0 + 0.01;
				num2 = Math.Floor(num2);
				text = text.Replace(''.ToString(), this.format1digit.Format(num2, culture));
				text = text.Replace(''.ToString(), this.format2digits.Format(num2, culture));
			}
			if (text.IndexOf('') != -1 || text.IndexOf('') != -1)
			{
				double num3 = this.dateToBeFormatted * 24.0 * 60.0 * 60.0 + 0.01;
				text = text.Replace(''.ToString(), this.format1digit.Format(num3, culture));
				text = text.Replace(''.ToString(), this.format2digits.Format(num3, culture));
			}
			if (text.IndexOf('') != -1 || text.IndexOf('') != -1)
			{
				float num4 = (float)((this.dateToBeFormatted - Math.Floor(this.dateToBeFormatted)) * 24.0 * 60.0 * 60.0);
				float num5 = num4 - (float)((int)num4);
				text = text.Replace(''.ToString(), this.format3digit.Format(num5 * 10f, culture));
				text = text.Replace(''.ToString(), this.format4digits.Format(num5 * 100f, culture));
			}
			return new StringBuilder(text);
		}

		// Token: 0x04001557 RID: 5463
		public const char MMMMM_START_SYMBOL = '';

		// Token: 0x04001558 RID: 5464
		public const char MMMMM_TRUNCATE_SYMBOL = '';

		// Token: 0x04001559 RID: 5465
		public const char H_BRACKET_SYMBOL = '';

		// Token: 0x0400155A RID: 5466
		public const char HH_BRACKET_SYMBOL = '';

		// Token: 0x0400155B RID: 5467
		public const char M_BRACKET_SYMBOL = '';

		// Token: 0x0400155C RID: 5468
		public const char MM_BRACKET_SYMBOL = '';

		// Token: 0x0400155D RID: 5469
		public const char S_BRACKET_SYMBOL = '';

		// Token: 0x0400155E RID: 5470
		public const char SS_BRACKET_SYMBOL = '';

		// Token: 0x0400155F RID: 5471
		public const char L_BRACKET_SYMBOL = '';

		// Token: 0x04001560 RID: 5472
		public const char LL_BRACKET_SYMBOL = '';

		// Token: 0x04001561 RID: 5473
		public const char QUOTE_SYMBOL = '';

		// Token: 0x04001562 RID: 5474
		private DecimalFormat format1digit = new DecimalFormat("0");

		// Token: 0x04001563 RID: 5475
		private DecimalFormat format2digits = new DecimalFormat("00");

		// Token: 0x04001564 RID: 5476
		private DecimalFormat format3digit = new DecimalFormat("0");

		// Token: 0x04001565 RID: 5477
		private DecimalFormat format4digits = new DecimalFormat("00");

		// Token: 0x04001566 RID: 5478
		private double dateToBeFormatted;
	}
}
