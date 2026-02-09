using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000477 RID: 1143
	public class Npv : Function
	{
		// Token: 0x0600298B RID: 10635 RVA: 0x00086DB0 File Offset: 0x00084FB0
		[Obsolete]
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num2;
			try
			{
				double rate = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				num2 = Npv.Evaluate(rate, new double[]
				{
					num
				});
				NumericFunction.CheckValue(num2);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num2);
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x00086E14 File Offset: 0x00085014
		[Obsolete]
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			double num3;
			try
			{
				double rate = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double num2 = NumericFunction.SingleOperandEvaluate(arg2, srcRowIndex, srcColumnIndex);
				num3 = Npv.Evaluate(rate, new double[]
				{
					num,
					num2
				});
				NumericFunction.CheckValue(num3);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num3);
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x00086E88 File Offset: 0x00085088
		[Obsolete]
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3)
		{
			double num4;
			try
			{
				double rate = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double num2 = NumericFunction.SingleOperandEvaluate(arg2, srcRowIndex, srcColumnIndex);
				double num3 = NumericFunction.SingleOperandEvaluate(arg3, srcRowIndex, srcColumnIndex);
				num4 = Npv.Evaluate(rate, new double[]
				{
					num,
					num2,
					num3
				});
				NumericFunction.CheckValue(num4);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num4);
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x00086F0C File Offset: 0x0008510C
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			int num = args.Length;
			if (num < 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				double r = NumericFunction.SingleOperandEvaluate(args[0], srcRowIndex, srcColumnIndex);
				ValueEval[] array = new ValueEval[args.Length - 1];
				Array.Copy(args, 1, array, 0, array.Length);
				double[] cfs = AggregateFunction.ValueCollector.CollectValues(array);
				double num2 = FinanceLib.npv(r, cfs);
				NumericFunction.CheckValue(num2);
				result = new NumberEval(num2);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x00086F8C File Offset: 0x0008518C
		private static double Evaluate(double rate, params double[] ds)
		{
			double num = 0.0;
			for (int i = 0; i < ds.Length; i++)
			{
				num += ds[i] / Math.Pow(rate + 1.0, (double)i);
			}
			return num;
		}
	}
}
