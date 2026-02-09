using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x02000554 RID: 1364
	public class CellReference
	{
		// Token: 0x06002DC6 RID: 11718 RVA: 0x00091C10 File Offset: 0x0008FE10
		public CellReference(string cellRef)
		{
			if (cellRef.EndsWith("#REF!", StringComparison.CurrentCulture))
			{
				throw new ArgumentException("Cell reference invalid: " + cellRef);
			}
			string[] array = CellReference.SeparateRefParts(cellRef);
			this._sheetName = array[0];
			string text = array[1];
			this._isColAbs = (text.Length > 0 && text[0] == '$');
			if (this._isColAbs)
			{
				text = text.Substring(1);
			}
			if (text.Length == 0)
			{
				this._colIndex = -1;
			}
			else
			{
				this._colIndex = CellReference.ConvertColStringToIndex(text);
			}
			string text2 = array[2];
			this._isRowAbs = (text2.Length > 0 && text2[0] == '$');
			if (this._isRowAbs)
			{
				text2 = text2.Substring(1);
			}
			if (text2.Length == 0)
			{
				this._rowIndex = -1;
				return;
			}
			this._rowIndex = int.Parse(text2, CultureInfo.InvariantCulture) - 1;
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x00091CF4 File Offset: 0x0008FEF4
		public CellReference(ICell cell) : this(cell.RowIndex, cell.ColumnIndex, false, false)
		{
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x00091D0A File Offset: 0x0008FF0A
		public CellReference(int pRow, int pCol) : this(pRow, pCol, false, false)
		{
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x00091D16 File Offset: 0x0008FF16
		public CellReference(int pRow, short pCol) : this(pRow, (int)pCol & 65535, false, false)
		{
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x00091D28 File Offset: 0x0008FF28
		public CellReference(int pRow, int pCol, bool pAbsRow, bool pAbsCol) : this(null, pRow, pCol, pAbsRow, pAbsCol)
		{
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x00091D38 File Offset: 0x0008FF38
		public CellReference(string pSheetName, int pRow, int pCol, bool pAbsRow, bool pAbsCol)
		{
			if (pRow < -1)
			{
				throw new ArgumentException("row index may not be negative, but had " + pRow);
			}
			if (pCol < -1)
			{
				throw new ArgumentException("column index may not be negative, but had " + pCol);
			}
			this._sheetName = pSheetName;
			this._rowIndex = pRow;
			this._colIndex = pCol;
			this._isRowAbs = pAbsRow;
			this._isColAbs = pAbsCol;
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x00091DA4 File Offset: 0x0008FFA4
		public int Row
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x00091DAC File Offset: 0x0008FFAC
		public short Col
		{
			get
			{
				return (short)this._colIndex;
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x00091DB5 File Offset: 0x0008FFB5
		public bool IsRowAbsolute
		{
			get
			{
				return this._isRowAbs;
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06002DCF RID: 11727 RVA: 0x00091DBD File Offset: 0x0008FFBD
		public bool IsColAbsolute
		{
			get
			{
				return this._isColAbs;
			}
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06002DD0 RID: 11728 RVA: 0x00091DC5 File Offset: 0x0008FFC5
		public string SheetName
		{
			get
			{
				return this._sheetName;
			}
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x00091DD0 File Offset: 0x0008FFD0
		public static int ConvertColStringToIndex(string ref1)
		{
			int num = 0;
			char[] array = ref1.ToUpper().ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				char c = array[i];
				if (c == '$')
				{
					if (i != 0)
					{
						throw new ArgumentException("Bad col ref format '" + ref1 + "'");
					}
				}
				else
				{
					num = num * 26 + (int)(c - 'A' + '\u0001');
				}
			}
			return num - 1;
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x00091E2A File Offset: 0x0009002A
		public static bool IsPartAbsolute(string part)
		{
			return part[0] == '$';
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x00091E38 File Offset: 0x00090038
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
			Regex regex = new Regex("^\\$?([A-Za-z]+)\\$?([0-9]+)");
			if (!regex.IsMatch(str))
			{
				return CellReference.ValidateNamedRangeName(str, ssVersion);
			}
			MatchCollection matchCollection = regex.Matches(str);
			string value = matchCollection[0].Groups[1].Value;
			string value2 = matchCollection[0].Groups[2].Value;
			if (CellReference.CellReferenceIsWithinRange(value, value2, ssVersion))
			{
				return NameType.Cell;
			}
			if (str.IndexOf('$') >= 0)
			{
				return NameType.BadCellOrNamedRange;
			}
			return NameType.NamedRange;
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x00091F30 File Offset: 0x00090130
		private static NameType ValidateNamedRangeName(string str, SpreadsheetVersion ssVersion)
		{
			Regex regex = new Regex("^\\$?([A-Za-z]+)$");
			if (regex.IsMatch(str))
			{
				Group group = regex.Matches(str)[0].Groups[1];
				if (CellReference.IsColumnWithnRange(group.Value, ssVersion))
				{
					return NameType.Column;
				}
			}
			Regex regex2 = new Regex("^\\$?([0-9]+)$");
			if (regex2.IsMatch(str))
			{
				Group group2 = regex2.Matches(str)[0].Groups[1];
				if (CellReference.IsRowWithnRange(group2.Value, ssVersion))
				{
					return NameType.Row;
				}
			}
			if (!Regex.IsMatch(str, "^[_A-Za-z][_.A-Za-z0-9]*$"))
			{
				return NameType.BadCellOrNamedRange;
			}
			return NameType.NamedRange;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x00091FC8 File Offset: 0x000901C8
		public static string ConvertNumToColString(int col)
		{
			int num = col + 1;
			StringBuilder stringBuilder = new StringBuilder(2);
			int i = num;
			while (i > 0)
			{
				int num2 = i % 26;
				if (num2 == 0)
				{
					num2 = 26;
				}
				i = (i - num2) / 26;
				char value = (char)(num2 + 64);
				stringBuilder.Insert(0, value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x00092014 File Offset: 0x00090214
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

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000920A4 File Offset: 0x000902A4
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

		// Token: 0x06002DD8 RID: 11736 RVA: 0x00092160 File Offset: 0x00090360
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

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000921A0 File Offset: 0x000903A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06002DDA RID: 11738 RVA: 0x000921F0 File Offset: 0x000903F0
		public string[] CellRefParts
		{
			get
			{
				return new string[]
				{
					this._sheetName,
					(this._rowIndex + 1).ToString(CultureInfo.InvariantCulture),
					CellReference.ConvertNumToColString(this._colIndex)
				};
			}
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x00092234 File Offset: 0x00090434
		public void AppendCellReference(StringBuilder sb)
		{
			if (this._colIndex != -1)
			{
				if (this._isColAbs)
				{
					sb.Append('$');
				}
				sb.Append(CellReference.ConvertNumToColString(this._colIndex));
			}
			if (this._rowIndex != -1)
			{
				if (this._isRowAbs)
				{
					sb.Append('$');
				}
				sb.Append(this._rowIndex + 1);
			}
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x00092296 File Offset: 0x00090496
		public static bool CellReferenceIsWithinRange(string colStr, string rowStr, SpreadsheetVersion ssVersion)
		{
			return CellReference.IsColumnWithnRange(colStr, ssVersion) && CellReference.IsRowWithnRange(rowStr, ssVersion);
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000922AC File Offset: 0x000904AC
		public static bool IsRowWithnRange(string rowStr, SpreadsheetVersion ssVersion)
		{
			int num = int.Parse(rowStr, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				throw new InvalidOperationException("Invalid rowStr '" + rowStr + "'.");
			}
			return num != 0 && num <= ssVersion.MaxRows;
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000922F0 File Offset: 0x000904F0
		public static bool IsColumnWithnRange(string colStr, SpreadsheetVersion ssVersion)
		{
			string lastColumnName = ssVersion.LastColumnName;
			int length = lastColumnName.Length;
			int length2 = colStr.Length;
			return length2 <= length && (length2 != length || string.Compare(colStr.ToUpper(), lastColumnName, StringComparison.Ordinal) <= 0);
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x00092330 File Offset: 0x00090530
		public override bool Equals(object o)
		{
			if (object.ReferenceEquals(this, o))
			{
				return true;
			}
			if (!(o is CellReference))
			{
				return false;
			}
			CellReference cellReference = (CellReference)o;
			return this._rowIndex == cellReference._rowIndex && this._colIndex == cellReference._colIndex && this._isRowAbs == cellReference._isRowAbs && this._isColAbs == cellReference._isColAbs;
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x00092394 File Offset: 0x00090594
		public override int GetHashCode()
		{
			int num = 17;
			num = 31 * num + this._rowIndex;
			num = 31 * num + this._colIndex;
			num = 31 * num + (this._isRowAbs ? 1 : 0);
			return 31 * num + (this._isColAbs ? 1 : 0);
		}

		// Token: 0x040016F9 RID: 5881
		private const char ABSOLUTE_REFERENCE_MARKER = '$';

		// Token: 0x040016FA RID: 5882
		private const char SHEET_NAME_DELIMITER = '!';

		// Token: 0x040016FB RID: 5883
		private const char SPECIAL_NAME_DELIMITER = '\'';

		// Token: 0x040016FC RID: 5884
		private const string CELL_REF_PATTERN = "^\\$?([A-Za-z]+)\\$?([0-9]+)";

		// Token: 0x040016FD RID: 5885
		private const string COLUMN_REF_PATTERN = "^\\$?([A-Za-z]+)$";

		// Token: 0x040016FE RID: 5886
		private const string ROW_REF_PATTERN = "^\\$?([0-9]+)$";

		// Token: 0x040016FF RID: 5887
		private const string NAMED_RANGE_NAME_PATTERN = "^[_A-Za-z][_.A-Za-z0-9]*$";

		// Token: 0x04001700 RID: 5888
		private int _rowIndex;

		// Token: 0x04001701 RID: 5889
		private int _colIndex;

		// Token: 0x04001702 RID: 5890
		private string _sheetName;

		// Token: 0x04001703 RID: 5891
		private bool _isRowAbs;

		// Token: 0x04001704 RID: 5892
		private bool _isColAbs;
	}
}
