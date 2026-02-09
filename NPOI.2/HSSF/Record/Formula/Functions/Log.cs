using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000359 RID: 857
	public class Log : Var1or2ArgFunction
	{
		// Token: 0x06002001 RID: 8193 RVA: 0x0005CE60 File Offset: 0x0005B060
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			double num;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				num = Math.Log(d) / NumericFunction.LOG_10_TO_BASE_e;
				NumericFunction.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x0005CEB0 File Offset: 0x0005B0B0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num4;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double num2 = Math.Log(d);
				double num3 = num;
				if (num3 == 2.718281828459045)
				{
					num4 = num2;
				}
				else
				{
					num4 = num2 / Math.Log(num3);
				}
				NumericFunction.CheckValue(num4);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num4);
		}
	}
}
