using System;
using System.Text;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020002E3 RID: 739
	public class LazyRefEval : RefEvalBase
	{
		// Token: 0x06001AC3 RID: 6851 RVA: 0x0004B60E File Offset: 0x0004980E
		public LazyRefEval(int rowIndex, int columnIndex, SheetRefEvaluator sre) : base(rowIndex, columnIndex)
		{
			if (sre == null)
			{
				throw new ArgumentException("sre must not be null");
			}
			this._evaluator = sre;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0004B62D File Offset: 0x0004982D
		public LazyRefEval(Ref3DPtg ptg, SheetRefEvaluator sre) : base(ptg.Row, ptg.Column)
		{
			this._evaluator = sre;
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x0004B648 File Offset: 0x00049848
		public override ValueEval InnerValueEval
		{
			get
			{
				return this._evaluator.GetEvalForCell(base.Row, base.Column);
			}
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0004B664 File Offset: 0x00049864
		public override AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
		{
			AreaI ptg = new OffsetArea(base.Row, base.Column, relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
			return new LazyAreaEval(ptg, this._evaluator);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0004B694 File Offset: 0x00049894
		public override string ToString()
		{
			CellReference cellReference = new CellReference(base.Row, base.Column);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name).Append("[");
			stringBuilder.Append(this._evaluator.SheetName);
			stringBuilder.Append('!');
			stringBuilder.Append(cellReference.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04000CF5 RID: 3317
		private SheetRefEvaluator _evaluator;
	}
}
