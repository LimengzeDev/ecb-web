using System;
using System.Collections;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel.Contrib
{
	// Token: 0x02000383 RID: 899
	public class HSSFCellUtil
	{
		// Token: 0x06002157 RID: 8535 RVA: 0x000619B8 File Offset: 0x0005FBB8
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

		// Token: 0x06002158 RID: 8536 RVA: 0x00061BE9 File Offset: 0x0005FDE9
		private HSSFCellUtil()
		{
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x00061BF4 File Offset: 0x0005FDF4
		public static Row GetRow(int rowCounter, HSSFSheet sheet)
		{
			Row row = sheet.GetRow(rowCounter);
			if (row == null)
			{
				row = sheet.CreateRow(rowCounter);
			}
			return row;
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x00061C18 File Offset: 0x0005FE18
		public static Cell GetCell(Row row, int column)
		{
			Cell cell = row.GetCell(column);
			if (cell == null)
			{
				cell = row.CreateCell(column);
			}
			return cell;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x00061C3C File Offset: 0x0005FE3C
		public static Cell CreateCell(Row row, int column, string value, HSSFCellStyle style)
		{
			Cell cell = HSSFCellUtil.GetCell(row, column);
			cell.SetCellValue(new HSSFRichTextString(value));
			if (style != null)
			{
				cell.CellStyle = style;
			}
			return cell;
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x00061C68 File Offset: 0x0005FE68
		public static Cell CreateCell(Row row, int column, string value)
		{
			return HSSFCellUtil.CreateCell(row, column, value, null);
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x00061C73 File Offset: 0x0005FE73
		public static void SetAlignment(Cell cell, HSSFWorkbook workbook, short align)
		{
			HSSFCellUtil.SetCellStyleProperty(cell, workbook, HSSFCellUtil.ALIGNMENT, align);
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x00061C87 File Offset: 0x0005FE87
		public static void SetFont(Cell cell, HSSFWorkbook workbook, HSSFFont font)
		{
			HSSFCellUtil.SetCellStyleProperty(cell, workbook, HSSFCellUtil.FONT, font);
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x00061C98 File Offset: 0x0005FE98
		public static void SetCellStyleProperty(Cell cell, HSSFWorkbook workbook, string propertyName, object propertyValue)
		{
			CellStyle cellStyle = cell.CellStyle;
			CellStyle cellStyle2 = null;
			Hashtable formatProperties = HSSFCellUtil.GetFormatProperties(cellStyle);
			formatProperties[propertyName] = propertyValue;
			short numCellStyles = workbook.NumCellStyles;
			for (short num = 0; num < numCellStyles; num += 1)
			{
				CellStyle cellStyleAt = workbook.GetCellStyleAt(num);
				Hashtable formatProperties2 = HSSFCellUtil.GetFormatProperties(cellStyleAt);
				if (formatProperties2.Equals(formatProperties))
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

		// Token: 0x06002160 RID: 8544 RVA: 0x00061D10 File Offset: 0x0005FF10
		private static Hashtable GetFormatProperties(CellStyle style)
		{
			Hashtable hashtable = new Hashtable();
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.ALIGNMENT, (short)style.Alignment);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.BORDER_BOTTOM, (short)style.BorderBottom);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.BORDER_LEFT, (short)style.BorderLeft);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.BORDER_RIGHT, (short)style.BorderRight);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.BORDER_TOP, (short)style.BorderTop);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.BOTTOM_BORDER_COLOR, style.BottomBorderColor);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.DATA_FORMAT, style.DataFormat);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.FILL_BACKGROUND_COLOR, style.FillBackgroundColor);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.FILL_FOREGROUND_COLOR, style.FillForegroundColor);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.FILL_PATTERN, (short)style.FillPattern);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.FONT, style.FontIndex);
			HSSFCellUtil.PutBoolean(hashtable, HSSFCellUtil.HIDDEN, style.IsHidden);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.INDENTION, style.Indention);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.LEFT_BORDER_COLOR, style.LeftBorderColor);
			HSSFCellUtil.PutBoolean(hashtable, HSSFCellUtil.LOCKED, style.IsLocked);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.RIGHT_BORDER_COLOR, style.RightBorderColor);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.ROTATION, style.Rotation);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.TOP_BORDER_COLOR, style.TopBorderColor);
			HSSFCellUtil.PutShort(hashtable, HSSFCellUtil.VERTICAL_ALIGNMENT, (short)style.VerticalAlignment);
			HSSFCellUtil.PutBoolean(hashtable, HSSFCellUtil.WRAP_TEXT, style.WrapText);
			return hashtable;
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x00061E7C File Offset: 0x0006007C
		private static void SetFormatProperties(CellStyle style, HSSFWorkbook workbook, Hashtable properties)
		{
			style.Alignment = (HorizontalAlignment)HSSFCellUtil.GetShort(properties, HSSFCellUtil.ALIGNMENT);
			style.BorderBottom = (CellBorderType)HSSFCellUtil.GetShort(properties, HSSFCellUtil.BORDER_BOTTOM);
			style.BorderLeft = (CellBorderType)HSSFCellUtil.GetShort(properties, HSSFCellUtil.BORDER_LEFT);
			style.BorderRight = (CellBorderType)HSSFCellUtil.GetShort(properties, HSSFCellUtil.BORDER_RIGHT);
			style.BorderTop = (CellBorderType)HSSFCellUtil.GetShort(properties, HSSFCellUtil.BORDER_TOP);
			style.BottomBorderColor = HSSFCellUtil.GetShort(properties, HSSFCellUtil.BOTTOM_BORDER_COLOR);
			style.DataFormat = HSSFCellUtil.GetShort(properties, HSSFCellUtil.DATA_FORMAT);
			style.FillBackgroundColor = HSSFCellUtil.GetShort(properties, HSSFCellUtil.FILL_BACKGROUND_COLOR);
			style.FillForegroundColor = HSSFCellUtil.GetShort(properties, HSSFCellUtil.FILL_FOREGROUND_COLOR);
			style.FillPattern = (FillPatternType)HSSFCellUtil.GetShort(properties, HSSFCellUtil.FILL_PATTERN);
			style.SetFont(workbook.GetFontAt(HSSFCellUtil.GetShort(properties, HSSFCellUtil.FONT)));
			style.IsHidden = HSSFCellUtil.GetBoolean(properties, HSSFCellUtil.HIDDEN);
			style.Indention = HSSFCellUtil.GetShort(properties, HSSFCellUtil.INDENTION);
			style.LeftBorderColor = HSSFCellUtil.GetShort(properties, HSSFCellUtil.LEFT_BORDER_COLOR);
			style.IsLocked = HSSFCellUtil.GetBoolean(properties, HSSFCellUtil.LOCKED);
			style.RightBorderColor = HSSFCellUtil.GetShort(properties, HSSFCellUtil.RIGHT_BORDER_COLOR);
			style.Rotation = HSSFCellUtil.GetShort(properties, HSSFCellUtil.ROTATION);
			style.TopBorderColor = HSSFCellUtil.GetShort(properties, HSSFCellUtil.TOP_BORDER_COLOR);
			style.VerticalAlignment = (VerticalAlignment)HSSFCellUtil.GetShort(properties, HSSFCellUtil.VERTICAL_ALIGNMENT);
			style.WrapText = HSSFCellUtil.GetBoolean(properties, HSSFCellUtil.WRAP_TEXT);
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x00061FE4 File Offset: 0x000601E4
		private static short GetShort(Hashtable properties, string name)
		{
			object obj = properties[name];
			if (obj is short)
			{
				return (short)obj;
			}
			return 0;
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x0006200C File Offset: 0x0006020C
		private static bool GetBoolean(Hashtable properties, string name)
		{
			object obj = properties[name];
			return obj is bool && (bool)obj;
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x00062031 File Offset: 0x00060231
		private static void PutShort(Hashtable properties, string name, short value)
		{
			properties[name] = value;
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x00062040 File Offset: 0x00060240
		private static void PutBoolean(Hashtable properties, string name, bool value)
		{
			properties[name] = value;
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x00062050 File Offset: 0x00060250
		public static Cell TranslateUnicodeValues(Cell cell)
		{
			string text = cell.RichStringCellValue.String;
			bool flag = false;
			string text2 = text.ToLower();
			for (int i = 0; i < HSSFCellUtil.unicodeMappings.Length; i++)
			{
				HSSFCellUtil.UnicodeMapping unicodeMapping = HSSFCellUtil.unicodeMappings[i];
				string entityName = unicodeMapping.entityName;
				if (text2.IndexOf(entityName) != -1)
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

		// Token: 0x06002167 RID: 8551 RVA: 0x000620C3 File Offset: 0x000602C3
		private static HSSFCellUtil.UnicodeMapping um(string entityName, string resolvedValue)
		{
			return new HSSFCellUtil.UnicodeMapping(entityName, resolvedValue);
		}

		// Token: 0x04000FD4 RID: 4052
		public static string ALIGNMENT = "alignment";

		// Token: 0x04000FD5 RID: 4053
		public static string BORDER_BOTTOM = "borderBottom";

		// Token: 0x04000FD6 RID: 4054
		public static string BORDER_LEFT = "borderLeft";

		// Token: 0x04000FD7 RID: 4055
		public static string BORDER_RIGHT = "borderRight";

		// Token: 0x04000FD8 RID: 4056
		public static string BORDER_TOP = "borderTop";

		// Token: 0x04000FD9 RID: 4057
		public static string BOTTOM_BORDER_COLOR = "bottomBorderColor";

		// Token: 0x04000FDA RID: 4058
		public static string DATA_FORMAT = "dataFormat";

		// Token: 0x04000FDB RID: 4059
		public static string FILL_BACKGROUND_COLOR = "fillBackgroundColor";

		// Token: 0x04000FDC RID: 4060
		public static string FILL_FOREGROUND_COLOR = "fillForegroundColor";

		// Token: 0x04000FDD RID: 4061
		public static string FILL_PATTERN = "fillPattern";

		// Token: 0x04000FDE RID: 4062
		public static string FONT = "font";

		// Token: 0x04000FDF RID: 4063
		public static string HIDDEN = "hidden";

		// Token: 0x04000FE0 RID: 4064
		public static string INDENTION = "indention";

		// Token: 0x04000FE1 RID: 4065
		public static string LEFT_BORDER_COLOR = "leftBorderColor";

		// Token: 0x04000FE2 RID: 4066
		public static string LOCKED = "locked";

		// Token: 0x04000FE3 RID: 4067
		public static string RIGHT_BORDER_COLOR = "rightBorderColor";

		// Token: 0x04000FE4 RID: 4068
		public static string ROTATION = "rotation";

		// Token: 0x04000FE5 RID: 4069
		public static string TOP_BORDER_COLOR = "topBorderColor";

		// Token: 0x04000FE6 RID: 4070
		public static string VERTICAL_ALIGNMENT = "verticalAlignment";

		// Token: 0x04000FE7 RID: 4071
		public static string WRAP_TEXT = "wrapText";

		// Token: 0x04000FE8 RID: 4072
		private static HSSFCellUtil.UnicodeMapping[] unicodeMappings = new HSSFCellUtil.UnicodeMapping[15];

		// Token: 0x02000384 RID: 900
		private class UnicodeMapping
		{
			// Token: 0x06002168 RID: 8552 RVA: 0x000620CC File Offset: 0x000602CC
			public UnicodeMapping(string pEntityName, string pResolvedValue)
			{
				this.entityName = "&" + pEntityName + ";";
				this.resolvedValue = pResolvedValue;
			}

			// Token: 0x04000FE9 RID: 4073
			public string entityName;

			// Token: 0x04000FEA RID: 4074
			public string resolvedValue;
		}
	}
}
