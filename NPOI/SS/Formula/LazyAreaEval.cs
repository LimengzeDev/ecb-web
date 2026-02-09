using System;
using System.Text;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020004C9 RID: 1225
	public class LazyAreaEval : AreaEvalBase
	{
		// Token: 0x06002A9C RID: 10908 RVA: 0x00089CA8 File Offset: 0x00087EA8
		public LazyAreaEval(AreaI ptg, SheetRangeEvaluator evaluator) : base(ptg, evaluator)
		{
			this._evaluator = evaluator;
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x00089CB9 File Offset: 0x00087EB9
		public LazyAreaEval(int firstRowIndex, int firstColumnIndex, int lastRowIndex, int lastColumnIndex, SheetRangeEvaluator evaluator) : base(evaluator, firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex)
		{
			this._evaluator = evaluator;
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x00089CD0 File Offset: 0x00087ED0
		public override ValueEval GetRelativeValue(int relativeRowIndex, int relativeColumnIndex)
		{
			return this.GetRelativeValue(base.FirstSheetIndex, relativeRowIndex, relativeColumnIndex);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x00089CE0 File Offset: 0x00087EE0
		public override ValueEval GetRelativeValue(int sheetIndex, int relativeRowIndex, int relativeColumnIndex)
		{
			int rowIndex = relativeRowIndex + base.FirstRow;
			int columnIndex = relativeColumnIndex + base.FirstColumn;
			return this._evaluator.GetEvalForCell(sheetIndex, rowIndex, columnIndex);
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x00089D10 File Offset: 0x00087F10
		public override TwoDEval GetRow(int rowIndex)
		{
			if (rowIndex >= base.Height)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid rowIndex ",
					rowIndex,
					".  Allowable range is (0..",
					base.Height,
					")."
				}));
			}
			int num = base.FirstRow + rowIndex;
			return new LazyAreaEval(num, base.FirstColumn, num, base.LastColumn, this._evaluator);
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x00089D8C File Offset: 0x00087F8C
		public override TwoDEval GetColumn(int columnIndex)
		{
			if (columnIndex >= base.Width)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid columnIndex ",
					columnIndex,
					".  Allowable range is (0..",
					base.Width,
					")."
				}));
			}
			int num = base.FirstColumn + columnIndex;
			return new LazyAreaEval(base.FirstRow, num, base.LastRow, num, this._evaluator);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x00089E08 File Offset: 0x00088008
		public override AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
		{
			AreaI ptg = new OffsetArea(base.FirstRow, base.FirstColumn, relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
			return new LazyAreaEval(ptg, this._evaluator);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x00089E38 File Offset: 0x00088038
		public override string ToString()
		{
			CellReference cellReference = new CellReference(base.FirstRow, base.FirstColumn);
			CellReference cellReference2 = new CellReference(base.LastRow, base.LastColumn);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append("[");
			stringBuilder.Append(this._evaluator.SheetNameRange);
			stringBuilder.Append('!');
			stringBuilder.Append(cellReference.FormatAsString());
			stringBuilder.Append(':');
			stringBuilder.Append(cellReference2.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x00089EDC File Offset: 0x000880DC
		public override bool IsSubTotal(int rowIndex, int columnIndex)
		{
			SheetRefEvaluator sheetEvaluator = this._evaluator.GetSheetEvaluator(this._evaluator.FirstSheetIndex);
			return sheetEvaluator.IsSubTotal(base.FirstRow + rowIndex, base.FirstColumn + columnIndex);
		}

		// Token: 0x040013EF RID: 5103
		private SheetRangeEvaluator _evaluator;
	}
}
