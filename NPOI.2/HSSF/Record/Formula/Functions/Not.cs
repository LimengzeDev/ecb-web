using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200021F RID: 543
	public class Not : Fixed1ArgFunction
	{
		// Token: 0x06001348 RID: 4936 RVA: 0x00032724 File Offset: 0x00030924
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
