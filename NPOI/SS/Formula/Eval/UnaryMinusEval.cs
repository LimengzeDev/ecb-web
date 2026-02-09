using System;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003FB RID: 1019
	public class UnaryMinusEval : Fixed1ArgFunction
	{
		// Token: 0x06002792 RID: 10130 RVA: 0x0007F808 File Offset: 0x0007DA08
		private UnaryMinusEval()
		{
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x0007F810 File Offset: 0x0007DA10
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
			return new NumberEval(-num);
		}

		// Token: 0x04001311 RID: 4881
		public static Function instance = new UnaryMinusEval();
	}
}
