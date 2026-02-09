using System;

namespace NPOI.SS.Util
{
	// Token: 0x02000569 RID: 1385
	[Obsolete]
	public class Region
	{
		// Token: 0x06002E5D RID: 11869 RVA: 0x00094017 File Offset: 0x00092217
		public Region()
		{
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x0009401F File Offset: 0x0009221F
		public Region(int rowFrom, int colFrom, int rowTo, int colTo)
		{
			this.rowFrom = rowFrom;
			this.rowTo = rowTo;
			this.colFrom = colFrom;
			this.colTo = colTo;
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x00094044 File Offset: 0x00092244
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x0009404C File Offset: 0x0009224C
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

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x00094055 File Offset: 0x00092255
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x0009405D File Offset: 0x0009225D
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

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06002E63 RID: 11875 RVA: 0x00094066 File Offset: 0x00092266
		// (set) Token: 0x06002E64 RID: 11876 RVA: 0x0009406E File Offset: 0x0009226E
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

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x00094077 File Offset: 0x00092277
		// (set) Token: 0x06002E66 RID: 11878 RVA: 0x0009407F File Offset: 0x0009227F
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

		// Token: 0x06002E67 RID: 11879 RVA: 0x00094088 File Offset: 0x00092288
		private static Region ConvertToRegion(CellRangeAddress cr)
		{
			return new Region(cr.FirstRow, cr.FirstColumn, cr.LastRow, cr.LastColumn);
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000940A8 File Offset: 0x000922A8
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

		// Token: 0x06002E69 RID: 11881 RVA: 0x000940E4 File Offset: 0x000922E4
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

		// Token: 0x06002E6A RID: 11882 RVA: 0x0009411F File Offset: 0x0009231F
		public static CellRangeAddress ConvertToCellRangeAddress(Region r)
		{
			return new CellRangeAddress(r.RowFrom, r.RowTo, r.ColumnFrom, r.ColumnTo);
		}

		// Token: 0x0400175D RID: 5981
		private int rowFrom;

		// Token: 0x0400175E RID: 5982
		private int colFrom;

		// Token: 0x0400175F RID: 5983
		private int rowTo;

		// Token: 0x04001760 RID: 5984
		private int colTo;
	}
}
