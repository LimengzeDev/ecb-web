using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x02000510 RID: 1296
	public class SheetNameFormatter
	{
		// Token: 0x06002C8E RID: 11406 RVA: 0x0008E4D9 File Offset: 0x0008C6D9
		private SheetNameFormatter()
		{
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x0008E4E4 File Offset: 0x0008C6E4
		public static string Format(string rawSheetName)
		{
			StringBuilder stringBuilder = new StringBuilder(rawSheetName.Length + 2);
			SheetNameFormatter.AppendFormat(stringBuilder, rawSheetName);
			return stringBuilder.ToString();
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x0008E50C File Offset: 0x0008C70C
		public static void AppendFormat(StringBuilder out1, string rawSheetName)
		{
			bool flag = SheetNameFormatter.NeedsDelimiting(rawSheetName);
			if (flag)
			{
				out1.Append('\'');
				SheetNameFormatter.AppendAndEscape(out1, rawSheetName);
				out1.Append('\'');
				return;
			}
			out1.Append(rawSheetName);
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x0008E548 File Offset: 0x0008C748
		public static void AppendFormat(StringBuilder out1, string workbookName, string rawSheetName)
		{
			bool flag = SheetNameFormatter.NeedsDelimiting(workbookName) || SheetNameFormatter.NeedsDelimiting(rawSheetName);
			if (flag)
			{
				out1.Append('\'');
				out1.Append('[');
				SheetNameFormatter.AppendAndEscape(out1, workbookName.Replace('[', '(').Replace(']', ')'));
				out1.Append(']');
				SheetNameFormatter.AppendAndEscape(out1, rawSheetName);
				out1.Append('\'');
				return;
			}
			out1.Append('[');
			out1.Append(workbookName);
			out1.Append(']');
			out1.Append(rawSheetName);
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x0008E5D4 File Offset: 0x0008C7D4
		private static void AppendAndEscape(StringBuilder sb, string rawSheetName)
		{
			int length = rawSheetName.Length;
			for (int i = 0; i < length; i++)
			{
				char c = rawSheetName[i];
				if (c == '\'')
				{
					sb.Append('\'');
				}
				sb.Append(c);
			}
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x0008E614 File Offset: 0x0008C814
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

		// Token: 0x06002C94 RID: 11412 RVA: 0x0008E698 File Offset: 0x0008C898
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
			return "TRUE".Equals(rawSheetName, StringComparison.OrdinalIgnoreCase);
			IL_30:
			return "FALSE".Equals(rawSheetName, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x0008E6E4 File Offset: 0x0008C8E4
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

		// Token: 0x06002C96 RID: 11414 RVA: 0x0008E742 File Offset: 0x0008C942
		public static bool CellReferenceIsWithinRange(string lettersPrefix, string numbersSuffix)
		{
			return CellReference.CellReferenceIsWithinRange(lettersPrefix, numbersSuffix, SpreadsheetVersion.EXCEL97);
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x0008E750 File Offset: 0x0008C950
		public static bool NameLooksLikePlainCellReference(string rawSheetName)
		{
			Regex regex = new Regex("^([A-Za-z]+)([0-9]+)$");
			if (!regex.IsMatch(rawSheetName))
			{
				return false;
			}
			Match match = regex.Matches(rawSheetName)[0];
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			return SheetNameFormatter.CellReferenceIsWithinRange(value, value2);
		}

		// Token: 0x040014CC RID: 5324
		private const string BIFF8_LAST_COLUMN = "IV";

		// Token: 0x040014CD RID: 5325
		private const int BIFF8_LAST_COLUMN_TEXT_LEN = 2;

		// Token: 0x040014CE RID: 5326
		private const char DELIMITER = '\'';

		// Token: 0x040014CF RID: 5327
		private const string CELL_REF_PATTERN = "^([A-Za-z]+)([0-9]+)$";

		// Token: 0x040014D0 RID: 5328
		private static readonly string BIFF8_LAST_ROW = 65536.ToString(CultureInfo.InvariantCulture);

		// Token: 0x040014D1 RID: 5329
		private static readonly int BIFF8_LAST_ROW_TEXT_LEN = SheetNameFormatter.BIFF8_LAST_ROW.Length;
	}
}
