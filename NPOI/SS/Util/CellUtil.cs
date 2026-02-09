using System;
using System.Collections.Generic;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x02000555 RID: 1365
	public class CellUtil
	{
		// Token: 0x06002DE1 RID: 11745 RVA: 0x000923E1 File Offset: 0x000905E1
		private CellUtil()
		{
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000923EC File Offset: 0x000905EC
		public static ICell CopyCell(IRow row, int sourceIndex, int targetIndex)
		{
			if (sourceIndex == targetIndex)
			{
				throw new ArgumentException("sourceIndex and targetIndex cannot be same");
			}
			ICell cell = row.GetCell(sourceIndex);
			if (cell == null)
			{
				return null;
			}
			ICell cell2 = row.GetCell(targetIndex);
			if (cell2 == null)
			{
				cell2 = row.CreateCell(targetIndex);
			}
			if (cell.CellStyle != null)
			{
				cell2.CellStyle = cell.CellStyle;
			}
			if (cell.CellComment != null)
			{
				cell2.CellComment = cell.CellComment;
			}
			if (cell.Hyperlink != null)
			{
				cell2.Hyperlink = cell.Hyperlink;
			}
			cell2.SetCellType(cell.CellType);
			switch (cell.CellType)
			{
			case CellType.Numeric:
				cell2.SetCellValue(cell.NumericCellValue);
				break;
			case CellType.String:
				cell2.SetCellValue(cell.RichStringCellValue);
				break;
			case CellType.Formula:
				cell2.SetCellFormula(cell.CellFormula);
				break;
			case CellType.Blank:
				cell2.SetCellValue(cell.StringCellValue);
				break;
			case CellType.Boolean:
				cell2.SetCellValue(cell.BooleanCellValue);
				break;
			case CellType.Error:
				cell2.SetCellErrorValue(cell.ErrorCellValue);
				break;
			}
			return cell2;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000924EC File Offset: 0x000906EC
		public static IRow GetRow(int rowIndex, ISheet sheet)
		{
			IRow row = sheet.GetRow(rowIndex);
			if (row == null)
			{
				row = sheet.CreateRow(rowIndex);
			}
			return row;
		}

		// Token: 0x06002DE4 RID: 11748 RVA: 0x00092510 File Offset: 0x00090710
		public static ICell GetCell(IRow row, int columnIndex)
		{
			ICell cell = row.GetCell(columnIndex);
			if (cell == null)
			{
				cell = row.CreateCell(columnIndex);
			}
			return cell;
		}

		// Token: 0x06002DE5 RID: 11749 RVA: 0x00092534 File Offset: 0x00090734
		public static ICell CreateCell(IRow row, int column, string value, ICellStyle style)
		{
			ICell cell = CellUtil.GetCell(row, column);
			cell.SetCellValue(cell.Row.Sheet.Workbook.GetCreationHelper().CreateRichTextString(value));
			if (style != null)
			{
				cell.CellStyle = style;
			}
			return cell;
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x00092575 File Offset: 0x00090775
		public static ICell CreateCell(IRow row, int column, string value)
		{
			return CellUtil.CreateCell(row, column, value, null);
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x00092580 File Offset: 0x00090780
		public static void SetAlignment(ICell cell, IWorkbook workbook, short align)
		{
			CellUtil.SetCellStyleProperty(cell, workbook, "alignment", align);
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x00092594 File Offset: 0x00090794
		public static void SetFont(ICell cell, IWorkbook workbook, IFont font)
		{
			CellUtil.SetCellStyleProperty(cell, workbook, "font", font.Index);
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000925B0 File Offset: 0x000907B0
		public static void SetCellStyleProperty(ICell cell, IWorkbook workbook, string propertyName, object propertyValue)
		{
			ICellStyle cellStyle = cell.CellStyle;
			ICellStyle cellStyle2 = null;
			Dictionary<string, object> formatProperties = CellUtil.GetFormatProperties(cellStyle);
			if (formatProperties.ContainsKey(propertyName))
			{
				formatProperties[propertyName] = propertyValue;
			}
			else
			{
				formatProperties.Add(propertyName, propertyValue);
			}
			short numCellStyles = workbook.NumCellStyles;
			for (short num = 0; num < numCellStyles; num += 1)
			{
				ICellStyle cellStyleAt = workbook.GetCellStyleAt(num);
				Dictionary<string, object> formatProperties2 = CellUtil.GetFormatProperties(cellStyleAt);
				if (formatProperties.Keys.Count == formatProperties2.Keys.Count)
				{
					bool flag = true;
					foreach (string key in formatProperties.Keys)
					{
						if (!formatProperties2.ContainsKey(key))
						{
							flag = false;
							break;
						}
						if (!formatProperties[key].Equals(formatProperties2[key]))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						cellStyle2 = cellStyleAt;
						break;
					}
				}
			}
			if (cellStyle2 == null)
			{
				cellStyle2 = workbook.CreateCellStyle();
				CellUtil.SetFormatProperties(cellStyle2, workbook, formatProperties);
			}
			cell.CellStyle = cellStyle2;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000926C8 File Offset: 0x000908C8
		private static Dictionary<string, object> GetFormatProperties(ICellStyle style)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			CellUtil.PutShort(dictionary, "alignment", (short)style.Alignment);
			CellUtil.PutShort(dictionary, "borderBottom", (short)style.BorderBottom);
			CellUtil.PutShort(dictionary, "borderDiagonal", (short)style.BorderDiagonal);
			CellUtil.PutShort(dictionary, "borderLeft", (short)style.BorderLeft);
			CellUtil.PutShort(dictionary, "borderRight", (short)style.BorderRight);
			CellUtil.PutShort(dictionary, "borderTop", (short)style.BorderTop);
			CellUtil.PutShort(dictionary, "bottomBorderColor", style.BottomBorderColor);
			CellUtil.PutShort(dictionary, "dataFormat", style.DataFormat);
			CellUtil.PutShort(dictionary, "diagonalBorderColor", style.BorderDiagonalColor);
			CellUtil.PutShort(dictionary, "diagonalBorderLineStyle", (short)style.BorderDiagonalLineStyle);
			CellUtil.PutShort(dictionary, "fillBackgroundColor", style.FillBackgroundColor);
			CellUtil.PutShort(dictionary, "fillForegroundColor", style.FillForegroundColor);
			CellUtil.PutShort(dictionary, "fillPattern", (short)style.FillPattern);
			CellUtil.PutShort(dictionary, "font", style.FontIndex);
			CellUtil.PutBoolean(dictionary, "hidden", style.IsHidden);
			CellUtil.PutShort(dictionary, "indention", style.Indention);
			CellUtil.PutShort(dictionary, "leftBorderColor", style.LeftBorderColor);
			CellUtil.PutBoolean(dictionary, "locked", style.IsLocked);
			CellUtil.PutShort(dictionary, "rightBorderColor", style.RightBorderColor);
			CellUtil.PutShort(dictionary, "rotation", style.Rotation);
			CellUtil.PutBoolean(dictionary, "shrinkToFit", style.ShrinkToFit);
			CellUtil.PutShort(dictionary, "topBorderColor", style.TopBorderColor);
			CellUtil.PutShort(dictionary, "verticalAlignment", (short)style.VerticalAlignment);
			CellUtil.PutBoolean(dictionary, "wrapText", style.WrapText);
			return dictionary;
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x00092878 File Offset: 0x00090A78
		private static void SetFormatProperties(ICellStyle style, IWorkbook workbook, Dictionary<string, object> properties)
		{
			style.Alignment = (HorizontalAlignment)CellUtil.GetShort(properties, "alignment");
			style.BorderBottom = (BorderStyle)CellUtil.GetShort(properties, "borderBottom");
			style.BorderDiagonalColor = CellUtil.GetShort(properties, "diagonalBorderColor");
			style.BorderDiagonal = (BorderDiagonal)CellUtil.GetShort(properties, "borderDiagonal");
			style.BorderDiagonalLineStyle = (BorderStyle)CellUtil.GetShort(properties, "diagonalBorderLineStyle");
			style.BorderLeft = (BorderStyle)CellUtil.GetShort(properties, "borderLeft");
			style.BorderRight = (BorderStyle)CellUtil.GetShort(properties, "borderRight");
			style.BorderTop = (BorderStyle)CellUtil.GetShort(properties, "borderTop");
			style.BottomBorderColor = CellUtil.GetShort(properties, "bottomBorderColor");
			style.DataFormat = CellUtil.GetShort(properties, "dataFormat");
			style.FillBackgroundColor = CellUtil.GetShort(properties, "fillBackgroundColor");
			style.FillForegroundColor = CellUtil.GetShort(properties, "fillForegroundColor");
			style.FillPattern = (FillPattern)CellUtil.GetShort(properties, "fillPattern");
			style.SetFont(workbook.GetFontAt(CellUtil.GetShort(properties, "font")));
			style.IsHidden = CellUtil.GetBoolean(properties, "hidden");
			style.Indention = CellUtil.GetShort(properties, "indention");
			style.LeftBorderColor = CellUtil.GetShort(properties, "leftBorderColor");
			style.IsLocked = CellUtil.GetBoolean(properties, "locked");
			style.RightBorderColor = CellUtil.GetShort(properties, "rightBorderColor");
			style.Rotation = CellUtil.GetShort(properties, "rotation");
			style.ShrinkToFit = CellUtil.GetBoolean(properties, "shrinkToFit");
			style.TopBorderColor = CellUtil.GetShort(properties, "topBorderColor");
			style.VerticalAlignment = (VerticalAlignment)CellUtil.GetShort(properties, "verticalAlignment");
			style.WrapText = CellUtil.GetBoolean(properties, "wrapText");
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x00092A24 File Offset: 0x00090C24
		private static short GetShort(Dictionary<string, object> properties, string name)
		{
			object obj = properties[name];
			short result = 0;
			if (short.TryParse(obj.ToString(), out result))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x00092A50 File Offset: 0x00090C50
		private static bool GetBoolean(Dictionary<string, object> properties, string name)
		{
			object obj = properties[name];
			bool flag = false;
			return bool.TryParse(obj.ToString(), out flag) && flag;
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x00092A79 File Offset: 0x00090C79
		private static void PutShort(Dictionary<string, object> properties, string name, short value)
		{
			if (properties.ContainsKey(name))
			{
				properties[name] = value;
				return;
			}
			properties.Add(name, value);
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x00092A9F File Offset: 0x00090C9F
		private static void PutBoolean(Dictionary<string, object> properties, string name, bool value)
		{
			if (properties.ContainsKey(name))
			{
				properties[name] = value;
				return;
			}
			properties.Add(name, value);
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x00092AC8 File Offset: 0x00090CC8
		public static ICell TranslateUnicodeValues(ICell cell)
		{
			string text = cell.RichStringCellValue.String;
			bool flag = false;
			string text2 = text.ToLower();
			for (int i = 0; i < CellUtil.unicodeMappings.Length; i++)
			{
				CellUtil.UnicodeMapping unicodeMapping = CellUtil.unicodeMappings[i];
				string entityName = unicodeMapping.entityName;
				if (text2.IndexOf(entityName, StringComparison.Ordinal) != -1)
				{
					text = text.Replace(entityName, unicodeMapping.resolvedValue);
					flag = true;
				}
			}
			if (flag)
			{
				cell.SetCellValue(cell.Row.Sheet.Workbook.GetCreationHelper().CreateRichTextString(text));
			}
			return cell;
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x00092C83 File Offset: 0x00090E83
		private static CellUtil.UnicodeMapping um(string entityName, string resolvedValue)
		{
			return new CellUtil.UnicodeMapping(entityName, resolvedValue);
		}

		// Token: 0x04001705 RID: 5893
		public const string ALIGNMENT = "alignment";

		// Token: 0x04001706 RID: 5894
		public const string BORDER_BOTTOM = "borderBottom";

		// Token: 0x04001707 RID: 5895
		public const string BORDER_DIAGONAL = "borderDiagonal";

		// Token: 0x04001708 RID: 5896
		public const string BORDER_LEFT = "borderLeft";

		// Token: 0x04001709 RID: 5897
		public const string BORDER_RIGHT = "borderRight";

		// Token: 0x0400170A RID: 5898
		public const string BORDER_TOP = "borderTop";

		// Token: 0x0400170B RID: 5899
		public const string BOTTOM_BORDER_COLOR = "bottomBorderColor";

		// Token: 0x0400170C RID: 5900
		public const string DATA_FORMAT = "dataFormat";

		// Token: 0x0400170D RID: 5901
		public const string DIAGONAL_BORDER_COLOR = "diagonalBorderColor";

		// Token: 0x0400170E RID: 5902
		public const string DIAGONAL_BORDER_LINE_STYLE = "diagonalBorderLineStyle";

		// Token: 0x0400170F RID: 5903
		public const string FILL_BACKGROUND_COLOR = "fillBackgroundColor";

		// Token: 0x04001710 RID: 5904
		public const string FILL_FOREGROUND_COLOR = "fillForegroundColor";

		// Token: 0x04001711 RID: 5905
		public const string FILL_PATTERN = "fillPattern";

		// Token: 0x04001712 RID: 5906
		public const string FONT = "font";

		// Token: 0x04001713 RID: 5907
		public const string HIDDEN = "hidden";

		// Token: 0x04001714 RID: 5908
		public const string INDENTION = "indention";

		// Token: 0x04001715 RID: 5909
		public const string LEFT_BORDER_COLOR = "leftBorderColor";

		// Token: 0x04001716 RID: 5910
		public const string LOCKED = "locked";

		// Token: 0x04001717 RID: 5911
		public const string RIGHT_BORDER_COLOR = "rightBorderColor";

		// Token: 0x04001718 RID: 5912
		public const string ROTATION = "rotation";

		// Token: 0x04001719 RID: 5913
		public const string SHRINK_TO_FIT = "shrinkToFit";

		// Token: 0x0400171A RID: 5914
		public const string TOP_BORDER_COLOR = "topBorderColor";

		// Token: 0x0400171B RID: 5915
		public const string VERTICAL_ALIGNMENT = "verticalAlignment";

		// Token: 0x0400171C RID: 5916
		public const string WRAP_TEXT = "wrapText";

		// Token: 0x0400171D RID: 5917
		private static CellUtil.UnicodeMapping[] unicodeMappings = new CellUtil.UnicodeMapping[]
		{
			CellUtil.um("alpha", "α"),
			CellUtil.um("beta", "β"),
			CellUtil.um("gamma", "γ"),
			CellUtil.um("delta", "δ"),
			CellUtil.um("epsilon", "ε"),
			CellUtil.um("zeta", "ζ"),
			CellUtil.um("eta", "η"),
			CellUtil.um("theta", "θ"),
			CellUtil.um("iota", "ι"),
			CellUtil.um("kappa", "κ"),
			CellUtil.um("lambda", "λ"),
			CellUtil.um("mu", "μ"),
			CellUtil.um("nu", "ν"),
			CellUtil.um("xi", "ξ"),
			CellUtil.um("omicron", "ο")
		};

		// Token: 0x02000556 RID: 1366
		private class UnicodeMapping
		{
			// Token: 0x06002DF3 RID: 11763 RVA: 0x00092C8C File Offset: 0x00090E8C
			public UnicodeMapping(string pEntityName, string pResolvedValue)
			{
				this.entityName = "&" + pEntityName + ";";
				this.resolvedValue = pResolvedValue;
			}

			// Token: 0x0400171E RID: 5918
			public string entityName;

			// Token: 0x0400171F RID: 5919
			public string resolvedValue;
		}
	}
}
