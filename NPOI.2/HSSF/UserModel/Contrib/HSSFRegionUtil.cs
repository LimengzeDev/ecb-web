using System;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel.Contrib
{
	// Token: 0x0200006D RID: 109
	public class HSSFRegionUtil
	{
		// Token: 0x06000365 RID: 869 RVA: 0x000086F3 File Offset: 0x000068F3
		private HSSFRegionUtil()
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x000086FB File Offset: 0x000068FB
		private static CellRangeAddress toCRA(Region region)
		{
			return Region.ConvertToCellRangeAddress(region);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00008704 File Offset: 0x00006904
		public static void SetBorderLeft(CellBorderType border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int firstColumn = region.FirstColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.BORDER_LEFT, (int)border);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), firstColumn);
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00008754 File Offset: 0x00006954
		public static void SetLeftBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int firstColumn = region.FirstColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.LEFT_BORDER_COLOR, color);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), firstColumn);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000087A4 File Offset: 0x000069A4
		public static void SetBorderRight(CellBorderType border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.BORDER_RIGHT, (int)border);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), lastColumn);
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000087F4 File Offset: 0x000069F4
		public static void SetRightBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.RIGHT_BORDER_COLOR, color);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), lastColumn);
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00008844 File Offset: 0x00006A44
		public static void SetBorderBottom(CellBorderType border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int lastRow = region.LastRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.BORDER_BOTTOM, (int)border);
			Row row = HSSFCellUtil.GetRow(lastRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00008898 File Offset: 0x00006A98
		public static void SetBottomBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int lastRow = region.LastRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.BOTTOM_BORDER_COLOR, color);
			Row row = HSSFCellUtil.GetRow(lastRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000088EC File Offset: 0x00006AEC
		public static void SetBorderTop(CellBorderType border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int firstRow = region.FirstRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.BORDER_TOP, (int)border);
			Row row = HSSFCellUtil.GetRow(firstRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00008940 File Offset: 0x00006B40
		public static void SetTopBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int firstRow = region.FirstRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, HSSFCellUtil.TOP_BORDER_COLOR, color);
			Row row = HSSFCellUtil.GetRow(firstRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x0200006E RID: 110
		private class CellPropertySetter
		{
			// Token: 0x0600036F RID: 879 RVA: 0x00008992 File Offset: 0x00006B92
			public CellPropertySetter(HSSFWorkbook workbook, string propertyName, int value)
			{
				this._workbook = workbook;
				this._propertyName = propertyName;
				this._propertyValue = (short)value;
			}

			// Token: 0x06000370 RID: 880 RVA: 0x000089B0 File Offset: 0x00006BB0
			public void SetProperty(Row row, int column)
			{
				Cell cell = HSSFCellUtil.GetCell(row, column);
				HSSFCellUtil.SetCellStyleProperty(cell, this._workbook, this._propertyName, this._propertyValue);
			}

			// Token: 0x04000196 RID: 406
			private HSSFWorkbook _workbook;

			// Token: 0x04000197 RID: 407
			private string _propertyName;

			// Token: 0x04000198 RID: 408
			private short _propertyValue;
		}
	}
}
