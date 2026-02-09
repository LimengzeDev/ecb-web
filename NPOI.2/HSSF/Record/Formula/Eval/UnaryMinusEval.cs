using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200017B RID: 379
	public class UnaryMinusEval : Fixed1ArgFunction
	{
		// Token: 0x06000E16 RID: 3606 RVA: 0x00023526 File Offset: 0x00021726
		private UnaryMinusEval()
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00023530 File Offset: 0x00021730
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

		// Token: 0x0400055E RID: 1374
		public static Function instance = new UnaryMinusEval();
	}
}
