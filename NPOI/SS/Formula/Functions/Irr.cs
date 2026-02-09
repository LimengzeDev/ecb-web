using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000455 RID: 1109
	public class Irr : Function
	{
		// Token: 0x06002901 RID: 10497 RVA: 0x000850C4 File Offset: 0x000832C4
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length == 0 || args.Length > 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				double[] values = AggregateFunction.ValueCollector.CollectValues(new ValueEval[]
				{
					args[0]
				});
				double guess;
				if (args.Length == 2)
				{
					guess = NumericFunction.SingleOperandEvaluate(args[1], srcRowIndex, srcColumnIndex);
				}
				else
				{
					guess = 0.1;
				}
				double num = Irr.irr(values, guess);
				NumericFunction.CheckValue(num);
				result = new NumberEval(num);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0008514C File Offset: 0x0008334C
		public static double irr(double[] income)
		{
			return Irr.irr(income, 0.1);
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x00085160 File Offset: 0x00083360
		public static double irr(double[] values, double guess)
		{
			int num = 20;
			double num2 = 1E-07;
			double num3 = guess;
			for (int i = 0; i < num; i++)
			{
				double num4 = 0.0;
				double num5 = 0.0;
				for (int j = 0; j < values.Length; j++)
				{
					num4 += values[j] / Math.Pow(1.0 + num3, (double)j);
					num5 += (double)(-(double)j) * values[j] / Math.Pow(1.0 + num3, (double)(j + 1));
				}
				double num6 = num3 - num4 / num5;
				if (Math.Abs(num6 - num3) <= num2)
				{
					return num6;
				}
				num3 = num6;
			}
			return double.NaN;
		}
	}
}
