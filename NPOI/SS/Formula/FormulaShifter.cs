using System;
using System.Text;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x020004ED RID: 1261
	public class FormulaShifter
	{
		// Token: 0x06002BA9 RID: 11177 RVA: 0x0008CC90 File Offset: 0x0008AE90
		private FormulaShifter(int externSheetIndex, string sheetName, int firstMovedIndex, int lastMovedIndex, int amountToMove)
		{
			if (amountToMove == 0)
			{
				throw new ArgumentException("amountToMove must not be zero");
			}
			if (firstMovedIndex > lastMovedIndex)
			{
				throw new ArgumentException("firstMovedIndex, lastMovedIndex out of order");
			}
			this._externSheetIndex = externSheetIndex;
			this._sheetName = sheetName;
			this._firstMovedIndex = firstMovedIndex;
			this._lastMovedIndex = lastMovedIndex;
			this._amountToMove = amountToMove;
			this._mode = FormulaShifter.ShiftMode.Row;
			this._srcSheetIndex = (this._dstSheetIndex = -1);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x0008CD00 File Offset: 0x0008AF00
		private FormulaShifter(int srcSheetIndex, int dstSheetIndex)
		{
			this._externSheetIndex = (this._firstMovedIndex = (this._lastMovedIndex = (this._amountToMove = -1)));
			this._sheetName = null;
			this._srcSheetIndex = srcSheetIndex;
			this._dstSheetIndex = dstSheetIndex;
			this._mode = FormulaShifter.ShiftMode.Sheet;
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x0008CD51 File Offset: 0x0008AF51
		public static FormulaShifter CreateForRowShift(int externSheetIndex, string sheetName, int firstMovedRowIndex, int lastMovedRowIndex, int numberOfRowsToMove)
		{
			return new FormulaShifter(externSheetIndex, sheetName, firstMovedRowIndex, lastMovedRowIndex, numberOfRowsToMove);
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x0008CD5E File Offset: 0x0008AF5E
		public static FormulaShifter CreateForSheetShift(int srcSheetIndex, int dstSheetIndex)
		{
			return new FormulaShifter(srcSheetIndex, dstSheetIndex);
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x0008CD68 File Offset: 0x0008AF68
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append(this._firstMovedIndex);
			stringBuilder.Append(this._lastMovedIndex);
			stringBuilder.Append(this._amountToMove);
			return stringBuilder.ToString();
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x0008CDC8 File Offset: 0x0008AFC8
		public bool AdjustFormula(Ptg[] ptgs, int currentExternSheetIx)
		{
			bool result = false;
			for (int i = 0; i < ptgs.Length; i++)
			{
				Ptg ptg = this.AdjustPtg(ptgs[i], currentExternSheetIx);
				if (ptg != null)
				{
					result = true;
					ptgs[i] = ptg;
				}
			}
			return result;
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x0008CDFC File Offset: 0x0008AFFC
		private Ptg AdjustPtg(Ptg ptg, int currentExternSheetIx)
		{
			switch (this._mode)
			{
			case FormulaShifter.ShiftMode.Row:
				return this.AdjustPtgDueToRowMove(ptg, currentExternSheetIx);
			case FormulaShifter.ShiftMode.Sheet:
				return this.AdjustPtgDueToShiftMove(ptg);
			default:
				throw new InvalidOperationException("Unsupported shift mode: " + this._mode);
			}
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x0008CE4C File Offset: 0x0008B04C
		private Ptg AdjustPtgDueToRowMove(Ptg ptg, int currentExternSheetIx)
		{
			if (ptg is RefPtg)
			{
				if (currentExternSheetIx != this._externSheetIndex)
				{
					return null;
				}
				RefPtg rptg = (RefPtg)ptg;
				return this.RowMoveRefPtg(rptg);
			}
			else if (ptg is Ref3DPtg)
			{
				Ref3DPtg ref3DPtg = (Ref3DPtg)ptg;
				if (this._externSheetIndex != ref3DPtg.ExternSheetIndex)
				{
					return null;
				}
				return this.RowMoveRefPtg(ref3DPtg);
			}
			else if (ptg is Ref3DPxg)
			{
				Ref3DPxg ref3DPxg = (Ref3DPxg)ptg;
				if (ref3DPxg.ExternalWorkbookNumber > 0 || !this._sheetName.Equals(ref3DPxg.SheetName))
				{
					return null;
				}
				return this.RowMoveRefPtg(ref3DPxg);
			}
			else if (ptg is Area2DPtgBase)
			{
				if (currentExternSheetIx != this._externSheetIndex)
				{
					return ptg;
				}
				return this.RowMoveAreaPtg((Area2DPtgBase)ptg);
			}
			else if (ptg is Area3DPtg)
			{
				Area3DPtg area3DPtg = (Area3DPtg)ptg;
				if (this._externSheetIndex != area3DPtg.ExternSheetIndex)
				{
					return null;
				}
				return this.RowMoveAreaPtg(area3DPtg);
			}
			else
			{
				if (!(ptg is Area3DPxg))
				{
					return null;
				}
				Area3DPxg area3DPxg = (Area3DPxg)ptg;
				if (area3DPxg.ExternalWorkbookNumber > 0 || !this._sheetName.Equals(area3DPxg.SheetName))
				{
					return null;
				}
				return this.RowMoveAreaPtg(area3DPxg);
			}
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x0008CF58 File Offset: 0x0008B158
		private Ptg AdjustPtgDueToShiftMove(Ptg ptg)
		{
			Ptg result = null;
			if (ptg is Ref3DPtg)
			{
				Ref3DPtg ref3DPtg = (Ref3DPtg)ptg;
				if (ref3DPtg.ExternSheetIndex == this._srcSheetIndex)
				{
					ref3DPtg.ExternSheetIndex = this._dstSheetIndex;
					result = ref3DPtg;
				}
				else if (ref3DPtg.ExternSheetIndex == this._dstSheetIndex)
				{
					ref3DPtg.ExternSheetIndex = this._srcSheetIndex;
					result = ref3DPtg;
				}
			}
			return result;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0008CFB4 File Offset: 0x0008B1B4
		private Ptg RowMoveRefPtg(RefPtgBase rptg)
		{
			int row = rptg.Row;
			if (this._firstMovedIndex <= row && row <= this._lastMovedIndex)
			{
				rptg.Row = row + this._amountToMove;
				return rptg;
			}
			int num = this._firstMovedIndex + this._amountToMove;
			int num2 = this._lastMovedIndex + this._amountToMove;
			if (num2 < row || row < num)
			{
				return null;
			}
			if (num <= row && row <= num2)
			{
				return FormulaShifter.CreateDeletedRef(rptg);
			}
			throw new InvalidOperationException(string.Concat(new object[]
			{
				"Situation not covered: (",
				this._firstMovedIndex,
				", ",
				this._lastMovedIndex,
				", ",
				this._amountToMove,
				", ",
				row,
				", ",
				row,
				")"
			}));
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x0008D0A0 File Offset: 0x0008B2A0
		private Ptg RowMoveAreaPtg(AreaPtgBase aptg)
		{
			int firstRow = aptg.FirstRow;
			int lastRow = aptg.LastRow;
			if (this._firstMovedIndex <= firstRow && lastRow <= this._lastMovedIndex)
			{
				aptg.FirstRow = firstRow + this._amountToMove;
				aptg.LastRow = lastRow + this._amountToMove;
				return aptg;
			}
			int num = this._firstMovedIndex + this._amountToMove;
			int num2 = this._lastMovedIndex + this._amountToMove;
			if (firstRow < this._firstMovedIndex && this._lastMovedIndex < lastRow)
			{
				if (num < firstRow && firstRow <= num2)
				{
					aptg.FirstRow = num2 + 1;
					return aptg;
				}
				if (num <= lastRow && lastRow < num2)
				{
					aptg.LastRow = num - 1;
					return aptg;
				}
				return null;
			}
			else if (this._firstMovedIndex <= firstRow && firstRow <= this._lastMovedIndex)
			{
				if (this._amountToMove < 0)
				{
					aptg.FirstRow = firstRow + this._amountToMove;
					return aptg;
				}
				if (num > lastRow)
				{
					return null;
				}
				int firstRow2 = firstRow + this._amountToMove;
				if (num2 < lastRow)
				{
					aptg.FirstRow = firstRow2;
					return aptg;
				}
				int num3 = this._lastMovedIndex + 1;
				if (num > num3)
				{
					firstRow2 = num3;
				}
				aptg.FirstRow = firstRow2;
				aptg.LastRow = Math.Max(lastRow, num2);
				return aptg;
			}
			else if (this._firstMovedIndex <= lastRow && lastRow <= this._lastMovedIndex)
			{
				if (this._amountToMove > 0)
				{
					aptg.LastRow = lastRow + this._amountToMove;
					return aptg;
				}
				if (num2 < firstRow)
				{
					return null;
				}
				int lastRow2 = lastRow + this._amountToMove;
				if (num > firstRow)
				{
					aptg.LastRow = lastRow2;
					return aptg;
				}
				int num4 = this._firstMovedIndex - 1;
				if (num2 < num4)
				{
					lastRow2 = num4;
				}
				aptg.FirstRow = Math.Min(firstRow, num);
				aptg.LastRow = lastRow2;
				return aptg;
			}
			else
			{
				if (num2 < firstRow || lastRow < num)
				{
					return null;
				}
				if (num <= firstRow && lastRow <= num2)
				{
					return FormulaShifter.CreateDeletedRef(aptg);
				}
				if (firstRow <= num && num2 <= lastRow)
				{
					return null;
				}
				if (num < firstRow && firstRow <= num2)
				{
					aptg.FirstRow = num2 + 1;
					return aptg;
				}
				if (num <= lastRow && lastRow < num2)
				{
					aptg.LastRow = num - 1;
					return aptg;
				}
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Situation not covered: (",
					this._firstMovedIndex,
					", ",
					this._lastMovedIndex,
					", ",
					this._amountToMove,
					", ",
					firstRow,
					", ",
					lastRow,
					")"
				}));
			}
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x0008D300 File Offset: 0x0008B500
		private static Ptg CreateDeletedRef(Ptg ptg)
		{
			if (ptg is RefPtg)
			{
				return new RefErrorPtg();
			}
			if (ptg is Ref3DPtg)
			{
				Ref3DPtg ref3DPtg = (Ref3DPtg)ptg;
				return new DeletedRef3DPtg(ref3DPtg.ExternSheetIndex);
			}
			if (ptg is AreaPtg)
			{
				return new AreaErrPtg();
			}
			if (ptg is Area3DPtg)
			{
				Area3DPtg area3DPtg = (Area3DPtg)ptg;
				return new DeletedArea3DPtg(area3DPtg.ExternSheetIndex);
			}
			if (ptg is Ref3DPxg)
			{
				Ref3DPxg ref3DPxg = (Ref3DPxg)ptg;
				return new Deleted3DPxg(ref3DPxg.ExternalWorkbookNumber, ref3DPxg.SheetName);
			}
			if (ptg is Area3DPxg)
			{
				Area3DPxg area3DPxg = (Area3DPxg)ptg;
				return new Deleted3DPxg(area3DPxg.ExternalWorkbookNumber, area3DPxg.SheetName);
			}
			throw new ArgumentException("Unexpected ref ptg class (" + ptg.GetType().Name + ")");
		}

		// Token: 0x04001461 RID: 5217
		private int _externSheetIndex;

		// Token: 0x04001462 RID: 5218
		private string _sheetName;

		// Token: 0x04001463 RID: 5219
		private int _firstMovedIndex;

		// Token: 0x04001464 RID: 5220
		private int _lastMovedIndex;

		// Token: 0x04001465 RID: 5221
		private int _amountToMove;

		// Token: 0x04001466 RID: 5222
		private int _srcSheetIndex;

		// Token: 0x04001467 RID: 5223
		private int _dstSheetIndex;

		// Token: 0x04001468 RID: 5224
		private FormulaShifter.ShiftMode _mode;

		// Token: 0x020004EE RID: 1262
		public enum ShiftMode
		{
			// Token: 0x0400146A RID: 5226
			Row,
			// Token: 0x0400146B RID: 5227
			Sheet
		}
	}
}
