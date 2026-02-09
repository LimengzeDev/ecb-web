using System;
using System.IO;
using System.Text;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace NPOI.SS.Converter
{
	// Token: 0x0200000E RID: 14
	public class ExcelToHtmlUtils
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00004C18 File Offset: 0x00002E18
		public static void AppendAlign(StringBuilder style, HorizontalAlignment alignment)
		{
			switch (alignment)
			{
			case HorizontalAlignment.GENERAL:
			case HorizontalAlignment.FILL:
				break;
			case HorizontalAlignment.LEFT:
				style.Append("text-align: left; ");
				return;
			case HorizontalAlignment.CENTER:
				style.Append("text-align: center; ");
				return;
			case HorizontalAlignment.RIGHT:
				style.Append("text-align: right; ");
				break;
			case HorizontalAlignment.JUSTIFY:
				style.Append("text-align: justify; ");
				return;
			case HorizontalAlignment.CENTER_SELECTION:
				style.Append("text-align: center; ");
				return;
			default:
				return;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004C8C File Offset: 0x00002E8C
		public static CellRangeAddress[][] BuildMergedRangesMap(ISheet sheet)
		{
			CellRangeAddress[][] array = new CellRangeAddress[1][];
			for (int i = 0; i < sheet.NumMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = sheet.GetMergedRegion(i);
				int num = mergedRegion.LastRow + 1;
				if (array.Length < num)
				{
					CellRangeAddress[][] array2 = new CellRangeAddress[num][];
					Array.Copy(array, 0, array2, 0, array.Length);
					array = array2;
				}
				for (int j = mergedRegion.FirstRow; j <= mergedRegion.LastRow; j++)
				{
					int num2 = mergedRegion.LastColumn + 1;
					CellRangeAddress[] array3 = array[j];
					if (array3 == null)
					{
						array3 = new CellRangeAddress[num2];
						array[j] = array3;
					}
					else
					{
						int num3 = array3.Length;
						if (num3 < num2)
						{
							CellRangeAddress[] array4 = new CellRangeAddress[num2];
							Array.Copy(array3, 0, array4, 0, num3);
							array[j] = array4;
							array3 = array4;
						}
					}
					for (int k = mergedRegion.FirstColumn; k < mergedRegion.LastColumn + 1; k++)
					{
						array3[k] = mergedRegion;
					}
				}
			}
			return array;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004D78 File Offset: 0x00002F78
		public static string GetBorderStyle(BorderStyle xlsBorder)
		{
			switch (xlsBorder)
			{
			case BorderStyle.NONE:
				return "none";
			case BorderStyle.DASHED:
			case BorderStyle.MEDIUM_DASHED:
				return "dashed";
			case BorderStyle.HAIR:
			case BorderStyle.DOTTED:
			case BorderStyle.DASH_DOT:
			case BorderStyle.MEDIUM_DASH_DOT:
			case BorderStyle.DASH_DOT_DOT:
			case BorderStyle.MEDIUM_DASH_DOT_DOTC:
			case BorderStyle.SLANTED_DASH_DOT:
				return "dotted";
			case BorderStyle.DOUBLE:
				return "double";
			}
			return "solid";
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004DF0 File Offset: 0x00002FF0
		public static string GetBorderWidth(BorderStyle xlsBorder)
		{
			string result;
			if (xlsBorder != BorderStyle.THICK)
			{
				switch (xlsBorder)
				{
				case BorderStyle.MEDIUM_DASHED:
				case BorderStyle.MEDIUM_DASH_DOT:
				case BorderStyle.MEDIUM_DASH_DOT_DOTC:
					return "2pt";
				}
				result = "thin";
			}
			else
			{
				result = "thick";
			}
			return result;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004E38 File Offset: 0x00003038
		public static string GetColor(XSSFColor color)
		{
			StringBuilder stringBuilder = new StringBuilder(7);
			stringBuilder.Append('#');
			byte[] rgb = color.RGB;
			foreach (byte b in rgb)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			string text = stringBuilder.ToString();
			if (text.Equals("#ffffff"))
			{
				return "white";
			}
			if (text.Equals("#c0c0c0"))
			{
				return "silver";
			}
			if (text.Equals("#808080"))
			{
				return "gray";
			}
			if (text.Equals("#000000"))
			{
				return "black";
			}
			return text;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004EE0 File Offset: 0x000030E0
		public static string GetColor(HSSFColor color)
		{
			StringBuilder stringBuilder = new StringBuilder(7);
			stringBuilder.Append('#');
			foreach (byte b in color.RGB)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			string text = stringBuilder.ToString();
			if (text.Equals("#ffffff"))
			{
				return "white";
			}
			if (text.Equals("#c0c0c0"))
			{
				return "silver";
			}
			if (text.Equals("#808080"))
			{
				return "gray";
			}
			if (text.Equals("#000000"))
			{
				return "black";
			}
			return text;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004F84 File Offset: 0x00003184
		public static int GetColumnWidthInPx(int widthUnits)
		{
			int num = widthUnits / 256 * 7;
			int num2 = widthUnits % 256;
			return num + (int)Math.Round((double)((float)num2 / 36.57143f));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004FB8 File Offset: 0x000031B8
		public static CellRangeAddress GetMergedRange(CellRangeAddress[][] mergedRanges, int rowNumber, int columnNumber)
		{
			CellRangeAddress[] array = (rowNumber < mergedRanges.Length) ? mergedRanges[rowNumber] : null;
			return (array != null && columnNumber < array.Length) ? array[columnNumber] : null;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004FE4 File Offset: 0x000031E4
		public static HSSFWorkbook LoadXls(string xlsFile)
		{
			FileStream fileStream = File.Open(xlsFile, FileMode.Open);
			HSSFWorkbook result;
			try
			{
				result = new HSSFWorkbook(fileStream);
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
				fileStream = null;
			}
			return result;
		}

		// Token: 0x0400002B RID: 43
		private const short EXCEL_COLUMN_WIDTH_FACTOR = 256;

		// Token: 0x0400002C RID: 44
		private const int UNIT_OFFSET_LENGTH = 7;
	}
}
