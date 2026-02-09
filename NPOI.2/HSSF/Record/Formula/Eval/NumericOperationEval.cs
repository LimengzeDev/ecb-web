using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200026E RID: 622
	public abstract class NumericOperationEval : OperationEval, Eval
	{
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001674 RID: 5748
		protected abstract ValueEvalToNumericXlator Xlator { get; }

		// Token: 0x06001675 RID: 5749 RVA: 0x0003CED8 File Offset: 0x0003B0D8
		protected ValueEval SingleOperandEvaluate(Eval eval, int srcRow, short srcCol)
		{
			ValueEval result;
			if (eval is AreaEval)
			{
				AreaEval areaEval = (AreaEval)eval;
				if (areaEval.Contains(srcRow, (int)srcCol))
				{
					result = ErrorEval.CIRCULAR_REF_ERROR;
				}
				else if (areaEval.IsRow)
				{
					if (areaEval.ContainsColumn((int)srcCol))
					{
						ValueEval eval2 = areaEval.GetValueAt(areaEval.FirstRow, (int)srcCol);
						eval2 = this.Xlator.AttemptXlateToNumeric(eval2);
						result = this.Xlator.AttemptXlateToNumeric(eval2);
					}
					else
					{
						result = ErrorEval.VALUE_INVALID;
					}
				}
				else if (areaEval.IsColumn)
				{
					if (areaEval.ContainsRow(srcRow))
					{
						ValueEval valueAt = areaEval.GetValueAt(srcRow, areaEval.FirstColumn);
						result = this.Xlator.AttemptXlateToNumeric(valueAt);
					}
					else
					{
						result = ErrorEval.VALUE_INVALID;
					}
				}
				else
				{
					result = ErrorEval.VALUE_INVALID;
				}
			}
			else
			{
				result = this.Xlator.AttemptXlateToNumeric((ValueEval)eval);
			}
			return result;
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001676 RID: 5750
		public abstract int NumberOfOperands { get; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001677 RID: 5751
		public abstract int Type { get; }

		// Token: 0x06001678 RID: 5752
		public abstract Eval Evaluate(Eval[] evals, int srcCellRow, short srcCellCol);
	}
}
