using System;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.HSSF.Record.Formula;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x02000004 RID: 4
	public class CellReference
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000020D0 File Offset: 0x000002D0
		public CellReference(string cellRef)
		{
			string[] array = CellReference.SeparateRefParts(cellRef);
			this._sheetName = array[0];
			string text = array[1];
			if (text.Length < 1)
			{
				throw new ArgumentException("Invalid Formula cell reference: '" + cellRef + "'");
			}
			this._isColAbs = (text[0] == '$');
			if (this._isColAbs)
			{
				text = text.Substring(1);
			}
			this._colIndex = CellReference.ConvertColStringToIndex(text);
			string text2 = array[2];
			if (text2.Length < 1)
			{
				throw new ArgumentException("Invalid Formula cell reference: '" + cellRef + "'");
			}
			this._isRowAbs = (text2[0] == '$');
			if (this._isRowAbs)
			{
				text2 = text2.Substring(1);
			}
			this._rowIndex = int.Parse(text2) - 1;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002195 File Offset: 0x00000395
		public CellReference(int pRow, int pCol) : this(pRow, pCol, false, false)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021A1 File Offset: 0x000003A1
		public CellReference(int pRow, short pCol) : this(pRow, (int)pCol & 65535, false, false)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021B3 File Offset: 0x000003B3
		public CellReference(int pRow, int pCol, bool pAbsRow, bool pAbsCol) : this(null, pRow, pCol, pAbsRow, pAbsCol)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021C4 File Offset: 0x000003C4
		public CellReference(string pSheetName, int pRow, int pCol, bool pAbsRow, bool pAbsCol)
		{
			if (pRow < -1)
			{
				throw new ArgumentException("row index may not be negative");
			}
			if (pCol < -1)
			{
				throw new ArgumentException("column index may not be negative");
			}
			this._sheetName = pSheetName;
			this._rowIndex = pRow;
			this._colIndex = pCol;
			this._isRowAbs = pAbsRow;
			this._isColAbs = pAbsCol;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000221A File Offset: 0x0000041A
		public int Row
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002222 File Offset: 0x00000422
		public short Col
		{
			get
			{
				return (short)this._colIndex;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000222B File Offset: 0x0000042B
		public bool IsRowAbsolute
		{
			get
			{
				return this._isRowAbs;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002233 File Offset: 0x00000433
		public bool IsColAbsolute
		{
			get
			{
				return this._isColAbs;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000223B File Offset: 0x0000043B
		public string SheetName
		{
			get
			{
				return this._sheetName;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002244 File Offset: 0x00000444
		public static int ConvertColStringToIndex(string ref1)
		{
			int num = 0;
			int num2 = 0;
			int i = ref1.Length - 1;
			while (i >= 0)
			{
				char c = ref1[i];
				if (c == '$')
				{
					if (i != 0)
					{
						throw new ArgumentException("Bad col ref format '" + ref1 + "'");
					}
					break;
				}
				else
				{
					int num3 = (int)Math.Pow(26.0, (double)num);
					num2 += (Character.GetNumericValue(c) - 9) * num3;
					num++;
					i--;
				}
			}
			return num2 - 1;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000022B7 File Offset: 0x000004B7
		public static bool IsPartAbsolute(string part)
		{
			return part[0] == '$';
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022C4 File Offset: 0x000004C4
		public static NameType ClassifyCellReference(string str, SpreadsheetVersion ssVersion)
		{
			int length = str.Length;
			if (length < 1)
			{
				throw new ArgumentException("Empty string not allowed");
			}
			char c = str[0];
			char c2 = c;
			if (c2 != '$' && c2 != '.' && c2 != '_' && !char.IsLetter(c) && !char.IsDigit(c))
			{
				throw new ArgumentException("Invalid first char (" + c + ") of cell reference or named range.  Letter expected");
			}
			if (!char.IsDigit(str[length - 1]))
			{
				return CellReference.ValidateNamedRangeName(str, ssVersion);
			}
			Regex regex = new Regex(CellReference.CELL_REF_PATTERN);
			if (!regex.IsMatch(str))
			{
				return CellReference.ValidateNamedRangeName(str, ssVersion);
			}
			MatchCollection matchCollection = regex.Matches(str);
			string value = matchCollection[0].Groups[1].Value;
			string value2 = matchCollection[0].Groups[2].Value;
			if (CellReference.CellReferenceIsWithinRange(value, value2, ssVersion))
			{
				return NameType.CELL;
			}
			if (str.IndexOf('$') >= 0)
			{
				return NameType.BAD_CELL_OR_NAMED_RANGE;
			}
			return NameType.NAMED_RANGE;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000023BC File Offset: 0x000005BC
		private static NameType ValidateNamedRangeName(string str, SpreadsheetVersion ssVersion)
		{
			Regex regex = new Regex(CellReference.COLUMN_REF_PATTERN);
			if (regex.IsMatch(str))
			{
				Group group = regex.Matches(str)[0].Groups[1];
				if (CellReference.IsColumnWithnRange(group.Value, ssVersion))
				{
					return NameType.COLUMN;
				}
			}
			Regex regex2 = new Regex(CellReference.ROW_REF_PATTERN);
			if (regex2.IsMatch(str))
			{
				Group group2 = regex2.Matches(str)[0].Groups[1];
				if (CellReference.IsRowWithnRange(group2.Value, ssVersion))
				{
					return NameType.ROW;
				}
			}
			if (!Regex.IsMatch(str, CellReference.NAMED_RANGE_NAME_PATTERN))
			{
				return NameType.BAD_CELL_OR_NAMED_RANGE;
			}
			return NameType.NAMED_RANGE;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002454 File Offset: 0x00000654
		public static string ConvertNumToColString(int col)
		{
			int num = col + 1;
			string text = "";
			int i = num;
			while (i > 0)
			{
				int num2 = i % 26;
				if (num2 == 0)
				{
					num2 = 26;
				}
				i = (i - num2) / 26;
				char c = (char)(num2 + 64);
				text = c + text;
			}
			return text;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000249C File Offset: 0x0000069C
		private static string[] SeparateRefParts(string reference)
		{
			int num = reference.LastIndexOf('!');
			string text = CellReference.ParseSheetName(reference, num);
			int num2 = num + 1;
			int length = reference.Length;
			int i = num2;
			if (reference[i] == '$')
			{
				i++;
			}
			while (i < length)
			{
				char c = reference[i];
				if (char.IsDigit(c) || c == '$')
				{
					break;
				}
				i++;
			}
			return new string[]
			{
				text,
				reference.Substring(num2, i - num2),
				reference.Substring(i)
			};
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000252C File Offset: 0x0000072C
		private static string ParseSheetName(string reference, int indexOfSheetNameDelimiter)
		{
			if (indexOfSheetNameDelimiter < 0)
			{
				return null;
			}
			if (reference[0] != '\'')
			{
				return reference.Substring(0, indexOfSheetNameDelimiter);
			}
			int num = indexOfSheetNameDelimiter - 1;
			if (reference[num] != '\'')
			{
				throw new Exception("Mismatched quotes: (" + reference + ")");
			}
			StringBuilder stringBuilder = new StringBuilder(indexOfSheetNameDelimiter);
			for (int i = 1; i < num; i++)
			{
				char c = reference[i];
				if (c != '\'')
				{
					stringBuilder.Append(c);
				}
				else
				{
					if (i >= num || reference[i + 1] != '\'')
					{
						throw new Exception("Bad sheet name quote escaping: (" + reference + ")");
					}
					i++;
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000025E8 File Offset: 0x000007E8
		public string FormatAsString()
		{
			StringBuilder stringBuilder = new StringBuilder(32);
			if (this._sheetName != null)
			{
				SheetNameFormatter.AppendFormat(stringBuilder, this._sheetName);
				stringBuilder.Append('!');
			}
			this.AppendCellReference(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002628 File Offset: 0x00000828
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002678 File Offset: 0x00000878
		public string[] CellRefParts
		{
			get
			{
				return new string[]
				{
					this._sheetName,
					(this._rowIndex + 1).ToString(),
					CellReference.ConvertNumToColString(this._colIndex)
				};
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026B8 File Offset: 0x000008B8
		public void AppendCellReference(StringBuilder sb)
		{
			if (this._isColAbs)
			{
				sb.Append('$');
			}
			sb.Append(CellReference.ConvertNumToColString(this._colIndex));
			if (this._isRowAbs)
			{
				sb.Append('$');
			}
			sb.Append(this._rowIndex + 1);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002708 File Offset: 0x00000908
		public static bool CellReferenceIsWithinRange(string colStr, string rowStr, SpreadsheetVersion ssVersion)
		{
			return CellReference.IsColumnWithnRange(colStr, ssVersion) && CellReference.IsRowWithnRange(rowStr, ssVersion);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000271C File Offset: 0x0000091C
		public static bool IsRowWithnRange(string rowStr, SpreadsheetVersion ssVersion)
		{
			int num = int.Parse(rowStr);
			if (num < 0)
			{
				throw new InvalidOperationException("Invalid rowStr '" + rowStr + "'.");
			}
			return num != 0 && num <= ssVersion.MaxRows;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000275C File Offset: 0x0000095C
		public static bool IsColumnWithnRange(string colStr, SpreadsheetVersion ssVersion)
		{
			string lastColumnName = ssVersion.LastColumnName;
			int length = lastColumnName.Length;
			int length2 = colStr.Length;
			return length2 <= length && (length2 != length || colStr.ToUpper().CompareTo(lastColumnName) <= 0);
		}

		// Token: 0x04000007 RID: 7
		private const char ABSOLUTE_REFERENCE_MARKER = '$';

		// Token: 0x04000008 RID: 8
		private const char SHEET_NAME_DELIMITER = '!';

		// Token: 0x04000009 RID: 9
		private const char SPECIAL_NAME_DELIMITER = '\'';

		// Token: 0x0400000A RID: 10
		private static string CELL_REF_PATTERN = "^\\$?([A-Za-z]+)\\$?([0-9]+)";

		// Token: 0x0400000B RID: 11
		private static string COLUMN_REF_PATTERN = "^\\$?([A-Za-z]+)$";

		// Token: 0x0400000C RID: 12
		private static string ROW_REF_PATTERN = "^\\\\$?([0-9]+)$";

		// Token: 0x0400000D RID: 13
		private static string NAMED_RANGE_NAME_PATTERN = "^[_A-Za-z][_.A-Za-z0-9]*$";

		// Token: 0x0400000E RID: 14
		private int _rowIndex;

		// Token: 0x0400000F RID: 15
		private int _colIndex;

		// Token: 0x04000010 RID: 16
		private string _sheetName;

		// Token: 0x04000011 RID: 17
		private bool _isRowAbs;

		// Token: 0x04000012 RID: 18
		private bool _isColAbs;
	}
}
