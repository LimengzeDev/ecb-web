using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020003A3 RID: 931
	public class UnaryPlusEval : Fixed1ArgFunction
	{
		// Token: 0x060021D8 RID: 8664 RVA: 0x00062FE2 File Offset: 0x000611E2
		private UnaryPlusEval()
		{
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x00062FEC File Offset: 0x000611EC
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

		// Token: 0x04001008 RID: 4104
		public static Function instance = new UnaryPlusEval();
	}
}
