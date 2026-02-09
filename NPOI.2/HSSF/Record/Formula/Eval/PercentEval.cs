using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020000CE RID: 206
	public class PercentEval : Fixed1ArgFunction
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x0000F541 File Offset: 0x0000D741
		private PercentEval()
		{
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0000F54C File Offset: 0x0000D74C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			double num;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToDouble(singleValue);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (num == 0.0)
			{
				return NumberEval.ZERO;
			}
			return new NumberEval(num / 100.0);
		}

		// Token: 0x040002F2 RID: 754
		public static Function instance = new PercentEval();
	}
}
