using System;

namespace NPOI.SS.Util
{
	// Token: 0x020000EA RID: 234
	public class Region
	{
		// Token: 0x06000806 RID: 2054 RVA: 0x000128E7 File Offset: 0x00010AE7
		public Region()
		{
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000128EF File Offset: 0x00010AEF
		public Region(int rowFrom, int colFrom, int rowTo, int colTo)
		{
			this.rowFrom = rowFrom;
			this.rowTo = rowTo;
			this.colFrom = colFrom;
			this.colTo = colTo;
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00012914 File Offset: 0x00010B14
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x0001291C File Offset: 0x00010B1C
		public int ColumnFrom
		{
			get
			{
				return this.colFrom;
			}
			set
			{
				this.colFrom = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00012925 File Offset: 0x00010B25
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x0001292D File Offset: 0x00010B2D
		public int RowFrom
		{
			get
			{
				return this.rowFrom;
			}
			set
			{
				this.rowFrom = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00012936 File Offset: 0x00010B36
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x0001293E File Offset: 0x00010B3E
		public int ColumnTo
		{
			get
			{
				return this.colTo;
			}
			set
			{
				this.colTo = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00012947 File Offset: 0x00010B47
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0001294F File Offset: 0x00010B4F
		public int RowTo
		{
			get
			{
				return this.rowTo;
			}
			set
			{
				this.rowTo = value;
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00012958 File Offset: 0x00010B58
		private static Region ConvertToRegion(CellRangeAddress cr)
		{
			return new Region(cr.FirstRow, cr.FirstColumn, cr.LastRow, cr.LastColumn);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00012978 File Offset: 0x00010B78
		public static Region[] ConvertCellRangesToRegions(CellRangeAddress[] cellRanges)
		{
			int num = cellRanges.Length;
			if (num < 1)
			{
				return new Region[0];
			}
			Region[] array = new Region[num];
			for (int num2 = 0; num2 != num; num2++)
			{
				array[num2] = Region.ConvertToRegion(cellRanges[num2]);
			}
			return array;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000129B4 File Offset: 0x00010BB4
		public static CellRangeAddress[] ConvertRegionsToCellRanges(Region[] regions)
		{
			int num = regions.Length;
			if (num < 1)
			{
				return new CellRangeAddress[0];
			}
			CellRangeAddress[] array = new CellRangeAddress[num];
			for (int num2 = 0; num2 != num; num2++)
			{
				array[num2] = Region.ConvertToCellRangeAddress(regions[num2]);
			}
			return array;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000129EF File Offset: 0x00010BEF
		public static CellRangeAddress ConvertToCellRangeAddress(Region r)
		{
			return new CellRangeAddress(r.RowFrom, r.RowTo, r.ColumnFrom, r.ColumnTo);
		}

		// Token: 0x04000347 RID: 839
		private int rowFrom;

		// Token: 0x04000348 RID: 840
		private int colFrom;

		// Token: 0x04000349 RID: 841
		private int rowTo;

		// Token: 0x0400034A RID: 842
		private int colTo;
	}
}
