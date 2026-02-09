using System;
using System.Collections;
using System.Text;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x02000318 RID: 792
	public class FormulaUsedBlankCellSet
	{
		// Token: 0x06001D3E RID: 7486 RVA: 0x000536AA File Offset: 0x000518AA
		public FormulaUsedBlankCellSet()
		{
			this._sheetGroupsByBookSheet = new Hashtable();
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000536C0 File Offset: 0x000518C0
		public void AddCell(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			FormulaUsedBlankCellSet.BlankCellSheetGroup sheetGroup = this.GetSheetGroup(bookIndex, sheetIndex);
			sheetGroup.AddCell(rowIndex, columnIndex);
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000536E0 File Offset: 0x000518E0
		private FormulaUsedBlankCellSet.BlankCellSheetGroup GetSheetGroup(int bookIndex, int sheetIndex)
		{
			BookSheetKey key = new BookSheetKey(bookIndex, sheetIndex);
			FormulaUsedBlankCellSet.BlankCellSheetGroup blankCellSheetGroup = (FormulaUsedBlankCellSet.BlankCellSheetGroup)this._sheetGroupsByBookSheet[key];
			if (blankCellSheetGroup == null)
			{
				blankCellSheetGroup = new FormulaUsedBlankCellSet.BlankCellSheetGroup();
				this._sheetGroupsByBookSheet[key] = blankCellSheetGroup;
			}
			return blankCellSheetGroup;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00053720 File Offset: 0x00051920
		public bool ContainsCell(BookSheetKey key, int rowIndex, int columnIndex)
		{
			FormulaUsedBlankCellSet.BlankCellSheetGroup blankCellSheetGroup = (FormulaUsedBlankCellSet.BlankCellSheetGroup)this._sheetGroupsByBookSheet[key];
			return blankCellSheetGroup != null && blankCellSheetGroup.ContainsCell(rowIndex, columnIndex);
		}

		// Token: 0x04000DED RID: 3565
		private Hashtable _sheetGroupsByBookSheet;

		// Token: 0x02000319 RID: 793
		private class BlankCellSheetGroup
		{
			// Token: 0x06001D42 RID: 7490 RVA: 0x0005374C File Offset: 0x0005194C
			public BlankCellSheetGroup()
			{
				this._rectangleGroups = new ArrayList();
				this._currentRowIndex = -1;
			}

			// Token: 0x06001D43 RID: 7491 RVA: 0x00053768 File Offset: 0x00051968
			public void AddCell(int rowIndex, int columnIndex)
			{
				if (this._currentRowIndex == -1)
				{
					this._currentRowIndex = rowIndex;
					this._firstColumnIndex = columnIndex;
					this._lastColumnIndex = columnIndex;
					return;
				}
				if (this._currentRowIndex == rowIndex && this._lastColumnIndex + 1 == columnIndex)
				{
					this._lastColumnIndex = columnIndex;
					return;
				}
				if (this._currentRectangleGroup == null)
				{
					this._currentRectangleGroup = new FormulaUsedBlankCellSet.BlankCellRectangleGroup(this._currentRowIndex, this._firstColumnIndex, this._lastColumnIndex);
				}
				else if (!this._currentRectangleGroup.AcceptRow(this._currentRowIndex, this._firstColumnIndex, this._lastColumnIndex))
				{
					this._rectangleGroups.Add(this._currentRectangleGroup);
					this._currentRectangleGroup = new FormulaUsedBlankCellSet.BlankCellRectangleGroup(this._currentRowIndex, this._firstColumnIndex, this._lastColumnIndex);
				}
				this._currentRowIndex = rowIndex;
				this._firstColumnIndex = columnIndex;
				this._lastColumnIndex = columnIndex;
			}

			// Token: 0x06001D44 RID: 7492 RVA: 0x0005383C File Offset: 0x00051A3C
			public bool ContainsCell(int rowIndex, int columnIndex)
			{
				for (int i = this._rectangleGroups.Count - 1; i >= 0; i--)
				{
					FormulaUsedBlankCellSet.BlankCellRectangleGroup blankCellRectangleGroup = (FormulaUsedBlankCellSet.BlankCellRectangleGroup)this._rectangleGroups[i];
					if (blankCellRectangleGroup.ContainsCell(rowIndex, columnIndex))
					{
						return true;
					}
				}
				return (this._currentRectangleGroup != null && this._currentRectangleGroup.ContainsCell(rowIndex, columnIndex)) || (this._currentRowIndex != -1 && this._currentRowIndex == rowIndex && this._firstColumnIndex <= columnIndex && columnIndex <= this._lastColumnIndex);
			}

			// Token: 0x04000DEE RID: 3566
			private IList _rectangleGroups;

			// Token: 0x04000DEF RID: 3567
			private int _currentRowIndex;

			// Token: 0x04000DF0 RID: 3568
			private int _firstColumnIndex;

			// Token: 0x04000DF1 RID: 3569
			private int _lastColumnIndex;

			// Token: 0x04000DF2 RID: 3570
			private FormulaUsedBlankCellSet.BlankCellRectangleGroup _currentRectangleGroup;
		}

		// Token: 0x0200031A RID: 794
		private class BlankCellRectangleGroup
		{
			// Token: 0x06001D45 RID: 7493 RVA: 0x000538BF File Offset: 0x00051ABF
			public BlankCellRectangleGroup(int firstRowIndex, int firstColumnIndex, int lastColumnIndex)
			{
				this._firstRowIndex = firstRowIndex;
				this._firstColumnIndex = firstColumnIndex;
				this._lastColumnIndex = lastColumnIndex;
				this._lastRowIndex = firstRowIndex;
			}

			// Token: 0x06001D46 RID: 7494 RVA: 0x000538E3 File Offset: 0x00051AE3
			public bool ContainsCell(int rowIndex, int columnIndex)
			{
				return columnIndex >= this._firstColumnIndex && columnIndex <= this._lastColumnIndex && rowIndex >= this._firstRowIndex && rowIndex <= this._lastRowIndex;
			}

			// Token: 0x06001D47 RID: 7495 RVA: 0x00053912 File Offset: 0x00051B12
			public bool AcceptRow(int rowIndex, int firstColumnIndex, int lastColumnIndex)
			{
				if (firstColumnIndex != this._firstColumnIndex)
				{
					return false;
				}
				if (lastColumnIndex != this._lastColumnIndex)
				{
					return false;
				}
				if (rowIndex != this._lastRowIndex + 1)
				{
					return false;
				}
				this._lastRowIndex = rowIndex;
				return true;
			}

			// Token: 0x06001D48 RID: 7496 RVA: 0x00053940 File Offset: 0x00051B40
			public new string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				CellReference cellReference = new CellReference(this._firstRowIndex, this._firstColumnIndex, false, false);
				CellReference cellReference2 = new CellReference(this._lastRowIndex, this._lastColumnIndex, false, false);
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append(" [").Append(cellReference.FormatAsString()).Append(':').Append(cellReference2.FormatAsString()).Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04000DF3 RID: 3571
			private int _firstRowIndex;

			// Token: 0x04000DF4 RID: 3572
			private int _firstColumnIndex;

			// Token: 0x04000DF5 RID: 3573
			private int _lastColumnIndex;

			// Token: 0x04000DF6 RID: 3574
			private int _lastRowIndex;
		}
	}
}
