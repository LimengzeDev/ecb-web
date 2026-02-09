using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000425 RID: 1061
	public class Not : Fixed1ArgFunction
	{
		// Token: 0x0600284F RID: 10319 RVA: 0x00082CB8 File Offset: 0x00080EB8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			bool flag2;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				bool? flag = OperandResolver.CoerceValueToBoolean(singleValue, false);
				flag2 = (flag != null && flag.Value);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return BoolEval.ValueOf(!flag2);
		}
	}
}
