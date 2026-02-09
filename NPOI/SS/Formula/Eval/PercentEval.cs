using System;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E9 RID: 1001
	public class PercentEval : Fixed1ArgFunction
	{
		// Token: 0x06002753 RID: 10067 RVA: 0x0007F113 File Offset: 0x0007D313
		private PercentEval()
		{
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x0007F11C File Offset: 0x0007D31C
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

		// Token: 0x040012FE RID: 4862
		public static Function instance = new PercentEval();
	}
}
