using System;
using System.Collections.Generic;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.SS.Formula.Eval.Forked
{
	// Token: 0x020002E5 RID: 741
	internal class ForkedEvaluationSheet : IEvaluationSheet
	{
		// Token: 0x06001C6B RID: 7275 RVA: 0x00063C4E File Offset: 0x00061E4E
		public ForkedEvaluationSheet(IEvaluationSheet masterSheet)
		{
			this._masterSheet = masterSheet;
			this._sharedCellsByRowCol = new Dictionary<ForkedEvaluationSheet.RowColKey, ForkedEvaluationCell>();
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x00063C68 File Offset: 0x00061E68
		public IEvaluationCell GetCell(int rowIndex, int columnIndex)
		{
			ForkedEvaluationSheet.RowColKey key = new ForkedEvaluationSheet.RowColKey(rowIndex, columnIndex);
			ForkedEvaluationCell forkedEvaluationCell = null;
			if (this._sharedCellsByRowCol.ContainsKey(key))
			{
				forkedEvaluationCell = this._sharedCellsByRowCol[key];
			}
			if (forkedEvaluationCell == null)
			{
				return this._masterSheet.GetCell(rowIndex, columnIndex);
			}
			return forkedEvaluationCell;
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00063CAC File Offset: 0x00061EAC
		public ForkedEvaluationCell GetOrCreateUpdatableCell(int rowIndex, int columnIndex)
		{
			ForkedEvaluationSheet.RowColKey key = new ForkedEvaluationSheet.RowColKey(rowIndex, columnIndex);
			ForkedEvaluationCell forkedEvaluationCell = null;
			if (this._sharedCellsByRowCol.ContainsKey(key))
			{
				forkedEvaluationCell = this._sharedCellsByRowCol[key];
			}
			if (forkedEvaluationCell == null)
			{
				IEvaluationCell cell = this._masterSheet.GetCell(rowIndex, columnIndex);
				if (cell == null)
				{
					CellReference cellReference = new CellReference(rowIndex, columnIndex);
					throw new InvalidOperationException("Underlying cell '" + cellReference.FormatAsString() + "' is missing in master sheet.");
				}
				forkedEvaluationCell = new ForkedEvaluationCell(this, cell);
				if (this._sharedCellsByRowCol.ContainsKey(key))
				{
					this._sharedCellsByRowCol[key] = forkedEvaluationCell;
				}
				else
				{
					this._sharedCellsByRowCol.Add(key, forkedEvaluationCell);
				}
			}
			return forkedEvaluationCell;
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x00063D48 File Offset: 0x00061F48
		public void CopyUpdatedCells(ISheet sheet)
		{
			ForkedEvaluationSheet.RowColKey[] array = new ForkedEvaluationSheet.RowColKey[this._sharedCellsByRowCol.Count];
			this._sharedCellsByRowCol.Keys.CopyTo(array, 0);
			Array.Sort<ForkedEvaluationSheet.RowColKey>(array);
			foreach (ForkedEvaluationSheet.RowColKey rowColKey in array)
			{
				IRow row = sheet.GetRow(rowColKey.RowIndex);
				if (row == null)
				{
					row = sheet.CreateRow(rowColKey.RowIndex);
				}
				ICell cell = row.GetCell(rowColKey.ColumnIndex);
				if (cell == null)
				{
					cell = row.CreateCell(rowColKey.ColumnIndex);
				}
				ForkedEvaluationCell forkedEvaluationCell = this._sharedCellsByRowCol[rowColKey];
				forkedEvaluationCell.CopyValue(cell);
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00063DE4 File Offset: 0x00061FE4
		public int GetSheetIndex(IEvaluationWorkbook mewb)
		{
			return mewb.GetSheetIndex(this._masterSheet);
		}

		// Token: 0x04001047 RID: 4167
		private IEvaluationSheet _masterSheet;

		// Token: 0x04001048 RID: 4168
		private Dictionary<ForkedEvaluationSheet.RowColKey, ForkedEvaluationCell> _sharedCellsByRowCol;

		// Token: 0x020002E6 RID: 742
		private class RowColKey : IComparable<ForkedEvaluationSheet.RowColKey>
		{
			// Token: 0x06001C70 RID: 7280 RVA: 0x00063DF2 File Offset: 0x00061FF2
			public RowColKey(int rowIndex, int columnIndex)
			{
				this._rowIndex = rowIndex;
				this._columnIndex = columnIndex;
			}

			// Token: 0x06001C71 RID: 7281 RVA: 0x00063E08 File Offset: 0x00062008
			public override bool Equals(object obj)
			{
				ForkedEvaluationSheet.RowColKey rowColKey = (ForkedEvaluationSheet.RowColKey)obj;
				return this._rowIndex == rowColKey._rowIndex && this._columnIndex == rowColKey._columnIndex;
			}

			// Token: 0x06001C72 RID: 7282 RVA: 0x00063E3A File Offset: 0x0006203A
			public override int GetHashCode()
			{
				return this._rowIndex ^ this._columnIndex;
			}

			// Token: 0x06001C73 RID: 7283 RVA: 0x00063E4C File Offset: 0x0006204C
			public int CompareTo(ForkedEvaluationSheet.RowColKey o)
			{
				int num = this._rowIndex - o._rowIndex;
				if (num != 0)
				{
					return num;
				}
				return this._columnIndex - o._columnIndex;
			}

			// Token: 0x1700085A RID: 2138
			// (get) Token: 0x06001C74 RID: 7284 RVA: 0x00063E79 File Offset: 0x00062079
			public int RowIndex
			{
				get
				{
					return this._rowIndex;
				}
			}

			// Token: 0x1700085B RID: 2139
			// (get) Token: 0x06001C75 RID: 7285 RVA: 0x00063E81 File Offset: 0x00062081
			public int ColumnIndex
			{
				get
				{
					return this._columnIndex;
				}
			}

			// Token: 0x04001049 RID: 4169
			private int _rowIndex;

			// Token: 0x0400104A RID: 4170
			private int _columnIndex;
		}
	}
}
