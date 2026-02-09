using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util.CellWalk
{
	// Token: 0x02000558 RID: 1368
	public class CellWalk
	{
		// Token: 0x06002DF5 RID: 11765 RVA: 0x00092CB1 File Offset: 0x00090EB1
		public CellWalk(ISheet sheet, CellRangeAddress range)
		{
			this.sheet = sheet;
			this.range = range;
			this.traverseEmptyCells = false;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x00092CCE File Offset: 0x00090ECE
		public bool IsTraverseEmptyCells()
		{
			return this.traverseEmptyCells;
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x00092CD6 File Offset: 0x00090ED6
		public void SetTraverseEmptyCells(bool traverseEmptyCells)
		{
			this.traverseEmptyCells = traverseEmptyCells;
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x00092CE0 File Offset: 0x00090EE0
		public void Traverse(ICellHandler handler)
		{
			int firstRow = this.range.FirstRow;
			int lastRow = this.range.LastRow;
			int firstColumn = this.range.FirstColumn;
			int lastColumn = this.range.LastColumn;
			int num = lastColumn - firstColumn + 1;
			CellWalk.SimpleCellWalkContext simpleCellWalkContext = new CellWalk.SimpleCellWalkContext();
			simpleCellWalkContext.rowNumber = firstRow;
			while (simpleCellWalkContext.rowNumber <= lastRow)
			{
				IRow row = this.sheet.GetRow(simpleCellWalkContext.rowNumber);
				if (row != null)
				{
					simpleCellWalkContext.colNumber = firstColumn;
					while (simpleCellWalkContext.colNumber <= lastColumn)
					{
						ICell cell = row.GetCell(simpleCellWalkContext.colNumber);
						if (cell != null && (!this.IsEmpty(cell) || this.traverseEmptyCells))
						{
							simpleCellWalkContext.ordinalNumber = (long)((simpleCellWalkContext.rowNumber - firstRow) * num + (simpleCellWalkContext.colNumber - firstColumn + 1));
							handler.OnCell(cell, simpleCellWalkContext);
						}
						simpleCellWalkContext.colNumber++;
					}
				}
				simpleCellWalkContext.rowNumber++;
			}
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x00092DE5 File Offset: 0x00090FE5
		private bool IsEmpty(ICell cell)
		{
			return cell.CellType == CellType.Blank;
		}

		// Token: 0x04001720 RID: 5920
		private ISheet sheet;

		// Token: 0x04001721 RID: 5921
		private CellRangeAddress range;

		// Token: 0x04001722 RID: 5922
		private bool traverseEmptyCells;

		// Token: 0x0200055A RID: 1370
		private class SimpleCellWalkContext : ICellWalkContext
		{
			// Token: 0x17000CD5 RID: 3285
			// (get) Token: 0x06002DFD RID: 11773 RVA: 0x00092DF0 File Offset: 0x00090FF0
			public long OrdinalNumber
			{
				get
				{
					return this.ordinalNumber;
				}
			}

			// Token: 0x17000CD6 RID: 3286
			// (get) Token: 0x06002DFE RID: 11774 RVA: 0x00092DF8 File Offset: 0x00090FF8
			public int RowNumber
			{
				get
				{
					return this.rowNumber;
				}
			}

			// Token: 0x17000CD7 RID: 3287
			// (get) Token: 0x06002DFF RID: 11775 RVA: 0x00092E00 File Offset: 0x00091000
			public int ColumnNumber
			{
				get
				{
					return this.colNumber;
				}
			}

			// Token: 0x04001723 RID: 5923
			public long ordinalNumber;

			// Token: 0x04001724 RID: 5924
			public int rowNumber;

			// Token: 0x04001725 RID: 5925
			public int colNumber;
		}
	}
}
