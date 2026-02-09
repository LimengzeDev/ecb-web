using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x0200056A RID: 1386
	public class RegionUtil
	{
		// Token: 0x06002E6B RID: 11883 RVA: 0x0009413E File Offset: 0x0009233E
		private RegionUtil()
		{
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x00094148 File Offset: 0x00092348
		public static void SetBorderLeft(int border, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int firstColumn = region.FirstColumn;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "borderLeft", border);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(CellUtil.GetRow(i, sheet), firstColumn);
			}
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x00094198 File Offset: 0x00092398
		public static void SetLeftBorderColor(int color, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int firstColumn = region.FirstColumn;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "leftBorderColor", color);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(CellUtil.GetRow(i, sheet), firstColumn);
			}
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000941E8 File Offset: 0x000923E8
		public static void SetBorderRight(int border, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "borderRight", border);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(CellUtil.GetRow(i, sheet), lastColumn);
			}
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x00094238 File Offset: 0x00092438
		public static void SetRightBorderColor(int color, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstRow = region.FirstRow;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "rightBorderColor", color);
			for (int i = firstRow; i <= lastRow; i++)
			{
				cellPropertySetter.SetProperty(CellUtil.GetRow(i, sheet), lastColumn);
			}
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x00094288 File Offset: 0x00092488
		public static void SetBorderBottom(int border, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int lastRow = region.LastRow;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "borderBottom", border);
			IRow row = CellUtil.GetRow(lastRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x000942DC File Offset: 0x000924DC
		public static void SetBottomBorderColor(int color, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int lastRow = region.LastRow;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "bottomBorderColor", color);
			IRow row = CellUtil.GetRow(lastRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x00094330 File Offset: 0x00092530
		public static void SetBorderTop(int border, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int firstRow = region.FirstRow;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "borderTop", border);
			IRow row = CellUtil.GetRow(firstRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x00094384 File Offset: 0x00092584
		public static void SetTopBorderColor(int color, CellRangeAddress region, ISheet sheet, IWorkbook workbook)
		{
			int firstColumn = region.FirstColumn;
			int lastColumn = region.LastColumn;
			int firstRow = region.FirstRow;
			RegionUtil.CellPropertySetter cellPropertySetter = new RegionUtil.CellPropertySetter(workbook, "topBorderColor", color);
			IRow row = CellUtil.GetRow(firstRow, sheet);
			for (int i = firstColumn; i <= lastColumn; i++)
			{
				cellPropertySetter.SetProperty(row, i);
			}
		}

		// Token: 0x0200056B RID: 1387
		private class CellPropertySetter
		{
			// Token: 0x06002E74 RID: 11892 RVA: 0x000943D6 File Offset: 0x000925D6
			public CellPropertySetter(IWorkbook workbook, string propertyName, int value)
			{
				this._workbook = workbook;
				this._propertyName = propertyName;
				this._propertyValue = (short)value;
			}

			// Token: 0x06002E75 RID: 11893 RVA: 0x000943F4 File Offset: 0x000925F4
			public void SetProperty(IRow row, int column)
			{
				ICell cell = CellUtil.GetCell(row, column);
				CellUtil.SetCellStyleProperty(cell, this._workbook, this._propertyName, this._propertyValue);
			}

			// Token: 0x04001761 RID: 5985
			private IWorkbook _workbook;

			// Token: 0x04001762 RID: 5986
			private string _propertyName;

			// Token: 0x04001763 RID: 5987
			private short _propertyValue;
		}
	}
}
