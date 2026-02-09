using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200010F RID: 271
	public class DataFormatter
	{
		// Token: 0x060006CF RID: 1743 RVA: 0x00017EF0 File Offset: 0x000160F0
		static DataFormatter()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 255; i++)
			{
				stringBuilder.Append('#');
			}
			DataFormatter.invalidDateTimeString = stringBuilder.ToString();
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00017FDC File Offset: 0x000161DC
		public DataFormatter() : this(false)
		{
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00017FE8 File Offset: 0x000161E8
		public DataFormatter(CultureInfo culture)
		{
			this.currentCulture = culture;
			this.formats = new Hashtable();
			FormatBase instance = ZipPlusFourFormat.instance;
			this.AddFormat("00000\\-0000", instance);
			this.AddFormat("00000-0000", instance);
			FormatBase instance2 = PhoneFormat.instance;
			this.AddFormat("[<=9999999]###\\-####;\\(###\\)\\ ###\\-####", instance2);
			this.AddFormat("[<=9999999]###-####;(###) ###-####", instance2);
			this.AddFormat("###\\-####;\\(###\\)\\ ###\\-####", instance2);
			this.AddFormat("###-####;(###) ###-####", instance2);
			FormatBase instance3 = SSNFormat.instance;
			this.AddFormat("000\\-00\\-0000", instance3);
			this.AddFormat("000-00-0000", instance3);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001807F File Offset: 0x0001627F
		public DataFormatter(bool emulateCsv) : this(CultureInfo.CurrentCulture)
		{
			this.emulateCsv = emulateCsv;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00018093 File Offset: 0x00016293
		public DataFormatter(CultureInfo locale, bool emulateCsv) : this(locale)
		{
			this.emulateCsv = emulateCsv;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000180A4 File Offset: 0x000162A4
		private FormatBase GetFormat(ICell cell)
		{
			if (cell.CellStyle == null)
			{
				return null;
			}
			int dataFormat = (int)cell.CellStyle.DataFormat;
			string dataFormatString = cell.CellStyle.GetDataFormatString();
			if (dataFormatString == null || dataFormatString.Trim().Length == 0)
			{
				return null;
			}
			return this.GetFormat(cell.NumericCellValue, dataFormat, dataFormatString);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000180F4 File Offset: 0x000162F4
		private FormatBase GetFormat(double cellValue, int formatIndex, string formatStrIn)
		{
			string text = formatStrIn;
			int num = text.IndexOf(';');
			int num2 = text.LastIndexOf(';');
			if (num != -1 && num != num2)
			{
				int num3 = text.IndexOf(';', num + 1);
				if (num3 == num2)
				{
					if (cellValue == 0.0)
					{
						text = text.Substring(num2 + 1);
					}
					else
					{
						text = text.Substring(0, num2);
					}
				}
				else if (cellValue == 0.0)
				{
					text = text.Substring(num3 + 1, num2 - (num3 + 1));
				}
				else
				{
					text = text.Substring(0, num3);
				}
			}
			if (this.emulateCsv && cellValue == 0.0 && text.Contains("#") && !text.Contains("0"))
			{
				text = text.Replace("#", "");
			}
			FormatBase formatBase = (FormatBase)this.formats[text];
			if (formatBase != null)
			{
				return formatBase;
			}
			if (!text.Equals("General", StringComparison.CurrentCultureIgnoreCase) && !"@".Equals(text))
			{
				formatBase = this.CreateFormat(cellValue, formatIndex, text);
				this.formats[text] = formatBase;
				return formatBase;
			}
			if (DataFormatter.IsWholeNumber(cellValue))
			{
				return DataFormatter.generalWholeNumFormat;
			}
			return DataFormatter.generalDecimalNumFormat;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001821C File Offset: 0x0001641C
		public FormatBase CreateFormat(ICell cell)
		{
			int dataFormat = (int)cell.CellStyle.DataFormat;
			string dataFormatString = cell.CellStyle.GetDataFormatString();
			return this.CreateFormat(cell.NumericCellValue, dataFormat, dataFormatString);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00018250 File Offset: 0x00016450
		private FormatBase CreateFormat(double cellValue, int formatIndex, string sFormat)
		{
			string text = DataFormatter.colorPattern.Replace(sFormat, "");
			MatchCollection matchCollection = Regex.Matches(text, DataFormatter.localePatternGroup);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string text2 = match.Value;
				int num = text2.IndexOf('$') + 1;
				int num2 = text2.IndexOf('-');
				string text3 = text2.Substring(num, num2 - num);
				if (text3.IndexOf('$') > -1)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(text3.Substring(0, text3.IndexOf('$')));
					stringBuilder.Append('\\');
					stringBuilder.Append(text3.Substring(text3.IndexOf('$'), text3.Length));
					text3 = stringBuilder.ToString();
				}
				text2 = Regex.Replace(text2, DataFormatter.localePatternGroup, text3);
				text = text.Remove(match.Index, match.Length);
				text = text.Insert(match.Index, text2);
			}
			if (text == null || text.Trim().Length == 0)
			{
				return this.GetDefaultFormat(cellValue);
			}
			if ("General".Equals(text, StringComparison.CurrentCultureIgnoreCase) || "@".Equals(text))
			{
				if (DataFormatter.IsWholeNumber(cellValue))
				{
					return DataFormatter.generalWholeNumFormat;
				}
				return DataFormatter.generalDecimalNumFormat;
			}
			else
			{
				if (DateUtil.IsADateFormat(formatIndex, text) && DateUtil.IsValidExcelDate(cellValue))
				{
					return this.CreateDateFormat(text, cellValue);
				}
				if (text.IndexOf("#/") >= 0 || text.IndexOf("?/") >= 0)
				{
					string[] array = text.Split(";".ToCharArray());
					for (int i = 0; i < array.Length; i++)
					{
						string text4 = array[i].Replace("?", "#");
						text4 = DataFormatter.fractionStripper.Replace(text4, " ");
						text4 = text4.Replace(" +", " ");
						Match match2 = DataFormatter.fractionPattern.Match(text4);
						if (match2.Success)
						{
							string wholePartFormatString = (match2.Groups[1] == null || !match2.Groups[1].Success) ? "" : DataFormatter.defaultFractionWholePartFormat;
							return new FractionFormat(wholePartFormatString, match2.Groups[3].Value);
						}
					}
					return new FractionFormat(DataFormatter.defaultFractionWholePartFormat, DataFormatter.defaultFractionFractionPartFormat);
				}
				if (Regex.IsMatch(text, DataFormatter.numPattern))
				{
					return this.CreateNumberFormat(text, cellValue);
				}
				if (this.emulateCsv)
				{
					return new ConstantStringFormat(this.cleanFormatForNumber(text));
				}
				return null;
			}
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00018508 File Offset: 0x00016708
		private int IndexOfFraction(string format)
		{
			int num = format.IndexOf("#/#");
			int num2 = format.IndexOf("?/?");
			if (num == -1)
			{
				return num2;
			}
			if (num2 != -1)
			{
				return Math.Min(num, num2);
			}
			return num;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00018540 File Offset: 0x00016740
		private int LastIndexOfFraction(string format)
		{
			int num = format.LastIndexOf("#/#");
			int num2 = format.LastIndexOf("?/?");
			if (num == -1)
			{
				return num2;
			}
			if (num2 != -1)
			{
				return Math.Max(num, num2);
			}
			return num;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00018578 File Offset: 0x00016778
		private FormatBase CreateDateFormat(string pformatStr, double cellValue)
		{
			string text = pformatStr.Replace("\\-", "-");
			text = text.Replace("\\,", ",");
			text = text.Replace("\\.", ".");
			text = text.Replace("\\ ", " ");
			text = text.Replace("\\/", "/");
			text = text.Replace(";@", "");
			text = text.Replace("\"/\"", "/");
			text = text.Replace("\"\"", "'");
			text = text.Replace("\\\\T", "'T'");
			bool flag = Regex.IsMatch(text, DataFormatter.amPmPattern);
			if (flag)
			{
				text = Regex.Replace(text, DataFormatter.amPmPattern, "@");
			}
			text = text.Replace("@", "tt");
			MatchCollection matchCollection = Regex.Matches(text, DataFormatter.daysAsText);
			if (matchCollection.Count > 0)
			{
				string replacement = matchCollection[0].Groups[0].Value.ToUpper().Replace("D", "E");
				text = Regex.Replace(text, DataFormatter.daysAsText, replacement);
			}
			StringBuilder stringBuilder = new StringBuilder();
			char[] array = text.ToCharArray();
			bool flag2 = true;
			bool flag3 = false;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < array.Length; i++)
			{
				char c = array[i];
				if (c == '\'')
				{
					stringBuilder.Append(c);
					for (i++; i < array.Length; i++)
					{
						c = array[i];
						stringBuilder.Append(c);
						if (c == '\'')
						{
							break;
						}
					}
				}
				else if (c == '[' && !flag3)
				{
					flag3 = true;
					flag2 = false;
					stringBuilder.Append(c);
				}
				else if (c == ']' && flag3)
				{
					flag3 = false;
					stringBuilder.Append(c);
				}
				else if (flag3)
				{
					if (c == 'h' || c == 'H')
					{
						stringBuilder.Append('H');
					}
					else if (c == 'm' || c == 'M')
					{
						stringBuilder.Append('m');
					}
					else if (c == 's' || c == 'S')
					{
						stringBuilder.Append('s');
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				else if (c == 'h' || c == 'H')
				{
					flag2 = false;
					if (flag)
					{
						stringBuilder.Append('h');
					}
					else
					{
						stringBuilder.Append('H');
					}
				}
				else if (c == 'm' || c == 'M')
				{
					if (flag2)
					{
						stringBuilder.Append('M');
						arrayList.Add(stringBuilder.Length - 1);
					}
					else
					{
						stringBuilder.Append('m');
					}
				}
				else if (c == 's' || c == 'S')
				{
					stringBuilder.Append('s');
					for (int j = 0; j < arrayList.Count; j++)
					{
						int index = (int)arrayList[j];
						if (stringBuilder[index] == 'M')
						{
							stringBuilder[index] = 'm';
						}
					}
					flag2 = true;
					arrayList.Clear();
				}
				else if (char.IsLetter(c))
				{
					flag2 = true;
					arrayList.Clear();
					if (c == 'y' || c == 'Y')
					{
						stringBuilder.Append('y');
					}
					else if (c == 'd' || c == 'D')
					{
						stringBuilder.Append('d');
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			text = stringBuilder.ToString();
			FormatBase result;
			try
			{
				result = new ExcelStyleDateFormatter(text);
			}
			catch (ArgumentException)
			{
				result = this.GetDefaultFormat(cellValue);
			}
			return result;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001891C File Offset: 0x00016B1C
		private string cleanFormatForNumber(string formatStr)
		{
			StringBuilder stringBuilder = new StringBuilder(formatStr);
			if (this.emulateCsv)
			{
				for (int i = 0; i < stringBuilder.Length; i++)
				{
					char c = stringBuilder[i];
					if ((c == '_' || c == '*' || c == '?') && (i <= 0 || stringBuilder[i - 1] != '\\'))
					{
						if (c == '?')
						{
							stringBuilder[i] = ' ';
						}
						else if (i < stringBuilder.Length - 1)
						{
							if (c == '_')
							{
								stringBuilder[i + 1] = ' ';
							}
							else
							{
								stringBuilder.Remove(i + 1, 1);
							}
							stringBuilder.Remove(i, 1);
							i--;
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < stringBuilder.Length; j++)
				{
					char c2 = stringBuilder[j];
					if ((c2 == '_' || c2 == '*') && (j <= 0 || stringBuilder[j - 1] != '\\'))
					{
						if (j < stringBuilder.Length - 1)
						{
							stringBuilder.Remove(j + 1, 1);
						}
						stringBuilder.Remove(j, 1);
						j--;
					}
				}
			}
			for (int k = 0; k < stringBuilder.Length; k++)
			{
				char c3 = stringBuilder[k];
				if (c3 == '\\' || c3 == '"')
				{
					stringBuilder.Remove(k, 1);
					k--;
				}
				else if (c3 == '+' && k > 0 && stringBuilder[k - 1] == 'E')
				{
					stringBuilder.Remove(k, 1);
					k--;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00018A84 File Offset: 0x00016C84
		private FormatBase CreateNumberFormat(string formatStr, double cellValue)
		{
			string pattern = this.cleanFormatForNumber(formatStr);
			FormatBase result;
			try
			{
				result = new DecimalFormat(pattern);
			}
			catch (ArgumentException)
			{
				result = this.GetDefaultFormat(cellValue);
			}
			return result;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00018AC0 File Offset: 0x00016CC0
		private static bool IsWholeNumber(double d)
		{
			return d == Math.Floor(d);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00018ACB File Offset: 0x00016CCB
		public FormatBase GetDefaultFormat(ICell cell)
		{
			return this.GetDefaultFormat(cell.NumericCellValue);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00018AD9 File Offset: 0x00016CD9
		private FormatBase GetDefaultFormat(double cellValue)
		{
			if (this.defaultNumFormat != null)
			{
				return this.defaultNumFormat;
			}
			if (DataFormatter.IsWholeNumber(cellValue))
			{
				return DataFormatter.generalWholeNumFormat;
			}
			return DataFormatter.generalDecimalNumFormat;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00018B00 File Offset: 0x00016D00
		private string GetFormattedDateString(ICell cell)
		{
			FormatBase format = this.GetFormat(cell);
			DateTime dateCellValue = cell.DateCellValue;
			if (format != null)
			{
				return format.Format(dateCellValue, this.currentCulture);
			}
			return dateCellValue.ToString();
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00018B40 File Offset: 0x00016D40
		private string GetFormattedNumberString(ICell cell)
		{
			FormatBase format = this.GetFormat(cell);
			double numericCellValue = cell.NumericCellValue;
			if (format == null)
			{
				return numericCellValue.ToString(this.currentCulture);
			}
			return format.Format(numericCellValue, this.currentCulture);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00018B7F File Offset: 0x00016D7F
		public string FormatRawCellContents(double value, int formatIndex, string formatString)
		{
			return this.FormatRawCellContents(value, formatIndex, formatString, false);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00018B8B File Offset: 0x00016D8B
		private string PerformDateFormatting(DateTime d, FormatBase dateFormat)
		{
			if (dateFormat != null)
			{
				return dateFormat.Format(d, this.currentCulture);
			}
			return d.ToString();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00018BB0 File Offset: 0x00016DB0
		public string FormatRawCellContents(double value, int formatIndex, string formatString, bool use1904Windowing)
		{
			if (DateUtil.IsADateFormat(formatIndex, formatString))
			{
				if (DateUtil.IsValidExcelDate(value))
				{
					FormatBase format = this.GetFormat(value, formatIndex, formatString);
					if (format is ExcelStyleDateFormatter)
					{
						((ExcelStyleDateFormatter)format).SetDateToBeFormatted(value);
					}
					DateTime javaDate = DateUtil.GetJavaDate(value, use1904Windowing);
					return this.PerformDateFormatting(javaDate, format);
				}
				if (this.emulateCsv)
				{
					return DataFormatter.invalidDateTimeString;
				}
			}
			FormatBase format2 = this.GetFormat(value, formatIndex, formatString);
			if (format2 == null)
			{
				return value.ToString(this.currentCulture);
			}
			string text = NumberToTextConverter.ToText(value);
			string text2;
			if (text.IndexOf('E') > -1)
			{
				text2 = format2.Format(value);
			}
			else
			{
				text2 = format2.Format(text);
			}
			if (text2.Contains("E") && !text2.Contains("E-"))
			{
				text2 = text2.Replace("E", "E+");
			}
			return text2;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00018C7F File Offset: 0x00016E7F
		public string FormatCellValue(ICell cell)
		{
			return this.FormatCellValue(cell, null);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00018C8C File Offset: 0x00016E8C
		public string FormatCellValue(ICell cell, IFormulaEvaluator evaluator)
		{
			if (cell == null)
			{
				return "";
			}
			CellType cellType = cell.CellType;
			if (evaluator != null && cellType == CellType.Formula)
			{
				if (evaluator == null)
				{
					return cell.CellFormula;
				}
				cellType = evaluator.EvaluateFormulaCell(cell);
			}
			switch (cellType)
			{
			case CellType.Numeric:
				if (DateUtil.IsCellDateFormatted(cell))
				{
					return this.GetFormattedDateString(cell);
				}
				return this.GetFormattedNumberString(cell);
			case CellType.String:
				return cell.RichStringCellValue.String;
			case CellType.Formula:
				return cell.CellFormula;
			case CellType.Blank:
				return "";
			case CellType.Boolean:
				return cell.BooleanCellValue.ToString().ToUpper();
			case CellType.Error:
				return FormulaError.ForInt(cell.ErrorCellValue).String;
			default:
				throw new Exception("Unexpected celltype (" + cellType + ")");
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00018D54 File Offset: 0x00016F54
		public void SetDefaultNumberFormat(FormatBase format)
		{
			foreach (object obj in this.formats.Keys)
			{
				string key = (string)obj;
				if (this.formats[key] == DataFormatter.generalDecimalNumFormat || this.formats[key] == DataFormatter.generalWholeNumFormat)
				{
					this.formats[key] = format;
				}
			}
			this.defaultNumFormat = format;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00018DC2 File Offset: 0x00016FC2
		public void AddFormat(string excelformatStr, FormatBase format)
		{
			this.formats[excelformatStr] = format;
		}

		// Token: 0x04000495 RID: 1173
		private static string defaultFractionWholePartFormat = "#";

		// Token: 0x04000496 RID: 1174
		private static string defaultFractionFractionPartFormat = "#/##";

		// Token: 0x04000497 RID: 1175
		private static string numPattern = "[0#]+";

		// Token: 0x04000498 RID: 1176
		private static string daysAsText = "([d]{3,})";

		// Token: 0x04000499 RID: 1177
		private static string amPmPattern = "((A|P)[M/P]*)";

		// Token: 0x0400049A RID: 1178
		private static string localePatternGroup = "(\\[\\$[^-\\]]*-[0-9A-Z]+\\])";

		// Token: 0x0400049B RID: 1179
		private static Regex colorPattern = new Regex("(\\[BLACK\\])|(\\[BLUE\\])|(\\[CYAN\\])|(\\[GREEN\\])|(\\[MAGENTA\\])|(\\[RED\\])|(\\[WHITE\\])|(\\[YELLOW\\])|(\\[COLOR\\s*\\d\\])|(\\[COLOR\\s*[0-5]\\d\\])", RegexOptions.IgnoreCase);

		// Token: 0x0400049C RID: 1180
		private static Regex fractionPattern = new Regex("(?:([#\\d]+)\\s+)?(#+)\\s*\\/\\s*([#\\d]+)");

		// Token: 0x0400049D RID: 1181
		private static Regex fractionStripper = new Regex("(\"[^\"]*\")|([^ \\?#\\d\\/]+)");

		// Token: 0x0400049E RID: 1182
		private static string invalidDateTimeString;

		// Token: 0x0400049F RID: 1183
		private static DecimalFormat generalWholeNumFormat = new DecimalFormat("0");

		// Token: 0x040004A0 RID: 1184
		private static DecimalFormat generalDecimalNumFormat = new DecimalFormat("#.##########");

		// Token: 0x040004A1 RID: 1185
		private FormatBase defaultNumFormat;

		// Token: 0x040004A2 RID: 1186
		private CultureInfo currentCulture;

		// Token: 0x040004A3 RID: 1187
		private Hashtable formats;

		// Token: 0x040004A4 RID: 1188
		private bool emulateCsv;

		// Token: 0x040004A5 RID: 1189
		private static readonly Regex RegexDoubleBackslashAny = new Regex("\\\\.");

		// Token: 0x040004A6 RID: 1190
		private static readonly Regex RegexContinueWs = new Regex("\\s");

		// Token: 0x040004A7 RID: 1191
		private static readonly Regex RegexAnyInDoubleQuote = new Regex("\"[^\"]*\"");
	}
}
