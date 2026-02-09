using System;
using System.Text;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020004CA RID: 1226
	public class LazyRefEval : RefEvalBase
	{
		// Token: 0x06002AA5 RID: 10917 RVA: 0x00089F16 File Offset: 0x00088116
		public LazyRefEval(int rowIndex, int columnIndex, SheetRangeEvaluator sre) : base(sre, rowIndex, columnIndex)
		{
			if (sre == null)
			{
				throw new ArgumentException("sre must not be null");
			}
			this._evaluator = sre;
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x00089F36 File Offset: 0x00088136
		public override ValueEval GetInnerValueEval(int sheetIndex)
		{
			return this._evaluator.GetEvalForCell(sheetIndex, base.Row, base.Column);
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x00089F50 File Offset: 0x00088150
		public override AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
		{
			AreaI ptg = new OffsetArea(base.Row, base.Column, relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
			return new LazyAreaEval(ptg, this._evaluator);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x00089F80 File Offset: 0x00088180
		public override string ToString()
		{
			CellReference cellReference = new CellReference(base.Row, base.Column);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append("[");
			stringBuilder.Append(this._evaluator.SheetNameRange);
			stringBuilder.Append('!');
			stringBuilder.Append(cellReference.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040013F0 RID: 5104
		private SheetRangeEvaluator _evaluator;
	}
}
