using System;
using System.Collections;
using System.Text;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x02000409 RID: 1033
	public class FormulaUsedBlankCellSet
	{
		// Token: 0x06002809 RID: 10249 RVA: 0x0008214A File Offset: 0x0008034A
		public FormulaUsedBlankCellSet()
		{
			this._sheetGroupsByBookSheet = new Hashtable();
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x00082160 File Offset: 0x00080360
		public void AddCell(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			FormulaUsedBlankCellSet.BlankCellSheetGroup sheetGroup = this.GetSheetGroup(bookIndex, sheetIndex);
			sheetGroup.AddCell(rowIndex, columnIndex);
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x00082180 File Offset: 0x00080380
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

		// Token: 0x0600280C RID: 10252 RVA: 0x000821C0 File Offset: 0x000803C0
		public bool ContainsCell(BookSheetKey key, int rowIndex, int columnIndex)
		{
			FormulaUsedBlankCellSet.BlankCellSheetGroup blankCellSheetGroup = (FormulaUsedBlankCellSet.BlankCellSheetGroup)this._sheetGroupsByBookSheet[key];
			return blankCellSheetGroup != null && blankCellSheetGroup.ContainsCell(rowIndex, columnIndex);
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x000821EC File Offset: 0x000803EC
		public bool IsEmpty
		{
			get
			{
				return this._sheetGroupsByBookSheet.Count == 0;
			}
		}

		// Token: 0x04001337 RID: 4919
		private Hashtable _sheetGroupsByBookSheet;

		// Token: 0x0200040A RID: 1034
		private class BlankCellSheetGroup
		{
			// Token: 0x0600280E RID: 10254 RVA: 0x000821FC File Offset: 0x000803FC
			public BlankCellSheetGroup()
			{
				this._rectangleGroups = new ArrayList();
				this._currentRowIndex = -1;
			}

			// Token: 0x0600280F RID: 10255 RVA: 0x00082218 File Offset: 0x00080418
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

			// Token: 0x06002810 RID: 10256 RVA: 0x000822EC File Offset: 0x000804EC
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

			// Token: 0x04001338 RID: 4920
			private IList _rectangleGroups;

			// Token: 0x04001339 RID: 4921
			private int _currentRowIndex;

			// Token: 0x0400133A RID: 4922
			private int _firstColumnIndex;

			// Token: 0x0400133B RID: 4923
			private int _lastColumnIndex;

			// Token: 0x0400133C RID: 4924
			private FormulaUsedBlankCellSet.BlankCellRectangleGroup _currentRectangleGroup;
		}

		// Token: 0x0200040B RID: 1035
		private class BlankCellRectangleGroup
		{
			// Token: 0x06002811 RID: 10257 RVA: 0x0008236F File Offset: 0x0008056F
			public BlankCellRectangleGroup(int firstRowIndex, int firstColumnIndex, int lastColumnIndex)
			{
				this._firstRowIndex = firstRowIndex;
				this._firstColumnIndex = firstColumnIndex;
				this._lastColumnIndex = lastColumnIndex;
				this._lastRowIndex = firstRowIndex;
			}

			// Token: 0x06002812 RID: 10258 RVA: 0x00082393 File Offset: 0x00080593
			public bool ContainsCell(int rowIndex, int columnIndex)
			{
				return columnIndex >= this._firstColumnIndex && columnIndex <= this._lastColumnIndex && rowIndex >= this._firstRowIndex && rowIndex <= this._lastRowIndex;
			}

			// Token: 0x06002813 RID: 10259 RVA: 0x000823C2 File Offset: 0x000805C2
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

			// Token: 0x06002814 RID: 10260 RVA: 0x000823F0 File Offset: 0x000805F0
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				CellReference cellReference = new CellReference(this._firstRowIndex, this._firstColumnIndex, false, false);
				CellReference cellReference2 = new CellReference(this._lastRowIndex, this._lastColumnIndex, false, false);
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append(" [").Append(cellReference.FormatAsString()).Append(':').Append(cellReference2.FormatAsString()).Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x0400133D RID: 4925
			private int _firstRowIndex;

			// Token: 0x0400133E RID: 4926
			private int _firstColumnIndex;

			// Token: 0x0400133F RID: 4927
			private int _lastColumnIndex;

			// Token: 0x04001340 RID: 4928
			private int _lastRowIndex;
		}
	}
}
