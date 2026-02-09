using System;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003FC RID: 1020
	public class UnaryPlusEval : Fixed1ArgFunction
	{
		// Token: 0x06002795 RID: 10133 RVA: 0x0007F870 File Offset: 0x0007DA70
		private UnaryPlusEval()
		{
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x0007F878 File Offset: 0x0007DA78
		public override ValueEval Evaluate(int srcCellRow, int srcCellCol, ValueEval arg0)
		{
			double value;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcCellRow, srcCellCol);
				if (singleValue is BlankEval)
				{
					return NumberEval.ZERO;
				}
				if (singleValue is StringEval)
				{
					return singleValue;
				}
				value = OperandResolver.CoerceValueToDouble(singleValue);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(value);
		}

		// Token: 0x04001312 RID: 4882
		public static Function instance = new UnaryPlusEval();
	}
}
