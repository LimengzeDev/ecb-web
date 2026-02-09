using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020002C9 RID: 713
	public abstract class StringOperationEval : OperationEval, Eval
	{
		// Token: 0x060019EC RID: 6636 RVA: 0x00048CA8 File Offset: 0x00046EA8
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
						areaEval.GetValueAt(areaEval.FirstRow, (int)srcCol);
						result = this.InternalResolveEval(eval);
					}
					else
					{
						result = ErrorEval.NAME_INVALID;
					}
				}
				else if (areaEval.IsColumn)
				{
					if (areaEval.ContainsRow(srcRow))
					{
						areaEval.GetValueAt(srcRow, areaEval.FirstColumn);
						result = this.InternalResolveEval(eval);
					}
					else
					{
						result = ErrorEval.NAME_INVALID;
					}
				}
				else
				{
					result = ErrorEval.NAME_INVALID;
				}
			}
			else
			{
				result = this.InternalResolveEval(eval);
			}
			return result;
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x00048D4C File Offset: 0x00046F4C
		private ValueEval InternalResolveEval(Eval eval)
		{
			ValueEval result;
			if (eval is StringValueEval)
			{
				result = (StringValueEval)eval;
			}
			else if (eval is RefEval)
			{
				RefEval refEval = (RefEval)eval;
				ValueEval innerValueEval = refEval.InnerValueEval;
				if (innerValueEval is StringValueEval || innerValueEval is BlankEval)
				{
					result = innerValueEval;
				}
				else
				{
					result = ErrorEval.NAME_INVALID;
				}
			}
			else if (eval is BlankEval)
			{
				result = (BlankEval)eval;
			}
			else
			{
				result = ErrorEval.NAME_INVALID;
			}
			return result;
		}

		// Token: 0x060019EE RID: 6638
		public abstract Eval Evaluate(Eval[] evals, int srcCellRow, short srcCellCol);

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060019EF RID: 6639
		public abstract int NumberOfOperands { get; }
	}
}
