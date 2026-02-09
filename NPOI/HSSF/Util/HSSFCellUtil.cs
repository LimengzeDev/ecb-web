using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Record;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Util
{
	// Token: 0x02000335 RID: 821
	public class HSSFCellUtil
	{
		// Token: 0x06001EF1 RID: 7921 RVA: 0x0006B47C File Offset: 0x0006967C
		static HSSFCellUtil()
		{
			HSSFCellUtil.unicodeMappings[0] = HSSFCellUtil.um("alpha", "α");
			HSSFCellUtil.unicodeMappings[1] = HSSFCellUtil.um("beta", "β");
			HSSFCellUtil.unicodeMappings[2] = HSSFCellUtil.um("gamma", "γ");
			HSSFCellUtil.unicodeMappings[3] = HSSFCellUtil.um("delta", "δ");
			HSSFCellUtil.unicodeMappings[4] = HSSFCellUtil.um("epsilon", "ε");
			HSSFCellUtil.unicodeMappings[5] = HSSFCellUtil.um("zeta", "ζ");
			HSSFCellUtil.unicodeMappings[6] = HSSFCellUtil.um("eta", "η");
			HSSFCellUtil.unicodeMappings[7] = HSSFCellUtil.um("theta", "θ");
			HSSFCellUtil.unicodeMappings[8] = HSSFCellUtil.um("iota", "ι");
			HSSFCellUtil.unicodeMappings[9] = HSSFCellUtil.um("kappa", "κ");
			HSSFCellUtil.unicodeMappings[10] = HSSFCellUtil.um("lambda", "λ");
			HSSFCellUtil.unicodeMappings[11] = HSSFCellUtil.um("mu", "μ");
			HSSFCellUtil.unicodeMappings[12] = HSSFCellUtil.um("nu", "ν");
			HSSFCellUtil.unicodeMappings[13] = HSSFCellUtil.um("xi", "ξ");
			HSSFCellUtil.unicodeMappings[14] = HSSFCellUtil.um("omicron", "ο");
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x0006B5E5 File Offset: 0x000697E5
		private HSSFCellUtil()
		{
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x0006B5F0 File Offset: 0x000697F0
		public static IRow GetRow(int rowCounter, HSSFSheet sheet)
		{
			IRow row = sheet.GetRow(rowCounter);
			if (row == null)
			{
				row = sheet.CreateRow(rowCounter);
			}
			return row;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x0006B614 File Offset: 0x00069814
		public static ICell GetCell(IRow row, int column)
		{
			ICell cell = row.GetCell(column);
			if (cell == null)
			{
				cell = row.CreateCell(column);
			}
			return cell;
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x0006B638 File Offset: 0x00069838
		public static ICell CreateCell(IRow row, int column, string value, HSSFCellStyle style)
		{
			ICell cell = HSSFCellUtil.GetCell(row, column);
			cell.SetCellValue(new HSSFRichTextString(value));
			if (style != null)
			{
				cell.CellStyle = style;
			}
			return cell;
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x0006B664 File Offset: 0x00069864
		public static ICell CreateCell(IRow row, int column, string value)
		{
			return HSSFCellUtil.CreateCell(row, column, value, null);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x0006B670 File Offset: 0x00069870
		private static void RemapCellStyle(HSSFCellStyle stylish, Dictionary<short, short> paletteMap)
		{
			if (paletteMap.ContainsKey(stylish.BorderDiagonalColor))
			{
				stylish.BorderDiagonalColor = paletteMap[stylish.BorderDiagonalColor];
			}
			if (paletteMap.ContainsKey(stylish.BottomBorderColor))
			{
				stylish.BottomBorderColor = paletteMap[stylish.BottomBorderColor];
			}
			if (paletteMap.ContainsKey(stylish.FillBackgroundColor))
			{
				stylish.FillBackgroundColor = paletteMap[stylish.FillBackgroundColor];
			}
			if (paletteMap.ContainsKey(stylish.FillForegroundColor))
			{
				stylish.FillForegroundColor = paletteMap[stylish.FillForegroundColor];
			}
			if (paletteMap.ContainsKey(stylish.LeftBorderColor))
			{
				stylish.LeftBorderColor = paletteMap[stylish.LeftBorderColor];
			}
			if (paletteMap.ContainsKey(stylish.RightBorderColor))
			{
				stylish.RightBorderColor = paletteMap[stylish.RightBorderColor];
			}
			if (paletteMap.ContainsKey(stylish.TopBorderColor))
			{
				stylish.TopBorderColor = paletteMap[stylish.TopBorderColor];
			}
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0006B760 File Offset: 0x00069960
		public static void CopyCell(HSSFCell oldCell, HSSFCell newCell, IDictionary<int, HSSFCellStyle> styleMap, Dictionary<short, short> paletteMap, bool keepFormulas)
		{
			if (styleMap != null)
			{
				if (oldCell.CellStyle != null)
				{
					if (oldCell.Sheet.Workbook == newCell.Sheet.Workbook)
					{
						newCell.CellStyle = oldCell.CellStyle;
					}
					else
					{
						int hashCode = oldCell.CellStyle.GetHashCode();
						if (styleMap.ContainsKey(hashCode))
						{
							newCell.CellStyle = styleMap[hashCode];
						}
						else
						{
							HSSFCellStyle hssfcellStyle = (HSSFCellStyle)newCell.Sheet.Workbook.CreateCellStyle();
							hssfcellStyle.CloneStyleFrom(oldCell.CellStyle);
							HSSFCellUtil.RemapCellStyle(hssfcellStyle, paletteMap);
							newCell.CellStyle = hssfcellStyle;
							IFont font = hssfcellStyle.GetFont(newCell.Sheet.Workbook);
							if (font.Color > 0 && paletteMap.ContainsKey(font.Color))
							{
								font.Color = paletteMap[font.Color];
							}
							styleMap.Add(hashCode, hssfcellStyle);
						}
					}
				}
				else
				{
					newCell.CellStyle = null;
				}
			}
			switch (oldCell.CellType)
			{
			case CellType.Numeric:
				newCell.SetCellValue(oldCell.NumericCellValue);
				return;
			case CellType.String:
			{
				HSSFRichTextString hssfrichTextString = oldCell.RichStringCellValue as HSSFRichTextString;
				newCell.SetCellValue(hssfrichTextString);
				if (hssfrichTextString != null)
				{
					for (int i = 0; i < hssfrichTextString.NumFormattingRuns; i++)
					{
						short fontOfFormattingRun = hssfrichTextString.GetFontOfFormattingRun(i);
						int indexOfFormattingRun = hssfrichTextString.GetIndexOfFormattingRun(i);
						int endIndex;
						if (i + 1 == hssfrichTextString.NumFormattingRuns)
						{
							endIndex = hssfrichTextString.Length;
						}
						else
						{
							endIndex = hssfrichTextString.GetIndexOfFormattingRun(i + 1);
						}
						FontRecord fontRecord = newCell.BoundWorkbook.CreateNewFont();
						fontRecord.CloneStyleFrom(oldCell.BoundWorkbook.GetFontRecordAt((int)fontOfFormattingRun));
						HSSFFont font2 = new HSSFFont((short)newCell.BoundWorkbook.GetFontIndex(fontRecord), fontRecord);
						newCell.RichStringCellValue.ApplyFont(indexOfFormattingRun, endIndex, font2);
					}
					return;
				}
				break;
			}
			case CellType.Formula:
				if (keepFormulas)
				{
					newCell.SetCellType(CellType.Formula);
					newCell.CellFormula = oldCell.CellFormula;
					return;
				}
				try
				{
					newCell.SetCellType(CellType.Numeric);
					newCell.SetCellValue(oldCell.NumericCellValue);
				}
				catch (Exception)
				{
					newCell.SetCellType(CellType.String);
					newCell.SetCellValue(oldCell.ToString());
				}
				break;
			case CellType.Blank:
				newCell.SetCellType(CellType.Blank);
				return;
			case CellType.Boolean:
				newCell.SetCellValue(oldCell.BooleanCellValue);
				return;
			case CellType.Error:
				newCell.SetCellValue((double)oldCell.ErrorCellValue);
				return;
			default:
				return;
			}
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x0006B9AC File Offset: 0x00069BAC
		public static void SetAlignment(ICell cell, HSSFWorkbook workbook, short align)
		{
			HSSFCellUtil.SetCellStyleProperty(cell, workbook, "alignment", align);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x0006B9C0 File Offset: 0x00069BC0
		public static void SetFont(ICell cell, HSSFWorkbook workbook, HSSFFont font)
		{
			HSSFCellUtil.SetCellStyleProperty(cell, workbook, "font", font);
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x0006B9D0 File Offset: 0x00069BD0
		private static bool CompareHashTableKeyValueIsEqual(Hashtable a, Hashtable b)
		{
			foreach (object obj in a)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				foreach (object obj2 in b)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					if (dictionaryEntry.Key.ToString() == dictionaryEntry2.Key.ToString() && ((dictionaryEntry.Value is short && dictionaryEntry2.Value is short && (short)dictionaryEntry.Value != (short)dictionaryEntry2.Value) || (dictionaryEntry.Value is bool && dictionaryEntry2.Value is bool && (bool)dictionaryEntry.Value != (bool)dictionaryEntry2.Value)))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x0006BB04 File Offset: 0x00069D04
		public static void SetCellStyleProperty(ICell cell, HSSFWorkbook workbook, string propertyName, object propertyValue)
		{
			ICellStyle cellStyle = cell.CellStyle;
			ICellStyle cellStyle2 = null;
			Hashtable formatProperties = HSSFCellUtil.GetFormatProperties(cellStyle);
			formatProperties[propertyName] = propertyValue;
			short numCellStyles = workbook.NumCellStyles;
			for (short num = 0; num < numCellStyles; num += 1)
			{
				ICellStyle cellStyleAt = workbook.GetCellStyleAt(num);
				Hashtable formatProperties2 = HSSFCellUtil.GetFormatProperties(cellStyleAt);
				if (HSSFCellUtil.CompareHashTableKeyValueIsEqual(formatProperties2, formatProperties))
				{
					cellStyle2 = cellStyleAt;
					break;
				}
			}
			if (cellStyle2 == null)
			{
				cellStyle2 = workbook.CreateCellStyle();
				HSSFCellUtil.SetFormatProperties(cellStyle2, workbook, formatProperties);
			}
			cell.CellStyle = cellStyle2;
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x0006BB7C File Offset: 0x00069D7C
		private static Hashtable GetFormatProperties(ICellStyle style)
		{
			Hashtable hashtable = new Hashtable();
			HSSFCellUtil.PutShort(hashtable, "alignment", (short)style.Alignment);
			HSSFCellUtil.PutShort(hashtable, "borderBottom", (short)style.BorderBottom);
			HSSFCellUtil.PutShort(hashtable, "borderLeft", (short)style.BorderLeft);
			HSSFCellUtil.PutShort(hashtable, "borderRight", (short)style.BorderRight);
			HSSFCellUtil.PutShort(hashtable, "borderTop", (short)style.BorderTop);
			HSSFCellUtil.PutShort(hashtable, "bottomBorderColor", style.BottomBorderColor);
			HSSFCellUtil.PutShort(hashtable, "dataFormat", style.DataFormat);
			HSSFCellUtil.PutShort(hashtable, "fillBackgroundColor", style.FillBackgroundColor);
			HSSFCellUtil.PutShort(hashtable, "fillForegroundColor", style.FillForegroundColor);
			HSSFCellUtil.PutShort(hashtable, "fillPattern", (short)style.FillPattern);
			HSSFCellUtil.PutShort(hashtable, "font", style.FontIndex);
			HSSFCellUtil.PutBoolean(hashtable, "hidden", style.IsHidden);
			HSSFCellUtil.PutShort(hashtable, "indention", style.Indention);
			HSSFCellUtil.PutShort(hashtable, "leftBorderColor", style.LeftBorderColor);
			HSSFCellUtil.PutBoolean(hashtable, "locked", style.IsLocked);
			HSSFCellUtil.PutShort(hashtable, "rightBorderColor", style.RightBorderColor);
			HSSFCellUtil.PutShort(hashtable, "rotation", style.Rotation);
			HSSFCellUtil.PutShort(hashtable, "topBorderColor", style.TopBorderColor);
			HSSFCellUtil.PutShort(hashtable, "verticalAlignment", (short)style.VerticalAlignment);
			HSSFCellUtil.PutBoolean(hashtable, "wrapText", style.WrapText);
			return hashtable;
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x0006BCE8 File Offset: 0x00069EE8
		private static void SetFormatProperties(ICellStyle style, HSSFWorkbook workbook, Hashtable properties)
		{
			style.Alignment = (HorizontalAlignment)HSSFCellUtil.GetShort(properties, "alignment");
			style.BorderBottom = (BorderStyle)HSSFCellUtil.GetShort(properties, "borderBottom");
			style.BorderLeft = (BorderStyle)HSSFCellUtil.GetShort(properties, "borderLeft");
			style.BorderRight = (BorderStyle)HSSFCellUtil.GetShort(properties, "borderRight");
			style.BorderTop = (BorderStyle)HSSFCellUtil.GetShort(properties, "borderTop");
			style.BottomBorderColor = HSSFCellUtil.GetShort(properties, "bottomBorderColor");
			style.DataFormat = HSSFCellUtil.GetShort(properties, "dataFormat");
			style.FillBackgroundColor = HSSFCellUtil.GetShort(properties, "fillBackgroundColor");
			style.FillForegroundColor = HSSFCellUtil.GetShort(properties, "fillForegroundColor");
			style.FillPattern = (FillPattern)HSSFCellUtil.GetShort(properties, "fillPattern");
			style.SetFont(workbook.GetFontAt(HSSFCellUtil.GetShort(properties, "font")));
			style.IsHidden = HSSFCellUtil.GetBoolean(properties, "hidden");
			style.Indention = HSSFCellUtil.GetShort(properties, "indention");
			style.LeftBorderColor = HSSFCellUtil.GetShort(properties, "leftBorderColor");
			style.IsLocked = HSSFCellUtil.GetBoolean(properties, "locked");
			style.RightBorderColor = HSSFCellUtil.GetShort(properties, "rightBorderColor");
			style.Rotation = HSSFCellUtil.GetShort(properties, "rotation");
			style.TopBorderColor = HSSFCellUtil.GetShort(properties, "topBorderColor");
			style.VerticalAlignment = (VerticalAlignment)HSSFCellUtil.GetShort(properties, "verticalAlignment");
			style.WrapText = HSSFCellUtil.GetBoolean(properties, "wrapText");
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x0006BE50 File Offset: 0x0006A050
		private static short GetShort(Hashtable properties, string name)
		{
			object obj = properties[name];
			if (obj is short)
			{
				return (short)obj;
			}
			return 0;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x0006BE78 File Offset: 0x0006A078
		private static bool GetBoolean(Hashtable properties, string name)
		{
			object obj = properties[name];
			return obj is bool && (bool)obj;
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x0006BE9D File Offset: 0x0006A09D
		private static void PutShort(Hashtable properties, string name, short value)
		{
			properties[name] = value;
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x0006BEAC File Offset: 0x0006A0AC
		private static void PutBoolean(Hashtable properties, string name, bool value)
		{
			properties[name] = value;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x0006BEBC File Offset: 0x0006A0BC
		public static ICell TranslateUnicodeValues(ICell cell)
		{
			string text = cell.RichStringCellValue.String;
			bool flag = false;
			string text2 = text.ToLower();
			for (int i = 0; i < HSSFCellUtil.unicodeMappings.Length; i++)
			{
				HSSFCellUtil.UnicodeMapping unicodeMapping = HSSFCellUtil.unicodeMappings[i];
				string entityName = unicodeMapping.entityName;
				if (text2.IndexOf(entityName, StringComparison.Ordinal) != -1)
				{
					text = text.Replace(entityName, unicodeMapping.resolvedValue);
					flag = true;
				}
			}
			if (flag)
			{
				cell.SetCellValue(new HSSFRichTextString(text));
			}
			return cell;
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x0006BF30 File Offset: 0x0006A130
		private static HSSFCellUtil.UnicodeMapping um(string entityName, string resolvedValue)
		{
			return new HSSFCellUtil.UnicodeMapping(entityName, resolvedValue);
		}

		// Token: 0x04001132 RID: 4402
		public const string ALIGNMENT = "alignment";

		// Token: 0x04001133 RID: 4403
		public const string BORDER_BOTTOM = "borderBottom";

		// Token: 0x04001134 RID: 4404
		public const string BORDER_LEFT = "borderLeft";

		// Token: 0x04001135 RID: 4405
		public const string BORDER_RIGHT = "borderRight";

		// Token: 0x04001136 RID: 4406
		public const string BORDER_TOP = "borderTop";

		// Token: 0x04001137 RID: 4407
		public const string BOTTOM_BORDER_COLOR = "bottomBorderColor";

		// Token: 0x04001138 RID: 4408
		public const string DATA_FORMAT = "dataFormat";

		// Token: 0x04001139 RID: 4409
		public const string FILL_BACKGROUND_COLOR = "fillBackgroundColor";

		// Token: 0x0400113A RID: 4410
		public const string FILL_FOREGROUND_COLOR = "fillForegroundColor";

		// Token: 0x0400113B RID: 4411
		public const string FILL_PATTERN = "fillPattern";

		// Token: 0x0400113C RID: 4412
		public const string FONT = "font";

		// Token: 0x0400113D RID: 4413
		public const string HIDDEN = "hidden";

		// Token: 0x0400113E RID: 4414
		public const string INDENTION = "indention";

		// Token: 0x0400113F RID: 4415
		public const string LEFT_BORDER_COLOR = "leftBorderColor";

		// Token: 0x04001140 RID: 4416
		public const string LOCKED = "locked";

		// Token: 0x04001141 RID: 4417
		public const string RIGHT_BORDER_COLOR = "rightBorderColor";

		// Token: 0x04001142 RID: 4418
		public const string ROTATION = "rotation";

		// Token: 0x04001143 RID: 4419
		public const string TOP_BORDER_COLOR = "topBorderColor";

		// Token: 0x04001144 RID: 4420
		public const string VERTICAL_ALIGNMENT = "verticalAlignment";

		// Token: 0x04001145 RID: 4421
		public const string WRAP_TEXT = "wrapText";

		// Token: 0x04001146 RID: 4422
		private static HSSFCellUtil.UnicodeMapping[] unicodeMappings = new HSSFCellUtil.UnicodeMapping[15];

		// Token: 0x02000336 RID: 822
		private class UnicodeMapping
		{
			// Token: 0x06001F05 RID: 7941 RVA: 0x0006BF39 File Offset: 0x0006A139
			public UnicodeMapping(string pEntityName, string pResolvedValue)
			{
				this.entityName = "&" + pEntityName + ";";
				this.resolvedValue = pResolvedValue;
			}

			// Token: 0x04001147 RID: 4423
			public string entityName;

			// Token: 0x04001148 RID: 4424
			public string resolvedValue;
		}
	}
}
