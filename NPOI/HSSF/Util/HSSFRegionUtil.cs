using System;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.Util
{
	// Token: 0x02000337 RID: 823
	public class HSSFRegionUtil
	{
		// Token: 0x06001F06 RID: 7942 RVA: 0x0006BF5E File Offset: 0x0006A15E
		private HSSFRegionUtil()
		{
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0006BF66 File Offset: 0x0006A166
		[Obsolete]
		private static CellRangeAddress toCRA(Region region)
		{
			return Region.ConvertToCellRangeAddress(region);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0006BF70 File Offset: 0x0006A170
		public static void SetBorderLeft(BorderStyle border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int firstColumn = region.FirstColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "borderLeft", (int)border);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), firstColumn);
			}
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x0006BFC0 File Offset: 0x0006A1C0
		public static void SetLeftBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int firstColumn = region.FirstColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "leftBorderColor", color);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), firstColumn);
			}
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x0006C010 File Offset: 0x0006A210
		public static void SetBorderRight(BorderStyle border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "borderRight", (int)border);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), lastColumn);
			}
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x0006C060 File Offset: 0x0006A260
		public static void SetRightBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "rightBorderColor", color);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(HSSFCellUtil.GetRow(i, sheet), lastColumn);
			}
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x0006C0B0 File Offset: 0x0006A2B0
		public static void SetBorderBottom(BorderStyle border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int lastRow = region.LastRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "borderBottom", (int)border);
			IRow row = HSSFCellUtil.GetRow(lastRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x0006C104 File Offset: 0x0006A304
		public static void SetBottomBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int lastRow = region.LastRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "bottomBorderColor", color);
			IRow row = HSSFCellUtil.GetRow(lastRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x0006C158 File Offset: 0x0006A358
		public static void SetBorderTop(BorderStyle border, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int firstRow = region.FirstRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "borderTop", (int)border);
			IRow row = HSSFCellUtil.GetRow(firstRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x0006C1AC File Offset: 0x0006A3AC
		public static void SetTopBorderColor(int color, CellRangeAddress region, HSSFSheet sheet, HSSFWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int firstRow = region.FirstRow;
			HSSFRegionUtil.CellPropertySetter cellPropertySetter = new HSSFRegionUtil.CellPropertySetter(workbook, "topBorderColor", color);
			IRow row = HSSFCellUtil.GetRow(firstRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x02000338 RID: 824
		private class CellPropertySetter
		{
			// Token: 0x06001F10 RID: 7952 RVA: 0x0006C1FE File Offset: 0x0006A3FE
			public CellPropertySetter(HSSFWorkbook workbook, string propertyName, int value)
			{
				this._workbook = workbook;
				this._propertyName = propertyName;
				this._propertyValue = (short)value;
			}

			// Token: 0x06001F11 RID: 7953 RVA: 0x0006C21C File Offset: 0x0006A41C
			public void SetProperty(IRow row, int column)
			{
				ICell cell = HSSFCellUtil.GetCell(row, column);
				HSSFCellUtil.SetCellStyleProperty(cell, this._workbook, this._propertyName, this._propertyValue);
			}

			// Token: 0x04001149 RID: 4425
			private HSSFWorkbook _workbook;

			// Token: 0x0400114A RID: 4426
			private string _propertyName;

			// Token: 0x0400114B RID: 4427
			private short _propertyValue;
		}
	}
}
