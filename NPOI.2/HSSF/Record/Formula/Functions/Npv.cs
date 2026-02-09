using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000392 RID: 914
	public class Npv : Function2Arg, Function3Arg, Function4Arg, Function
	{
		// Token: 0x060021AC RID: 8620 RVA: 0x00062894 File Offset: 0x00060A94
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

		// Token: 0x060021AD RID: 8621 RVA: 0x000628F8 File Offset: 0x00060AF8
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

		// Token: 0x060021AE RID: 8622 RVA: 0x0006296C File Offset: 0x00060B6C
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

		// Token: 0x060021AF RID: 8623 RVA: 0x000629F0 File Offset: 0x00060BF0
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			int num = args.Length;
			if (num < 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			int num2 = num - 1;
			double[] array = new double[num2];
			double num3;
			try
			{
				double rate = NumericFunction.SingleOperandEvaluate(args[0], srcRowIndex, srcColumnIndex);
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = NumericFunction.SingleOperandEvaluate(args[i + 1], srcRowIndex, srcColumnIndex);
				}
				num3 = Npv.Evaluate(rate, array);
				NumericFunction.CheckValue(num3);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num3);
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x00062A7C File Offset: 0x00060C7C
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
