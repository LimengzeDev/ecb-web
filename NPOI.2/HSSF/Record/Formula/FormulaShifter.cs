using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020003F5 RID: 1013
	public class FormulaShifter
	{
		// Token: 0x06002466 RID: 9318 RVA: 0x0006CF5C File Offset: 0x0006B15C
		private FormulaShifter(int externSheetIndex, int firstMovedIndex, int lastMovedIndex, int amountToMove)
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
			this._firstMovedIndex = firstMovedIndex;
			this._lastMovedIndex = lastMovedIndex;
			this._amountToMove = amountToMove;
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x0006CFAA File Offset: 0x0006B1AA
		public static FormulaShifter CreateForRowShift(int externSheetIndex, int firstMovedRowIndex, int lastMovedRowIndex, int numberOfRowsToMove)
		{
			return new FormulaShifter(externSheetIndex, firstMovedRowIndex, lastMovedRowIndex, numberOfRowsToMove);
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x0006CFB8 File Offset: 0x0006B1B8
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

		// Token: 0x06002469 RID: 9321 RVA: 0x0006D018 File Offset: 0x0006B218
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

		// Token: 0x0600246A RID: 9322 RVA: 0x0006D04A File Offset: 0x0006B24A
		private Ptg AdjustPtg(Ptg ptg, int currentExternSheetIx)
		{
			return this.AdjustPtgDueToRowMove(ptg, currentExternSheetIx);
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x0006D054 File Offset: 0x0006B254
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
			else if (ptg is Area2DPtgBase)
			{
				if (currentExternSheetIx != this._externSheetIndex)
				{
					return ptg;
				}
				return this.RowMoveAreaPtg((Area2DPtgBase)ptg);
			}
			else
			{
				if (!(ptg is Area3DPtg))
				{
					return null;
				}
				Area3DPtg area3DPtg = (Area3DPtg)ptg;
				if (this._externSheetIndex != area3DPtg.ExternSheetIndex)
				{
					return null;
				}
				return this.RowMoveAreaPtg(area3DPtg);
			}
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x0006D0F4 File Offset: 0x0006B2F4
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

		// Token: 0x0600246D RID: 9325 RVA: 0x0006D1E0 File Offset: 0x0006B3E0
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
				if (num < lastRow && lastRow <= num2)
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

		// Token: 0x0600246E RID: 9326 RVA: 0x0006D440 File Offset: 0x0006B640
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
			throw new ArgumentException("Unexpected ref ptg class (" + ptg.GetType().Name + ")");
		}

		// Token: 0x04001148 RID: 4424
		private int _externSheetIndex;

		// Token: 0x04001149 RID: 4425
		private int _firstMovedIndex;

		// Token: 0x0400114A RID: 4426
		private int _lastMovedIndex;

		// Token: 0x0400114B RID: 4427
		private int _amountToMove;
	}
}
