using System;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000212 RID: 530
	public class SheetNameFormatter
	{
		// Token: 0x06001310 RID: 4880 RVA: 0x000316B7 File Offset: 0x0002F8B7
		private SheetNameFormatter()
		{
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x000316C0 File Offset: 0x0002F8C0
		public static string Format(string rawSheetName)
		{
			StringBuilder stringBuilder = new StringBuilder(rawSheetName.Length + 2);
			SheetNameFormatter.AppendFormat(stringBuilder, rawSheetName);
			return stringBuilder.ToString();
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x000316E8 File Offset: 0x0002F8E8
		public static void AppendFormat(StringBuilder out1, string rawSheetName)
		{
			bool flag = SheetNameFormatter.NeedsDelimiting(rawSheetName);
			if (flag)
			{
				out1.Append(SheetNameFormatter.DELIMITER);
				SheetNameFormatter.AppendAndEscape(out1, rawSheetName);
				out1.Append(SheetNameFormatter.DELIMITER);
				return;
			}
			out1.Append(rawSheetName);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00031728 File Offset: 0x0002F928
		public static void AppendFormat(StringBuilder out1, string workbookName, string rawSheetName)
		{
			bool flag = SheetNameFormatter.NeedsDelimiting(workbookName) || SheetNameFormatter.NeedsDelimiting(rawSheetName);
			if (flag)
			{
				out1.Append(SheetNameFormatter.DELIMITER);
				out1.Append('[');
				SheetNameFormatter.AppendAndEscape(out1, workbookName.Replace('[', '(').Replace(']', ')'));
				out1.Append(']');
				SheetNameFormatter.AppendAndEscape(out1, rawSheetName);
				out1.Append(SheetNameFormatter.DELIMITER);
				return;
			}
			out1.Append('[');
			out1.Append(workbookName);
			out1.Append(']');
			out1.Append(rawSheetName);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x000317B8 File Offset: 0x0002F9B8
		private static void AppendAndEscape(StringBuilder sb, string rawSheetName)
		{
			int length = rawSheetName.Length;
			for (int i = 0; i < length; i++)
			{
				char c = rawSheetName[i];
				if (c == SheetNameFormatter.DELIMITER)
				{
					sb.Append(SheetNameFormatter.DELIMITER);
				}
				sb.Append(c);
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x000317FC File Offset: 0x0002F9FC
		private static bool NeedsDelimiting(string rawSheetName)
		{
			int length = rawSheetName.Length;
			if (length < 1)
			{
				throw new Exception("Zero Length string is an invalid sheet name");
			}
			if (char.IsDigit(rawSheetName[0]))
			{
				return true;
			}
			for (int i = 0; i < length; i++)
			{
				char ch = rawSheetName[i];
				if (SheetNameFormatter.IsSpecialChar(ch))
				{
					return true;
				}
			}
			return (char.IsLetter(rawSheetName[0]) && char.IsDigit(rawSheetName[length - 1]) && SheetNameFormatter.NameLooksLikePlainCellReference(rawSheetName)) || SheetNameFormatter.NameLooksLikeBooleanLiteral(rawSheetName);
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00031880 File Offset: 0x0002FA80
		private static bool NameLooksLikeBooleanLiteral(string rawSheetName)
		{
			char c = rawSheetName[0];
			if (c <= 'T')
			{
				if (c == 'F')
				{
					goto IL_30;
				}
				if (c != 'T')
				{
					return false;
				}
			}
			else
			{
				if (c == 'f')
				{
					goto IL_30;
				}
				if (c != 't')
				{
					return false;
				}
			}
			return "TRUE".Equals(rawSheetName, StringComparison.InvariantCultureIgnoreCase);
			IL_30:
			return "FALSE".Equals(rawSheetName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000318CC File Offset: 0x0002FACC
		private static bool IsSpecialChar(char ch)
		{
			if (char.IsLetterOrDigit(ch))
			{
				return false;
			}
			switch (ch)
			{
			case '\t':
			case '\n':
			case '\r':
				throw new Exception("Illegal Char (0x" + StringUtil.ToHexString(ch) + ") found in sheet name");
			case '\v':
			case '\f':
				break;
			default:
				if (ch == '.' || ch == '_')
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0003192A File Offset: 0x0002FB2A
		public static bool CellReferenceIsWithinRange(string lettersPrefix, string numbersSuffix)
		{
			return CellReference.CellReferenceIsWithinRange(lettersPrefix, numbersSuffix, SpreadsheetVersion.EXCEL97);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00031938 File Offset: 0x0002FB38
		public static bool NameLooksLikePlainCellReference(string rawSheetName)
		{
			Regex regex = new Regex(SheetNameFormatter.CELL_REF_PATTERN);
			if (!regex.IsMatch(rawSheetName))
			{
				return false;
			}
			Match match = regex.Matches(rawSheetName)[0];
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			return SheetNameFormatter.CellReferenceIsWithinRange(value, value2);
		}

		// Token: 0x04000871 RID: 2161
		private static string BIFF8_LAST_COLUMN = "IV";

		// Token: 0x04000872 RID: 2162
		private static int BIFF8_LAST_COLUMN_TEXT_LEN = SheetNameFormatter.BIFF8_LAST_COLUMN.Length;

		// Token: 0x04000873 RID: 2163
		private static string BIFF8_LAST_ROW = 65536.ToString();

		// Token: 0x04000874 RID: 2164
		private static int BIFF8_LAST_ROW_TEXT_LEN = SheetNameFormatter.BIFF8_LAST_ROW.Length;

		// Token: 0x04000875 RID: 2165
		private static char DELIMITER = '\'';

		// Token: 0x04000876 RID: 2166
		private static string CELL_REF_PATTERN = "^([A-Za-z]+)([0-9]+)$";
	}
}
