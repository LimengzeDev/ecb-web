using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003B8 RID: 952
	public class DataFormatter
	{
		// Token: 0x0600229F RID: 8863 RVA: 0x0006570C File Offset: 0x0006390C
		public DataFormatter()
		{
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

		// Token: 0x060022A0 RID: 8864 RVA: 0x0006579C File Offset: 0x0006399C
		private FormatBase GetFormat(Cell cell)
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

		// Token: 0x060022A1 RID: 8865 RVA: 0x000657EC File Offset: 0x000639EC
		private FormatBase GetFormat(double cellValue, int formatIndex, string formatStr)
		{
			FormatBase formatBase = (FormatBase)this.formats[formatStr];
			if (formatBase != null)
			{
				return formatBase;
			}
			if (!formatStr.Equals("General"))
			{
				formatBase = this.CreateFormat(cellValue, formatIndex, formatStr);
				this.formats[formatStr] = formatBase;
				return formatBase;
			}
			if (DataFormatter.IsWholeNumber(cellValue))
			{
				return DataFormatter.generalWholeNumFormat;
			}
			return DataFormatter.generalDecimalNumFormat;
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x0006584C File Offset: 0x00063A4C
		public FormatBase CreateFormat(Cell cell)
		{
			int dataFormat = (int)cell.CellStyle.DataFormat;
			string dataFormatString = cell.CellStyle.GetDataFormatString();
			return this.CreateFormat(cell.NumericCellValue, dataFormat, dataFormatString);
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x00065880 File Offset: 0x00063A80
		private FormatBase CreateFormat(double cellValue, int formatIndex, string sFormat)
		{
			string text = Regex.Replace(sFormat, "\\[[a-zA-Z]*\\]", "");
			MatchCollection matchCollection = Regex.Matches(text, DataFormatter.specialPatternGroup);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string text2 = match.Value;
				int num = text2.IndexOf('$') + 1;
				int num2 = text2.IndexOf('-');
				string text3 = text2.Substring(num, num2 - num + 1);
				if (text3.IndexOf('$') > -1)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(text3.Substring(0, text3.IndexOf('$')));
					stringBuilder.Append('\\');
					stringBuilder.Append(text3.Substring(text3.IndexOf('$'), text3.Length));
					text3 = stringBuilder.ToString();
				}
				text2 = Regex.Replace(text2, DataFormatter.specialPatternGroup, text3);
				text = text.Remove(match.Index, match.Length);
				text = text.Insert(match.Index, text2);
			}
			if (text == null || text.Trim().Length == 0)
			{
				return this.GetDefaultFormat(cellValue);
			}
			if (DateUtil.IsADateFormat(formatIndex, text) && DateUtil.IsValidExcelDate(cellValue))
			{
				return this.CreateDateFormat(text, cellValue);
			}
			if (Regex.IsMatch(text, DataFormatter.numPattern))
			{
				return this.CreateNumberFormat(text, cellValue);
			}
			return null;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000659FC File Offset: 0x00063BFC
		private FormatBase CreateDateFormat(string pformatStr, double cellValue)
		{
			string text = pformatStr.Replace("\\\\-", "-");
			text = text.Replace("\\\\,", ",");
			text = text.Replace("\\\\ ", " ");
			text = text.Replace(";@", "");
			bool flag = Regex.IsMatch(text, DataFormatter.amPmPattern);
			if (flag)
			{
				text = Regex.Replace(text, DataFormatter.amPmPattern, "@");
			}
			text = text.Replace("@", "a");
			MatchCollection matchCollection = Regex.Matches(text, DataFormatter.daysAsText);
			if (matchCollection.Count > 0)
			{
				string replacement = matchCollection[0].Groups[0].Value.ToUpper().Replace("D", "E");
				text = Regex.Replace(text, DataFormatter.daysAsText, replacement);
			}
			StringBuilder stringBuilder = new StringBuilder();
			char[] array = text.ToCharArray();
			bool flag2 = true;
			ArrayList arrayList = new ArrayList();
			foreach (char c in array)
			{
				if (c == 'h' || c == 'H')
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
				else if (c == 'm')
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
				result = new SimpleDateFormat(text);
			}
			catch (ArgumentException)
			{
				result = this.GetDefaultFormat(cellValue);
			}
			return result;
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x00065C60 File Offset: 0x00063E60
		private FormatBase CreateNumberFormat(string formatStr, double cellValue)
		{
			StringBuilder stringBuilder = new StringBuilder(formatStr);
			for (int i = 0; i < stringBuilder.Length; i++)
			{
				char c = stringBuilder[i];
				if (c == '(')
				{
					int num = stringBuilder.ToString().IndexOf(")", i);
					if (num > -1 && stringBuilder[num - 1] == '_')
					{
						stringBuilder.Remove(num, 1);
						stringBuilder.Remove(num - 1, 1);
						stringBuilder.Remove(i, 1);
						i--;
					}
				}
				else if (c == ')' && i > 0 && stringBuilder[i - 1] == '_')
				{
					stringBuilder.Remove(i, 1);
					stringBuilder.Remove(i - 1, 1);
					i--;
				}
				else if (c == '\\' || c == '"')
				{
					stringBuilder.Remove(i, 1);
					i--;
				}
				else if (c == '+' && i > 0 && stringBuilder[i - 1] == 'E')
				{
					stringBuilder.Remove(i, 1);
					i--;
				}
			}
			FormatBase result;
			try
			{
				result = new DecimalFormat(stringBuilder.ToString());
			}
			catch (ArgumentException)
			{
				result = this.GetDefaultFormat(cellValue);
			}
			return result;
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x00065D80 File Offset: 0x00063F80
		private static bool IsWholeNumber(double d)
		{
			return d == Math.Floor(d);
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x00065D8B File Offset: 0x00063F8B
		public FormatBase GetDefaultFormat(Cell cell)
		{
			return this.GetDefaultFormat(cell.NumericCellValue);
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x00065D99 File Offset: 0x00063F99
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

		// Token: 0x060022A9 RID: 8873 RVA: 0x00065DC0 File Offset: 0x00063FC0
		private string GetFormattedDateString(Cell cell)
		{
			FormatBase format = this.GetFormat(cell);
			DateTime dateCellValue = cell.DateCellValue;
			if (format != null)
			{
				return format.Format(dateCellValue);
			}
			return dateCellValue.ToString();
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00065DFC File Offset: 0x00063FFC
		private string GetFormattedNumberString(Cell cell)
		{
			FormatBase format = this.GetFormat(cell);
			double numericCellValue = cell.NumericCellValue;
			if (format == null)
			{
				return numericCellValue.ToString();
			}
			return format.Format(numericCellValue);
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x00065E30 File Offset: 0x00064030
		public string FormatRawCellContents(double value, int formatIndex, string formatString)
		{
			if (DateUtil.IsADateFormat(formatIndex, formatString) && DateUtil.IsValidExcelDate(value))
			{
				FormatBase format = this.GetFormat(value, formatIndex, formatString);
				DateTime javaDate = DateUtil.GetJavaDate(value);
				if (format == null)
				{
					return javaDate.ToString();
				}
				return format.Format(javaDate);
			}
			else
			{
				FormatBase format2 = this.GetFormat(value, formatIndex, formatString);
				if (format2 == null)
				{
					return value.ToString();
				}
				return format2.Format(value);
			}
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x00065E9E File Offset: 0x0006409E
		public string FormatCellValue(Cell cell)
		{
			return this.FormatCellValue(cell, null);
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x00065EA8 File Offset: 0x000640A8
		public string FormatCellValue(Cell cell, FormulaEvaluator evaluator)
		{
			if (cell == null)
			{
				return "";
			}
			CellType cellType = cell.CellType;
			if (evaluator != null && cellType == CellType.FORMULA)
			{
				try
				{
					cellType = evaluator.EvaluateFormulaCell(cell);
				}
				catch (Exception innerException)
				{
					throw new Exception("Did you forGet to set the current row on the HSSFFormulaEvaluator?", innerException);
				}
			}
			switch (cellType)
			{
			case CellType.NUMERIC:
				if (DateUtil.IsCellDateFormatted(cell))
				{
					return this.GetFormattedDateString(cell);
				}
				return this.GetFormattedNumberString(cell);
			case CellType.STRING:
				return cell.RichStringCellValue.String;
			case CellType.FORMULA:
				return cell.CellFormula;
			case CellType.BLANK:
				return "";
			case CellType.BOOLEAN:
				return cell.BooleanCellValue.ToString().ToUpper();
			default:
				throw new Exception("Unexpected celltype (" + cellType + ")");
			}
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00065F70 File Offset: 0x00064170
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

		// Token: 0x060022AF RID: 8879 RVA: 0x00065FDE File Offset: 0x000641DE
		public void AddFormat(string excelformatStr, FormatBase format)
		{
			this.formats[excelformatStr] = format;
		}

		// Token: 0x04001051 RID: 4177
		private static string numPattern = "[0#]+";

		// Token: 0x04001052 RID: 4178
		private static string daysAsText = "([d]{3,})";

		// Token: 0x04001053 RID: 4179
		private static string amPmPattern = "((A|P)[M/P]*)";

		// Token: 0x04001054 RID: 4180
		private static string specialPatternGroup = "(\\[\\$[^-\\]]*-[0-9A-Z]+\\])";

		// Token: 0x04001055 RID: 4181
		private static DecimalFormat generalWholeNumFormat = new DecimalFormat("0");

		// Token: 0x04001056 RID: 4182
		private static DecimalFormat generalDecimalNumFormat = new DecimalFormat("#.##########");

		// Token: 0x04001057 RID: 4183
		private FormatBase defaultNumFormat;

		// Token: 0x04001058 RID: 4184
		private Hashtable formats;
	}
}
