using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x0200012C RID: 300
	public class LazyAreaEval : AreaEvalBase
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x000187A7 File Offset: 0x000169A7
		public LazyAreaEval(AreaI ptg, SheetRefEvaluator evaluator) : base(ptg)
		{
			this._evaluator = evaluator;
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000187B7 File Offset: 0x000169B7
		public LazyAreaEval(int firstRowIndex, int firstColumnIndex, int lastRowIndex, int lastColumnIndex, SheetRefEvaluator evaluator) : base(firstRowIndex, firstColumnIndex, lastRowIndex, lastColumnIndex)
		{
			this._evaluator = evaluator;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x000187CC File Offset: 0x000169CC
		public override ValueEval GetRelativeValue(int relativeRowIndex, int relativeColumnIndex)
		{
			int rowIndex = relativeRowIndex + base.FirstRow & 65535;
			int columnIndex = relativeColumnIndex + base.FirstColumn & 255;
			return this._evaluator.GetEvalForCell(rowIndex, columnIndex);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00018804 File Offset: 0x00016A04
		public override AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
		{
			AreaI ptg = new OffsetArea(base.FirstRow, base.FirstColumn, relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
			return new LazyAreaEval(ptg, this._evaluator);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00018834 File Offset: 0x00016A34
		public override string ToString()
		{
			CellReference cellReference = new CellReference(base.FirstRow, base.FirstColumn);
			CellReference cellReference2 = new CellReference(base.LastRow, base.LastColumn);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append("[");
			stringBuilder.Append(this._evaluator.SheetName);
			stringBuilder.Append('!');
			stringBuilder.Append(cellReference.FormatAsString());
			stringBuilder.Append(':');
			stringBuilder.Append(cellReference2.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000418 RID: 1048
		private SheetRefEvaluator _evaluator;
	}
}
